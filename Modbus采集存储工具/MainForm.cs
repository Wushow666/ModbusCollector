using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Windows.Forms;
using ModbusCollector.Core;
using ModbusCollector.Data;
using ModbusCollector.Models;
using ModbusCollector.Vision;

namespace ModbusCollector
{
    public partial class MainForm : Form
    {
        private DbHelper _db;
        private Collector _collector;
        private readonly string _dbPath;

        public MainForm()
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "ModbusData.db");
            InitializeComponent();
            LoadDefaults();
        }

        // ===================== 下拉框默认值 =====================

        private void LoadDefaults()
        {
            RefreshPorts();
            cbBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            cbBaud.SelectedItem = "9600";

            cbTransport.Items.AddRange(new object[] { "串口 RTU", "TCP 网络" });
            cbTransport.SelectedIndex = 0;
            txtIp.Text = "127.0.0.1";
            numTcpPort.Minimum = 1;
            numTcpPort.Maximum = 65535;
            numTcpPort.Value = 502;
            cbTransport.SelectedIndexChanged += (s, e) => UpdateTransportUi();
            UpdateTransportUi();

            numSlave.Minimum = 1; numSlave.Maximum = 247; numSlave.Value = 1;
            numStart.Minimum = 0; numStart.Maximum = 65535; numStart.Value = 0;
            numCount.Minimum = 1; numCount.Maximum = 125; numCount.Value = 1;
            numPeriod.Minimum = 200; numPeriod.Maximum = 60000; numPeriod.Value = 1000;

            numQSlave.Minimum = 0; numQSlave.Maximum = 247; numQSlave.Value = 0;
            numQReg.Minimum = 0; numQReg.Maximum = 65535; numQReg.Value = 0;

            cbStatus.Items.AddRange(new object[] { "全部", "正常", "异常" });
            cbStatus.SelectedIndex = 0;

            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Now;

            LoadConfig();
        }

        // ===================== JSON 配置持久化 =====================

        private void LoadConfig()
        {
            AppConfig cfg = ConfigStore.Load();

            cbTransport.SelectedIndex = cfg.Transport == "TCP" ? 1 : 0;

            if (!string.IsNullOrEmpty(cfg.PortName) && cbPort.Items.Contains(cfg.PortName))
                cbPort.SelectedItem = cfg.PortName;
            else if (cbPort.Items.Count > 0)
                cbPort.SelectedIndex = 0;

            if (cbBaud.Items.Contains(cfg.BaudRate.ToString()))
                cbBaud.SelectedItem = cfg.BaudRate.ToString();

            txtIp.Text = cfg.IpAddress;
            numTcpPort.Value = ClampDecimal(cfg.TcpPort, 1, 65535);
            numSlave.Value = ClampDecimal(cfg.SlaveAddr, 1, 247);
            numStart.Value = ClampDecimal(cfg.StartAddr, 0, 65535);
            numCount.Value = ClampDecimal(cfg.Count, 1, 125);
            numPeriod.Value = ClampDecimal(cfg.PeriodMs, 200, 60000);

            UpdateTransportUi();
        }

        private static decimal ClampDecimal(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private void SaveConfig()
        {
            // 先读旧配置，只更新采集相关字段，保留视觉检测/写回配置
            AppConfig cfg = ConfigStore.Load();
            cfg.Transport = cbTransport.SelectedIndex == 1 ? "TCP" : "RTU";
            cfg.PortName = cbPort.SelectedItem == null ? "" : cbPort.SelectedItem.ToString();
            cfg.BaudRate = int.Parse(cbBaud.SelectedItem.ToString());
            cfg.IpAddress = txtIp.Text.Trim();
            cfg.TcpPort = (int)numTcpPort.Value;
            cfg.SlaveAddr = (int)numSlave.Value;
            cfg.StartAddr = (int)numStart.Value;
            cfg.Count = (int)numCount.Value;
            cfg.PeriodMs = (int)numPeriod.Value;
            ConfigStore.Save(cfg);
        }

        private void RefreshPorts()
        {
            string keep = cbPort.SelectedItem == null ? null : cbPort.SelectedItem.ToString();
            cbPort.Items.Clear();
            cbPort.Items.AddRange(SerialPort.GetPortNames());
            if (keep != null && cbPort.Items.Contains(keep)) cbPort.SelectedItem = keep;
            else if (cbPort.Items.Count > 0) cbPort.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshPorts();
        }

        // ===================== 采集启停 =====================

        private void btnStart_Click(object sender, EventArgs e)
        {
            bool useTcp = cbTransport.SelectedIndex == 1;

            var settings = new CollectorSettings
            {
                SlaveAddr = (int)numSlave.Value,
                StartAddr = (ushort)numStart.Value,
                Count = (ushort)numCount.Value,
                PeriodMs = (int)numPeriod.Value
            };

            IModbusChannel channel;

            if (useTcp)
            {
                string ip = txtIp.Text.Trim();
                if (string.IsNullOrEmpty(ip)) { MessageBox.Show("请输入 TCP 服务器 IP 地址"); return; }

                settings.UseTcp = true;
                settings.IpAddress = ip;
                settings.TcpPort = (int)numTcpPort.Value;
                channel = new TcpChannel(ip, settings.TcpPort);
            }
            else
            {
                if (cbPort.SelectedItem == null) { MessageBox.Show("请选择串口号"); return; }
                if (cbBaud.SelectedItem == null) { MessageBox.Show("请选择波特率"); return; }

                settings.UseTcp = false;
                settings.PortName = cbPort.SelectedItem.ToString();
                settings.BaudRate = int.Parse(cbBaud.SelectedItem.ToString());
                channel = new RtuSerialChannel(settings.PortName, settings.BaudRate);
            }

            if (_db == null) _db = new DbHelper(_dbPath);

            _collector = new Collector(settings, channel, _db);
            _collector.RecordsReady += OnRecordsReady;
            _collector.OnLog += OnLog;

            try
            {
                _collector.Start();
                SaveConfig();
                SetParamEnabled(false);
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex)
            {
                string tip = useTcp ? "TCP 连接失败：" : "串口打开失败：";
                MessageBox.Show(tip + ex.Message);
                OnLog(tip + ex.Message);
                _collector = null;
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (_collector != null)
            {
                _collector.Stop();
                _collector.RecordsReady -= OnRecordsReady;
                _collector.OnLog -= OnLog;
                _collector = null;
            }
            SetParamEnabled(true);
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        private void SetParamEnabled(bool enabled)
        {
            numSlave.Enabled = enabled;
            numStart.Enabled = enabled;
            numCount.Enabled = enabled;
            numPeriod.Enabled = enabled;
            cbTransport.Enabled = enabled;

            if (enabled)
            {
                // 停止态：按当前通信方式启用对应参数组
                UpdateTransportUi();
            }
            else
            {
                // 采集态：链路参数全部锁定
                cbPort.Enabled = false;
                cbBaud.Enabled = false;
                btnRefresh.Enabled = false;
                txtIp.Enabled = false;
                numTcpPort.Enabled = false;
            }
        }

        private void UpdateTransportUi()
        {
            bool tcp = cbTransport.SelectedIndex == 1;
            cbPort.Enabled = !tcp;
            cbBaud.Enabled = !tcp;
            btnRefresh.Enabled = !tcp;
            txtIp.Enabled = tcp;
            numTcpPort.Enabled = tcp;
        }

        // ===================== 事件回传（后台线程 → 主线程） =====================

        private void OnRecordsReady(List<CollectRecord> records)
        {
            if (dgv.InvokeRequired)
            {
                dgv.BeginInvoke(new Action(() => OnRecordsReady(records)));
                return;
            }
            AppendRows(records);
        }

        private void OnLog(string msg)
        {
            if (lblStatus.InvokeRequired)
            {
                lblStatus.BeginInvoke(new Action(() => OnLog(msg)));
                return;
            }
            lblStatus.Text = msg;
        }

        // ===================== 表格 / 查询 / 导出 =====================

        private void FillGrid(List<CollectRecord> records)
        {
            dgv.Rows.Clear();
            foreach (CollectRecord r in records) AddRow(r);
        }

        private void AppendRows(List<CollectRecord> records)
        {
            foreach (CollectRecord r in records) AddRow(r);
            while (dgv.Rows.Count > 2000) dgv.Rows.RemoveAt(0);
        }

        private void AddRow(CollectRecord r)
        {
            dgv.Rows.Add(
                r.CollectTime,
                r.SlaveAddr,
                r.RegAddr,
                r.RegValue,
                r.Status == 0 ? "正常" : "异常");
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            if (_db == null) { MessageBox.Show("数据库尚未初始化，请先开始一次采集"); return; }

            int? slave = numQSlave.Value > 0 ? (int?)numQSlave.Value : null;
            int? reg = numQReg.Value > 0 ? (int?)numQReg.Value : null;
            // 0=全部(null)，1=正常(0)，2=异常(1)
            int? status = null;
            if (cbStatus.SelectedIndex == 1) status = 0;
            else if (cbStatus.SelectedIndex == 2) status = 1;

            List<CollectRecord> list = _db.Query(
                dtpStart.Value.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                dtpEnd.Value.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                slave, reg, status);
            FillGrid(list);
            OnLog("查询到 " + list.Count + " 条记录");
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            if (_db == null) { MessageBox.Show("数据库尚未初始化，请先开始一次采集"); return; }
            FillGrid(_db.Query(null, null, null, null, null));
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0) { MessageBox.Show("当前没有可导出的数据"); return; }

            var sfd = new SaveFileDialog
            {
                Filter = "CSV 文件(*.csv)|*.csv",
                FileName = "Modbus采集_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // 带 BOM，Excel 打开中文不乱码
                using (var sw = new StreamWriter(sfd.FileName, false, new System.Text.UTF8Encoding(true)))
                {
                    sw.WriteLine("时间,从站,寄存器地址,数值,状态");
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        sw.WriteLine(string.Format("{0},{1},{2},{3},{4}",
                            row.Cells[0].Value, row.Cells[1].Value, row.Cells[2].Value,
                            row.Cells[3].Value, row.Cells[4].Value));
                    }
                }
                OnLog("已导出：" + sfd.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("导出失败：" + ex.Message);
            }
        }

        private void btnVision_Click(object sender, EventArgs e)
        {
            using (var f = new VisionDetectForm()) f.ShowDialog(this);
        }

        private void btnAutoVision_Click(object sender, EventArgs e)
        {
            // 复用主窗体的数据库路径，视觉记录与采集记录在同一个 SQLite 库
            using (var f = new VisionAutoForm(_dbPath)) f.ShowDialog(this);
        }

        // ===================== 退出清理 =====================

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (_collector != null) _collector.Stop();
            if (_db != null) _db.Dispose();
        }
    }
}
