using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using ModbusCollector.Models;
using OpenCvSharp;

namespace ModbusCollector.Vision
{
    /// <summary>
    /// 自动视觉检测参数。实际产线中“图片文件夹”可替换为工业相机 SDK 取图，
    /// 这里用文件夹轮询模拟相机连续拍照，便于无硬件环境演示完整流程。
    /// </summary>
    public class VisionOptions
    {
        public string ImageFolder;
        public string OutputFolder;
        public int Threshold = 128;

        /// <summary>检测模式：连通域计数或模板匹配。</summary>
        public VisionMode Mode = VisionMode.BlobCount;

        /// <summary>模板匹配用的模板图路径（仅 TemplateMatch 模式）。</summary>
        public string TemplatePath;

        /// <summary>模板匹配相似度阈值 0~1。</summary>
        public double MatchThreshold = 0.6;

        /// <summary>ROI 左上角 X/Y 与宽高；宽高为 0 表示整图搜索。</summary>
        public int RoiX, RoiY, RoiW, RoiH;

        /// <summary>合格目标数量下限（含）。</summary>
        public int MinCount = 1;

        /// <summary>合格目标数量上限（含）。</summary>
        public int MaxCount = 1;

        public int IntervalMs = 2000;
    }

    public class VisionDetectedEventArgs : EventArgs
    {
        public VisionRecord Record;

        /// <summary>标注结果图保存路径（检测失败时可能为空）。</summary>
        public string AnnotatedPath;
    }

    /// <summary>
    /// 后台轮询图片目录，对新图片做连通域计数、OK/NG 判定、保存标注图，
    /// 并通过 Detected 事件把结果回传给 UI。
    /// </summary>
    public class VisionService : IDisposable
    {
        private static readonly string[] Extensions =
            { ".jpg", ".jpeg", ".png", ".bmp" };

        private readonly VisionOptions _opt;
        private readonly object _lock = new object();
        private readonly HashSet<string> _processed =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private Mat _template;
        private Thread _worker;
        private volatile bool _running;

        public event EventHandler<VisionDetectedEventArgs> Detected;

        public VisionService(VisionOptions options)
        {
            _opt = options;
        }

        public bool IsRunning { get { return _running; } }

        public void Start()
        {
            if (_running) return;

            if (string.IsNullOrWhiteSpace(_opt.ImageFolder) || !Directory.Exists(_opt.ImageFolder))
                throw new DirectoryNotFoundException("图片目录不存在：" + _opt.ImageFolder);

            if (!string.IsNullOrWhiteSpace(_opt.OutputFolder))
                Directory.CreateDirectory(_opt.OutputFolder);

            // 模板图在启动时只加载一次，避免每张图片都读盘
            if (_opt.Mode == VisionMode.TemplateMatch)
            {
                if (string.IsNullOrWhiteSpace(_opt.TemplatePath) ||
                    !File.Exists(_opt.TemplatePath))
                    throw new FileNotFoundException("模板图不存在：" + _opt.TemplatePath);

                _template = ImageProcessor.LoadImage(_opt.TemplatePath);
            }

            _running = true;
            _worker = new Thread(Loop) { IsBackground = true };
            _worker.Start();
        }

        public void Stop()
        {
            _running = false;
            if (_worker != null && _worker.IsAlive) _worker.Join(1500);
        }

        private void Loop()
        {
            while (_running)
            {
                try
                {
                    ProcessOnce();
                }
                catch (Exception ex)
                {
                    // 单张图片异常不能让整个轮询线程退出
                    RaiseError("轮询异常：" + ex.Message);
                }

                for (int waited = 0; waited < _opt.IntervalMs && _running; waited += 100)
                    Thread.Sleep(100);
            }
        }

        private void ProcessOnce()
        {
            string[] files = Directory.GetFiles(_opt.ImageFolder)
                .Where(f => Extensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f)
                .ToArray();

            foreach (string file in files)
                {
                    if (!_running) break;

                    lock (_lock)
                    {
                        if (_processed.Contains(file)) continue;
                        // 先标记，避免处理失败时反复尝试同一坏文件
                        _processed.Add(file);
                    }

                    ProcessFile(file);
                }
        }

        private void ProcessFile(string path)
        {
            string name = Path.GetFileName(path);
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

            Mat src = null;
            Mat annotated = null;
            try
                {
                    src = ImageProcessor.LoadImage(path);

                    VisionResult vr;
                    if (_opt.Mode == VisionMode.TemplateMatch)
                    {
                        Rect roi = new Rect(_opt.RoiX, _opt.RoiY, _opt.RoiW, _opt.RoiH);
                        Mat matched = ImageProcessor.MatchTemplate(
                            src, _template, _opt.MatchThreshold, roi,
                            out int matchCount, out double bestScore);

                        vr = new VisionResult
                        {
                            Output = matched,
                            TargetCount = matchCount,
                            BestScore = bestScore,
                            Message = "模板匹配：命中 " + matchCount +
                                      " 处，最高相似度 " + bestScore.ToString("0.00")
                        };
                    }
                    else
                    {
                        vr = ImageProcessor.Process(
                            src, VisionMode.BlobCount, _opt.Threshold);
                    }

                    annotated = vr.Output;

                    int count = vr.TargetCount;
                    bool ok = count >= _opt.MinCount && count <= _opt.MaxCount;

                    string outPath = "";
                    if (!string.IsNullOrWhiteSpace(_opt.OutputFolder))
                    {
                        string outName = Path.GetFileNameWithoutExtension(name)
                            + "_" + DateTime.Now.ToString("HHmmssfff") + ".png";
                        outPath = Path.Combine(_opt.OutputFolder, outName);
                        Cv2.ImWrite(outPath, annotated);
                    }

                    var record = new VisionRecord
                    {
                        DetectTime = now,
                        ImageName = name,
                        TargetCount = count,
                        IsOk = ok ? 1 : 0,
                        ImagePath = outPath,
                        Message = (ok ? "OK：" : "NG：") + vr.Message
                    };

                    Detected?.Invoke(this, new VisionDetectedEventArgs
                    {
                        Record = record,
                        AnnotatedPath = outPath
                    });
                }
                catch (Exception ex)
                {
                    RaiseError("图片 " + name + " 处理失败：" + ex.Message);
                }
                finally
                {
                    annotated?.Dispose();
                    src?.Dispose();
                }
        }

        private void RaiseError(string message)
        {
            // 异常也走事件，UI 可记录为一条 NG/错误记录
            Detected?.Invoke(this, new VisionDetectedEventArgs
            {
                Record = new VisionRecord
                {
                    DetectTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    ImageName = "",
                    TargetCount = 0,
                    IsOk = 0,
                    IsError = true,
                    ImagePath = "",
                    Message = message
                },
                AnnotatedPath = ""
            });
        }

        public void Dispose()
        {
            Stop();
            _template?.Dispose();
            _template = null;
        }
    }
}
