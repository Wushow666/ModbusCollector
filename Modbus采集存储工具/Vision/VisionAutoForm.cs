using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ModbusCollector.Core;
using ModbusCollector.Data;
using ModbusCollector.Models;

namespace ModbusCollector.Vision
{
    /// <summary>
    /// 自动视觉检测窗体：轮询图片目录模拟相机连续拍照，
    /// 支持连通域计数 / 模板匹配两种检测方式，做 OK/NG 判定、结果入库，
    /// 并可选通过 0x06 写回 PLC。
    /// </summary>
    public partial class VisionAutoForm : Form
    {
        private readonly string _dbPath;
        private DbHelper _db;
        private VisionService _svc;
        private IModbusChannel _channel;
        private readonly object _writeLock = new object();
        private bool _uiRunning;

        // 写回参数在启动/连接时快照，避免后台线程直接读 UI 控件
        private bool _writeEnabled;
        private byte _writeSlave = 1;
        private ushort _writeAddr;
        private ushort _okValue = 1;
        private ushort _ngValue;

        private TextBox txtFolder;
        private TextBox txtOut;
        private NumericUpDown numThreshold;
        private NumericUpDown numMin;
        private NumericUpDown numMax;
        private NumericUpDown numInterval;

        private ComboBox cbMode;
        private TextBox txtTemplate;
        private Button btnTplBrowse;
        private NumericUpDown numMatch;
        private NumericUpDown numRoiX;
        private NumericUpDown numRoiY;
        private NumericUpDown numRoiW;
        private NumericUpDown numRoiH;

        private Button btnStart;
        private Button btnStop;

        private ComboBox cbTrans;
        private TextBox txtIp;
        private NumericUpDown numTcpPort;
        private ComboBox cbPort;
        private ComboBox cbBaud;
        private Button btnRefresh;
        private NumericUpDown numSlave;
        private NumericUpDown numAddr;
        private NumericUpDown numOk;
        private NumericUpDown numNg;
        private CheckBox chkWrite;
        private Button btnConnect;
        private Label lblPlcStatus;

        private DataGridView dgv;
        private Label lblStatus;
        private Button btnHistory;

        public VisionAutoForm(string dbPath)
        {
            _dbPath = dbPath;
            InitializeComponent();
            WireEvents();
            LoadSettings();
        }

        private void WireEvents()
        {
            btnBrowse.Click += (s, e) => BrowseFolder(txtFolder);
            btnOutBrowse.Click += (s, e) => BrowseFolder(txtOut);
            cbMode.SelectedIndexChanged += (s, e) => UpdateModeUi();
            btnTplBrowse.Click += (s, e) => BrowseTemplate();
            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            cbTrans.SelectedIndexChanged += (s, e) => UpdateTransportUi();
            btnRefresh.Click += (s, e) => RefreshPorts();
            btnConnect.Click += BtnConnect_Click;
            dgv.CellDoubleClick += Dgv_CellDoubleClick;
            Load += (s, e) => RefreshPorts();
            FormClosing += VisionAutoForm_FormClosing;
        }

