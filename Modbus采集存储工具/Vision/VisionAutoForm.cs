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
    public class VisionAutoForm : Form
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
            InitializeUi();
            LoadSettings();
        }

        private void InitializeUi()
        {
            Text = "自动视觉检测（文件夹模拟相机）";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1000, 760);
            MinimumSize = new Size(900, 640);
            Font = new Font("微软雅黑", 9F);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 240, Padding = new Padding(10, 8, 10, 4) };

            // ---------- 左：图像参数 ----------
            var gbImage = new GroupBox
            {
                Text = "图像轮询（模拟相机）",
                Location = new Point(10, 8),
                Size = new Size(470, 224)
            };

            AddLabel(gbImage, "图片目录", 14, 24);
            txtFolder = new TextBox { Location = new Point(78, 21), Size = new Size(250, 23) };
            var btnBrowse = new Button { Text = "浏览...", Location = new Point(334, 20), Size = new Size(58, 25) };
            btnBrowse.Click += (s, e) => BrowseFolder(txtFolder);

            AddLabel(gbImage, "结果目录", 14, 52);
            txtOut = new TextBox { Location = new Point(78, 49), Size = new Size(250, 23) };
            var btnOutBrowse = new Button { Text = "浏览...", Location = new Point(334, 48), Size = new Size(58, 25) };
            btnOutBrowse.Click += (s, e) => BrowseFolder(txtOut);

            AddLabel(gbImage, "阈值", 14, 82);
            numThreshold = NewNum(52, 79, 50, 0, 255, 128);
            AddLabel(gbImage, "最少", 112, 82);
            numMin = NewNum(146, 79, 45, 0, 9999, 1);
            AddLabel(gbImage, "最多", 200, 82);
            numMax = NewNum(234, 79, 45, 0, 9999, 1);
            AddLabel(gbImage, "间隔ms", 288, 82);
            numInterval = NewNum(336, 79, 60, 200, 60000, 2000);

            AddLabel(gbImage, "方式", 14, 111);
            cbMode = new ComboBox
            {
                Location = new Point(48, 108),
                Size = new Size(110, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbMode.Items.AddRange(new object[] { "连通域计数", "模板匹配" });
            cbMode.SelectedIndex = 0;
            cbMode.SelectedIndexChanged += (s, e) => UpdateModeUi();

            AddLabel(gbImage, "匹配度", 170, 111);
            numMatch = NewDecimal(218, 108, 55, 0.1m, 1m, 0.6m);

            AddLabel(gbImage, "模板图", 14, 141);
            txtTemplate = new TextBox { Location = new Point(78, 138), Size = new Size(250, 23) };
            btnTplBrowse = new Button { Text = "浏览...", Location = new Point(334, 137), Size = new Size(58, 25) };
            btnTplBrowse.Click += (s, e) => BrowseTemplate();

            AddLabel(gbImage, "ROI", 14, 169);
            AddLabel(gbImage, "X", 64, 169);
            numRoiX = NewNum(76, 166, 40, 0, 9999, 0);
            AddLabel(gbImage, "Y", 120, 169);
            numRoiY = NewNum(132, 166, 40, 0, 9999, 0);
            AddLabel(gbImage, "W", 176, 169);
            numRoiW = NewNum(188, 166, 40, 0, 9999, 0);
            AddLabel(gbImage, "H", 232, 169);
            numRoiH = NewNum(244, 166, 40, 0, 9999, 0);
            var lblRoiHint = new Label { Text = "宽高0=整图", Location = new Point(292, 169), Size = new Size(120, 17) };

            btnStart = new Button { Text = "开始检测", Location = new Point(78, 194), Size = new Size(90, 25) };
            btnStart.Click += BtnStart_Click;
            btnStop = new Button { Text = "停止", Location = new Point(176, 194), Size = new Size(90, 25), Enabled = false };
            btnStop.Click += BtnStop_Click;
            var lblHint = new Label { Text = "新图片自动处理", Location = new Point(276, 198), Size = new Size(180, 17) };

            gbImage.Controls.AddRange(new Control[]
            {
                txtFolder, btnBrowse, txtOut, btnOutBrowse,
                numThreshold, numMin, numMax, numInterval,
                cbMode, numMatch,
                txtTemplate, btnTplBrowse,
                numRoiX, numRoiY, numRoiW, numRoiH, lblRoiHint,
                btnStart, btnStop, lblHint
            });

            // ---------- 右：PLC 写回 ----------
            var gbPlc = new GroupBox
            {
                Text = "结果写回 PLC（可选，功能码 0x06）",
                Location = new Point(492, 8),
                Size = new Size(488, 224)
            };

            AddLabel(gbPlc, "方式", 14, 24);
            cbTrans = new ComboBox { Location = new Point(52, 21), Size = new Size(80, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cbTrans.Items.AddRange(new object[] { "TCP 网络", "串口 RTU" });
            cbTrans.SelectedIndex = 0;
            cbTrans.SelectedIndexChanged += (s, e) => UpdateTransportUi();

            AddLabel(gbPlc, "IP", 140, 24);
            txtIp = new TextBox { Location = new Point(166, 21), Size = new Size(105, 23), Text = "127.0.0.1" };
            AddLabel(gbPlc, "端口", 278, 24);
            numTcpPort = NewNum(312, 21, 55, 1, 65535, 502);

            AddLabel(gbPlc, "串口", 14, 52);
            cbPort = new ComboBox { Location = new Point(52, 49), Size = new Size(88, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            AddLabel(gbPlc, "波特率", 148, 52);
            cbBaud = new ComboBox { Location = new Point(188, 49), Size = new Size(70, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cbBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            cbBaud.SelectedItem = "9600";
            btnRefresh = new Button { Text = "刷新", Location = new Point(266, 48), Size = new Size(50, 25) };
            btnRefresh.Click += (s, e) => RefreshPorts();

            AddLabel(gbPlc, "从站", 14, 82);
            numSlave = NewNum(48, 79, 45, 1, 247, 1);
            AddLabel(gbPlc, "地址", 102, 82);
            numAddr = NewNum(136, 79, 55, 0, 65535, 0);
            AddLabel(gbPlc, "OK值", 200, 82);
            numOk = NewNum(244, 79, 50, 0, 65535, 1);
            AddLabel(gbPlc, "NG值", 302, 82);
            numNg = NewNum(344, 79, 50, 0, 65535, 0);

            chkWrite = new CheckBox { Text = "检测后自动写回", Location = new Point(14, 108), Size = new Size(140, 20), Checked = true };
            btnConnect = new Button { Text = "连接PLC", Location = new Point(300, 104), Size = new Size(80, 25) };
            btnConnect.Click += BtnConnect_Click;
            lblPlcStatus = new Label { Text = "未连接", Location = new Point(388, 108), Size = new Size(90, 17), ForeColor = Color.Gray };

            gbPlc.Controls.AddRange(new Control[]
            {
                cbTrans, txtIp, numTcpPort,
                cbPort, cbBaud, btnRefresh,
                numSlave, numAddr, numOk, numNg,
                chkWrite, btnConnect, lblPlcStatus
            });

            pnlTop.Controls.Add(gbImage);
            pnlTop.Controls.Add(gbPlc);

            // ---------- 结果表格 ----------
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "时间", Name = "colTime" },
                new DataGridViewTextBoxColumn { HeaderText = "图片", Name = "colName" },
                new DataGridViewTextBoxColumn { HeaderText = "目标数", Name = "colCount" },
                new DataGridViewTextBoxColumn { HeaderText = "判定", Name = "colResult" },
                new DataGridViewTextBoxColumn { HeaderText = "说明", Name = "colMsg" }
            });
            dgv.CellDoubleClick += Dgv_CellDoubleClick;

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 30 };
            btnHistory = new Button { Text = "加载历史记录", Location = new Point(10, 4), Size = new Size(100, 23) };
            btnHistory.Click += BtnHistory_Click;
            lblStatus = new Label { Text = "就绪", Location = new Point(120, 7), Size = new Size(820, 17) };
            pnlBottom.Controls.Add(btnHistory);
            pnlBottom.Controls.Add(lblStatus);

            Controls.Add(dgv);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);

            Load += (s, e) => RefreshPorts();
            FormClosing += VisionAutoForm_FormClosing;
        }

        private static void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true });
        }

        private static NumericUpDown NewNum(int x, int y, int w, int min, int max, int val)
        {
            return new NumericUpDown
            {
                Location = new Point(x, y),
                Size = new Size(w, 23),
                Minimum = min,
                Maximum = max,
                Value = val
            };
        }

        private static NumericUpDown NewDecimal(int x, int y, int w, decimal min, decimal max, decimal val)
        {
            return new NumericUpDown
            {
                Location = new Point(x, y),
                Size = new Size(w, 23),
                Minimum = min,
                Maximum = max,
                DecimalPlaces = 2,
                Increment = 0.05m,
                Value = val
            };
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