        private void BrowseFolder(TextBox box)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                if (!string.IsNullOrEmpty(box.Text) && Directory.Exists(box.Text))
                    dlg.SelectedPath = box.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK) box.Text = dlg.SelectedPath;
            }
        }

        private void BrowseTemplate()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "图片文件(*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (!string.IsNullOrEmpty(txtTemplate.Text) && File.Exists(txtTemplate.Text))
                    dlg.FileName = txtTemplate.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    txtTemplate.Text = dlg.FileName;
            }
        }

        private void RefreshPorts()
        {
            string keep = cbPort.SelectedItem == null ? null : cbPort.SelectedItem.ToString();
            cbPort.Items.Clear();
            cbPort.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames());
            if (keep != null && cbPort.Items.Contains(keep)) cbPort.SelectedItem = keep;
            else if (cbPort.Items.Count > 0) cbPort.SelectedIndex = 0;
        }

        private void UpdateTransportUi()
        {
            bool tcp = cbTrans.SelectedIndex == 0;
            txtIp.Enabled = tcp;
            numTcpPort.Enabled = tcp;
            cbPort.Enabled = !tcp;
            cbBaud.Enabled = !tcp;
            btnRefresh.Enabled = !tcp;
        }

        /// <summary>模板匹配相关控件只在“模板匹配”模式下可用；ROI 两种模式都能用。</summary>
        private void UpdateModeUi()
        {
            bool template = cbMode.SelectedIndex == 1;
            cbMode.Enabled = !_uiRunning;
            txtTemplate.Enabled = template && !_uiRunning;
            btnTplBrowse.Enabled = template && !_uiRunning;
            numMatch.Enabled = template && !_uiRunning;
            numThreshold.Enabled = !template && !_uiRunning;
        }

        // ===================== 配置持久化 =====================

        private void LoadSettings()
        {
            AppConfig cfg = ConfigStore.Load();
            txtFolder.Text = cfg.VisionFolder ?? "";
            txtOut.Text = cfg.VisionOutputFolder ?? "";
            numThreshold.Value = Clamp(cfg.VisionThreshold, 0, 255);
            numMin.Value = Clamp(cfg.VisionMinCount, 0, 9999);
            numMax.Value = Clamp(cfg.VisionMaxCount, 0, 9999);
            numInterval.Value = Clamp(cfg.VisionIntervalMs, 200, 60000);

            cbMode.SelectedIndex = cfg.VisionMode == "Template" ? 1 : 0;
            txtTemplate.Text = cfg.VisionTemplatePath ?? "";
            numMatch.Value = ClampDecimal((decimal)cfg.VisionMatchThreshold, 0.1m, 1m, 0.6m);
            numRoiX.Value = Clamp(cfg.VisionRoiX, 0, 9999);
            numRoiY.Value = Clamp(cfg.VisionRoiY, 0, 9999);
            numRoiW.Value = Clamp(cfg.VisionRoiW, 0, 9999);
            numRoiH.Value = Clamp(cfg.VisionRoiH, 0, 9999);

            chkWrite.Checked = cfg.VisionWriteEnabled;
            cbTrans.SelectedIndex = cfg.VisionTransport == "RTU" ? 1 : 0;
            if (!string.IsNullOrEmpty(cfg.VisionPortName) && cbPort.Items.Contains(cfg.VisionPortName))
                cbPort.SelectedItem = cfg.VisionPortName;
            if (cbBaud.Items.Contains(cfg.VisionBaudRate.ToString()))
                cbBaud.SelectedItem = cfg.VisionBaudRate.ToString();
            txtIp.Text = cfg.VisionIpAddress;
            numTcpPort.Value = Clamp(cfg.VisionTcpPort, 1, 65535);
            numSlave.Value = Clamp(cfg.VisionSlaveAddr, 1, 247);
            numAddr.Value = Clamp(cfg.VisionWriteAddr, 0, 65535);
            numOk.Value = Clamp(cfg.VisionOkValue, 0, 65535);
            numNg.Value = Clamp(cfg.VisionNgValue, 0, 65535);

            UpdateTransportUi();
            UpdateModeUi();
        }

        private void SaveSettings()
        {
            AppConfig cfg = ConfigStore.Load();
            cfg.VisionFolder = txtFolder.Text.Trim();
            cfg.VisionOutputFolder = txtOut.Text.Trim();
            cfg.VisionThreshold = (int)numThreshold.Value;
            cfg.VisionMinCount = (int)numMin.Value;
            cfg.VisionMaxCount = (int)numMax.Value;
            cfg.VisionIntervalMs = (int)numInterval.Value;

            cfg.VisionMode = cbMode.SelectedIndex == 1 ? "Template" : "Blob";
            cfg.VisionTemplatePath = txtTemplate.Text.Trim();
            cfg.VisionMatchThreshold = (double)numMatch.Value;
            cfg.VisionRoiX = (int)numRoiX.Value;
            cfg.VisionRoiY = (int)numRoiY.Value;
            cfg.VisionRoiW = (int)numRoiW.Value;
            cfg.VisionRoiH = (int)numRoiH.Value;

            cfg.VisionWriteEnabled = chkWrite.Checked;
            cfg.VisionTransport = cbTrans.SelectedIndex == 1 ? "RTU" : "TCP";
            cfg.VisionPortName = cbPort.SelectedItem == null ? "" : cbPort.SelectedItem.ToString();
            cfg.VisionBaudRate = int.Parse(cbBaud.SelectedItem.ToString());
            cfg.VisionIpAddress = txtIp.Text.Trim();
            cfg.VisionTcpPort = (int)numTcpPort.Value;
            cfg.VisionSlaveAddr = (int)numSlave.Value;
            cfg.VisionWriteAddr = (int)numAddr.Value;
            cfg.VisionOkValue = (int)numOk.Value;
            cfg.VisionNgValue = (int)numNg.Value;
            ConfigStore.Save(cfg);
        }

        private static decimal Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        private static decimal ClampDecimal(decimal v, decimal min, decimal max, decimal fallback)
        {
            if (v < min || v > max) return fallback;
            return v;
        }

        // ===================== 检测启停 =====================

        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFolder.Text) || !Directory.Exists(txtFolder.Text))
            {
                MessageBox.Show("请选择存在的图片目录");
                return;
            }
            if (numMax.Value < numMin.Value)
            {
                MessageBox.Show("最多目标数不能小于最少目标数");
                return;
            }

            bool template = cbMode.SelectedIndex == 1;
            if (template)
            {
                if (string.IsNullOrWhiteSpace(txtTemplate.Text) || !File.Exists(txtTemplate.Text))
                {
                    MessageBox.Show("模板匹配模式请选择存在的模板图片");
                    return;
                }
            }

            int roiW = (int)numRoiW.Value;
            int roiH = (int)numRoiH.Value;
            if ((roiW > 0) != (roiH > 0))
            {
                MessageBox.Show("ROI 的宽和高必须同时大于 0；若不限制搜索区域，请把宽高都填 0");
                return;
            }

            try
            {
                SaveSettings();
                CaptureWriteSettings();

                if (_db == null) _db = new DbHelper(_dbPath);

                var opt = new VisionOptions
                {
                    ImageFolder = txtFolder.Text.Trim(),
                    OutputFolder = txtOut.Text.Trim(),
                    Threshold = (int)numThreshold.Value,
                    MinCount = (int)numMin.Value,
                    MaxCount = (int)numMax.Value,
                    IntervalMs = (int)numInterval.Value,
                    Mode = template ? VisionMode.TemplateMatch : VisionMode.BlobCount,
                    TemplatePath = txtTemplate.Text.Trim(),
                    MatchThreshold = (double)numMatch.Value,
                    RoiX = (int)numRoiX.Value,
                    RoiY = (int)numRoiY.Value,
                    RoiW = roiW,
                    RoiH = roiH
                };

                _svc = new VisionService(opt);
                _svc.Detected += OnDetected;
                _svc.Start();

                SetRunningUi(true);
                lblStatus.Text = "检测中... 图片目录：" + opt.ImageFolder;
            }
            catch (Exception ex)
            {
                MessageBox.Show("启动失败：" + ex.Message);
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            StopService();
            SetRunningUi(false);
            lblStatus.Text = "已停止";
        }

        private void StopService()
        {
            if (_svc != null)
            {
                _svc.Detected -= OnDetected;
                _svc.Stop();
                _svc.Dispose();
                _svc = null;
            }
        }

        private void SetRunningUi(bool running)
        {
            _uiRunning = running;
            btnStart.Enabled = !running;
            btnStop.Enabled = running;
            txtFolder.Enabled = !running;
            txtOut.Enabled = !running;
            numThreshold.Enabled = !running;
            numMin.Enabled = !running;
            numMax.Enabled = !running;
            numInterval.Enabled = !running;
            numRoiX.Enabled = !running;
            numRoiY.Enabled = !running;
            numRoiW.Enabled = !running;
            numRoiH.Enabled = !running;
            UpdateModeUi();
        }

        // ===================== PLC 连接与写回 =====================

        private void CaptureWriteSettings()
        {
            _writeEnabled = chkWrite.Checked;
            _writeSlave = (byte)numSlave.Value;
            _writeAddr = (ushort)numAddr.Value;
            _okValue = (ushort)numOk.Value;
            _ngValue = (ushort)numNg.Value;
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (_channel != null && _channel.IsOpen)
            {
                CloseChannel();
                btnConnect.Text = "连接PLC";
                lblPlcStatus.Text = "未连接";
                lblPlcStatus.ForeColor = Color.Gray;
                return;
            }

            try
            {
                SaveSettings();
                CaptureWriteSettings();

                if (cbTrans.SelectedIndex == 0)
                {
                    _channel = new TcpChannel(txtIp.Text.Trim(), (int)numTcpPort.Value);
                }
                else
                {
                    if (cbPort.SelectedItem == null)
                    {
                        MessageBox.Show("请选择串口");
                        return;
                    }
                    _channel = new RtuSerialChannel(cbPort.SelectedItem.ToString(),
                        int.Parse(cbBaud.SelectedItem.ToString()));
                }

                _channel.Open();
                btnConnect.Text = "断开";
                lblPlcStatus.Text = "已连接";
                lblPlcStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                CloseChannel();
                MessageBox.Show("PLC 连接失败：" + ex.Message);
            }
        }

        private void CloseChannel()
        {
            if (_channel != null)
            {
                try { _channel.Close(); } catch { }
                _channel.Dispose();
                _channel = null;
            }
        }

        // ===================== 结果处理（后台线程） =====================

        private void OnDetected(object sender, VisionDetectedEventArgs e)
        {
            VisionRecord rec = e.Record;

            // 入库放在后台线程：本窗体的 DbHelper 仅由该事件使用
            try
            {
                if (_db != null) _db.InsertVision(rec);
            }
            catch { }

            // 可选：把 OK/NG 写回 PLC。读图/算法异常不是产品 NG，不写回，避免误触发设备动作
            if (_writeEnabled && !rec.IsError && _channel != null && _channel.IsOpen)
            {
                try
                {
                    ushort value = rec.IsOk == 1 ? _okValue : _ngValue;
                    byte[] frame = _channel.BuildWriteSingleRequest(_writeSlave, _writeAddr, value);
                    lock (_writeLock)
                    {
                        _channel.Send(frame);
                    }
                }
                catch (Exception ex)
                {
                    BeginInvoke(new Action(() =>
                        lblStatus.Text = "写回 PLC 失败：" + ex.Message));
                }
            }

            try
            {
                BeginInvoke(new Action(() => AddGridRow(rec)));
            }
            catch { }
        }

        private void AddGridRow(VisionRecord r)
        {
            int idx = dgv.Rows.Add(
                r.DetectTime,
                r.ImageName,
                r.TargetCount,
                GetResultText(r),
                r.Message);

            // 标注图路径不单独占列，存到行 Tag，双击行时打开
            if (idx >= 0 && idx < dgv.Rows.Count)
                dgv.Rows[idx].Tag = r.ImagePath;

            while (dgv.Rows.Count > 2000) dgv.Rows.RemoveAt(0);
            lblStatus.Text = "已处理 " + dgv.Rows.Count + " 条";
        }

        /// <summary>
        /// 实时记录用 IsError 标记异常；历史记录没有该字段，用异常文案兜底识别，
        /// 避免把读图/算法失败显示成产品 NG。
        /// </summary>
        private static string GetResultText(VisionRecord r)
        {
            bool isError = r.IsError ||
                (!string.IsNullOrEmpty(r.Message) &&
                 (r.Message.Contains("失败") || r.Message.Contains("异常")));
            if (isError) return "异常";
            return r.IsOk == 1 ? "OK" : "NG";
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            if (_db == null) _db = new DbHelper(_dbPath);
            List<VisionRecord> list = _db.QueryVision(null, null, null);
            dgv.Rows.Clear();
            foreach (VisionRecord r in list) AddGridRow(r);
            lblStatus.Text = "历史记录 " + list.Count + " 条";
        }

        private void Dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // 标注图路径在 AddGridRow 时写入行 Tag
            string imgPath = dgv.Rows[e.RowIndex].Tag as string;
            if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(imgPath) { UseShellExecute = true });
                }
                catch { }
            }
        }

        private void VisionAutoForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopService();
            CloseChannel();
            if (_db != null) _db.Dispose();
        }
    }
}
