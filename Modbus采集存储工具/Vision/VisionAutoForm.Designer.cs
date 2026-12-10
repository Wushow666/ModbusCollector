namespace ModbusCollector.Vision
{
    partial class VisionAutoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.gbImage = new System.Windows.Forms.GroupBox();
            this.lblFolder = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblOut = new System.Windows.Forms.Label();
            this.txtOut = new System.Windows.Forms.TextBox();
            this.btnOutBrowse = new System.Windows.Forms.Button();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.numThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblMin = new System.Windows.Forms.Label();
            this.numMin = new System.Windows.Forms.NumericUpDown();
            this.lblMax = new System.Windows.Forms.Label();
            this.numMax = new System.Windows.Forms.NumericUpDown();
            this.lblInterval = new System.Windows.Forms.Label();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.lblMode = new System.Windows.Forms.Label();
            this.cbMode = new System.Windows.Forms.ComboBox();
            this.lblMatch = new System.Windows.Forms.Label();
            this.numMatch = new System.Windows.Forms.NumericUpDown();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.txtTemplate = new System.Windows.Forms.TextBox();
            this.btnTplBrowse = new System.Windows.Forms.Button();
            this.lblRoi = new System.Windows.Forms.Label();
            this.lblRoiX = new System.Windows.Forms.Label();
            this.numRoiX = new System.Windows.Forms.NumericUpDown();
            this.lblRoiY = new System.Windows.Forms.Label();
            this.numRoiY = new System.Windows.Forms.NumericUpDown();
            this.lblRoiW = new System.Windows.Forms.Label();
            this.numRoiW = new System.Windows.Forms.NumericUpDown();
            this.lblRoiH = new System.Windows.Forms.Label();
            this.numRoiH = new System.Windows.Forms.NumericUpDown();
            this.lblRoiHint = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.gbPlc = new System.Windows.Forms.GroupBox();
            this.lblTrans = new System.Windows.Forms.Label();
            this.cbTrans = new System.Windows.Forms.ComboBox();
            this.lblIp = new System.Windows.Forms.Label();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.numTcpPort = new System.Windows.Forms.NumericUpDown();
            this.lblSerial = new System.Windows.Forms.Label();
            this.cbPort = new System.Windows.Forms.ComboBox();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cbBaud = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSlave = new System.Windows.Forms.Label();
            this.numSlave = new System.Windows.Forms.NumericUpDown();
            this.lblAddr = new System.Windows.Forms.Label();
            this.numAddr = new System.Windows.Forms.NumericUpDown();
            this.lblOk = new System.Windows.Forms.Label();
            this.numOk = new System.Windows.Forms.NumericUpDown();
            this.lblNg = new System.Windows.Forms.Label();
            this.numNg = new System.Windows.Forms.NumericUpDown();
            this.chkWrite = new System.Windows.Forms.CheckBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblPlcStatus = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMsg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnHistory = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.gbImage.SuspendLayout();
            this.gbPlc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMatch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoiX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoiY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoiW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoiH)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTcpPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAddr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.Controls.Add(this.gbImage);
            this.pnlTop.Controls.Add(this.gbPlc);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 240;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlTop.Size = new System.Drawing.Size(1000, 240);
            //
            // gbImage
            //
            this.gbImage.Controls.Add(this.lblFolder);
            this.gbImage.Controls.Add(this.txtFolder);
            this.gbImage.Controls.Add(this.btnBrowse);
            this.gbImage.Controls.Add(this.lblOut);
            this.gbImage.Controls.Add(this.txtOut);
            this.gbImage.Controls.Add(this.btnOutBrowse);
            this.gbImage.Controls.Add(this.lblThreshold);
            this.gbImage.Controls.Add(this.numThreshold);
            this.gbImage.Controls.Add(this.lblMin);
            this.gbImage.Controls.Add(this.numMin);
            this.gbImage.Controls.Add(this.lblMax);
            this.gbImage.Controls.Add(this.numMax);
            this.gbImage.Controls.Add(this.lblInterval);
            this.gbImage.Controls.Add(this.numInterval);
            this.gbImage.Controls.Add(this.lblMode);
            this.gbImage.Controls.Add(this.cbMode);
            this.gbImage.Controls.Add(this.lblMatch);
            this.gbImage.Controls.Add(this.numMatch);
            this.gbImage.Controls.Add(this.lblTemplate);
            this.gbImage.Controls.Add(this.txtTemplate);
            this.gbImage.Controls.Add(this.btnTplBrowse);
            this.gbImage.Controls.Add(this.lblRoi);
            this.gbImage.Controls.Add(this.lblRoiX);
            this.gbImage.Controls.Add(this.numRoiX);
            this.gbImage.Controls.Add(this.lblRoiY);
            this.gbImage.Controls.Add(this.numRoiY);
            this.gbImage.Controls.Add(this.lblRoiW);
            this.gbImage.Controls.Add(this.numRoiW);
            this.gbImage.Controls.Add(this.lblRoiH);
            this.gbImage.Controls.Add(this.numRoiH);
            this.gbImage.Controls.Add(this.lblRoiHint);
            this.gbImage.Controls.Add(this.btnStart);
            this.gbImage.Controls.Add(this.btnStop);
            this.gbImage.Controls.Add(this.lblHint);
            this.gbImage.Location = new System.Drawing.Point(10, 8);
            this.gbImage.Name = "gbImage";
            this.gbImage.Size = new System.Drawing.Size(470, 224);
            this.gbImage.TabStop = false;
            this.gbImage.Text = "图像轮询（模拟相机）";
            //
            // lblFolder
            //
            this.lblFolder.AutoSize = true;
            this.lblFolder.Location = new System.Drawing.Point(14, 24);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Text = "图片目录";
            //
            // txtFolder
            //
            this.txtFolder.Location = new System.Drawing.Point(78, 21);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(250, 23);
            //
            // btnBrowse
            //
            this.btnBrowse.Location = new System.Drawing.Point(334, 20);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(58, 25);
            this.btnBrowse.Text = "浏览...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            //
            // lblOut
            //
            this.lblOut.AutoSize = true;
            this.lblOut.Location = new System.Drawing.Point(14, 52);
            this.lblOut.Name = "lblOut";
            this.lblOut.Text = "结果目录";
            //
            // txtOut
            //
            this.txtOut.Location = new System.Drawing.Point(78, 49);
            this.txtOut.Name = "txtOut";
            this.txtOut.Size = new System.Drawing.Size(250, 23);
            //
            // btnOutBrowse
            //
            this.btnOutBrowse.Location = new System.Drawing.Point(334, 48);
            this.btnOutBrowse.Name = "btnOutBrowse";
            this.btnOutBrowse.Size = new System.Drawing.Size(58, 25);
            this.btnOutBrowse.Text = "浏览...";
            this.btnOutBrowse.UseVisualStyleBackColor = true;
            //
            // lblThreshold
            //
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new System.Drawing.Point(14, 82);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Text = "阈值";
            //
            // numThreshold
            //
            this.numThreshold.Location = new System.Drawing.Point(52, 79);
            this.numThreshold.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numThreshold.Name = "numThreshold";
            this.numThreshold.Size = new System.Drawing.Size(50, 23);
            this.numThreshold.Value = new decimal(new int[] { 128, 0, 0, 0 });
            //
            // lblMin
            //
            this.lblMin.AutoSize = true;
            this.lblMin.Location = new System.Drawing.Point(112, 82);
            this.lblMin.Name = "lblMin";
            this.lblMin.Text = "最少";
            //
            // numMin
            //
            this.numMin.Location = new System.Drawing.Point(146, 79);
            this.numMin.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numMin.Name = "numMin";
            this.numMin.Size = new System.Drawing.Size(45, 23);
            this.numMin.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblMax
            //
            this.lblMax.AutoSize = true;
            this.lblMax.Location = new System.Drawing.Point(200, 82);
            this.lblMax.Name = "lblMax";
            this.lblMax.Text = "最多";
            //
            // numMax
            //
            this.numMax.Location = new System.Drawing.Point(234, 79);
            this.numMax.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numMax.Name = "numMax";
            this.numMax.Size = new System.Drawing.Size(45, 23);
            this.numMax.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblInterval
            //
            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(288, 82);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Text = "间隔ms";
            //
            // numInterval
            //
            this.numInterval.Location = new System.Drawing.Point(336, 79);
            this.numInterval.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            this.numInterval.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(60, 23);
            this.numInterval.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            //
            // lblMode
            //
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(14, 111);
            this.lblMode.Name = "lblMode";
            this.lblMode.Text = "方式";
            //
            // cbMode
            //
            this.cbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMode.Items.AddRange(new object[] { "连通域计数", "模板匹配" });
            this.cbMode.Location = new System.Drawing.Point(48, 108);
            this.cbMode.Name = "cbMode";
            this.cbMode.SelectedIndex = 0;
            this.cbMode.Size = new System.Drawing.Size(110, 23);
            //
            // lblMatch
            //
            this.lblMatch.AutoSize = true;
            this.lblMatch.Location = new System.Drawing.Point(170, 111);
            this.lblMatch.Name = "lblMatch";
            this.lblMatch.Text = "匹配度";
            //
            // numMatch
            //
            this.numMatch.DecimalPlaces = 2;
            this.numMatch.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            this.numMatch.Location = new System.Drawing.Point(218, 108);
            this.numMatch.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMatch.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            this.numMatch.Name = "numMatch";
            this.numMatch.Size = new System.Drawing.Size(55, 23);
            this.numMatch.Value = new decimal(new int[] { 6, 0, 0, 65536 });
            //
            // lblTemplate
            //
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.Location = new System.Drawing.Point(14, 141);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Text = "模板图";
            //
            // txtTemplate
            //
            this.txtTemplate.Location = new System.Drawing.Point(78, 138);
            this.txtTemplate.Name = "txtTemplate";
            this.txtTemplate.Size = new System.Drawing.Size(250, 23);
            //
            // btnTplBrowse
            //
            this.btnTplBrowse.Location = new System.Drawing.Point(334, 137);
            this.btnTplBrowse.Name = "btnTplBrowse";
            this.btnTplBrowse.Size = new System.Drawing.Size(58, 25);
            this.btnTplBrowse.Text = "浏览...";
            this.btnTplBrowse.UseVisualStyleBackColor = true;
            //
            // lblRoi
            //
            this.lblRoi.AutoSize = true;
            this.lblRoi.Location = new System.Drawing.Point(14, 169);
            this.lblRoi.Name = "lblRoi";
            this.lblRoi.Text = "ROI";
            //
            // lblRoiX
            //
            this.lblRoiX.AutoSize = true;
            this.lblRoiX.Location = new System.Drawing.Point(64, 169);
            this.lblRoiX.Name = "lblRoiX";
            this.lblRoiX.Text = "X";
            //
            // numRoiX
            //
            this.numRoiX.Location = new System.Drawing.Point(76, 166);
            this.numRoiX.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numRoiX.Name = "numRoiX";
            this.numRoiX.Size = new System.Drawing.Size(40, 23);
            //
            // lblRoiY
            //
            this.lblRoiY.AutoSize = true;
            this.lblRoiY.Location = new System.Drawing.Point(120, 169);
            this.lblRoiY.Name = "lblRoiY";
            this.lblRoiY.Text = "Y";
            //
            // numRoiY
            //
            this.numRoiY.Location = new System.Drawing.Point(132, 166);
            this.numRoiY.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numRoiY.Name = "numRoiY";
            this.numRoiY.Size = new System.Drawing.Size(40, 23);
            //
            // lblRoiW
            //
            this.lblRoiW.AutoSize = true;
            this.lblRoiW.Location = new System.Drawing.Point(176, 169);
            this.lblRoiW.Name = "lblRoiW";
            this.lblRoiW.Text = "W";
            //
            // numRoiW
            //
            this.numRoiW.Location = new System.Drawing.Point(188, 166);
            this.numRoiW.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numRoiW.Name = "numRoiW";
            this.numRoiW.Size = new System.Drawing.Size(40, 23);
            //
            // lblRoiH
            //
            this.lblRoiH.AutoSize = true;
            this.lblRoiH.Location = new System.Drawing.Point(232, 169);
            this.lblRoiH.Name = "lblRoiH";
            this.lblRoiH.Text = "H";
            //
            // numRoiH
            //
            this.numRoiH.Location = new System.Drawing.Point(244, 166);
            this.numRoiH.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numRoiH.Name = "numRoiH";
            this.numRoiH.Size = new System.Drawing.Size(40, 23);
            //
            // lblRoiHint
            //
            this.lblRoiHint.AutoSize = true;
            this.lblRoiHint.Location = new System.Drawing.Point(292, 169);
            this.lblRoiHint.Name = "lblRoiHint";
            this.lblRoiHint.Size = new System.Drawing.Size(72, 17);
            this.lblRoiHint.Text = "宽高0=整图";
            //
            // btnStart
            //
            this.btnStart.Location = new System.Drawing.Point(78, 194);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(90, 25);
            this.btnStart.Text = "开始检测";
            this.btnStart.UseVisualStyleBackColor = true;
            //
            // btnStop
            //
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(176, 194);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(90, 25);
            this.btnStop.Text = "停止";
            this.btnStop.UseVisualStyleBackColor = true;
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(276, 198);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(96, 17);
            this.lblHint.Text = "新图片自动处理";
            //
            // gbPlc
            //
            this.gbPlc.Controls.Add(this.lblTrans);
            this.gbPlc.Controls.Add(this.cbTrans);
            this.gbPlc.Controls.Add(this.lblIp);
            this.gbPlc.Controls.Add(this.txtIp);
            this.gbPlc.Controls.Add(this.lblPort);
            this.gbPlc.Controls.Add(this.numTcpPort);
            this.gbPlc.Controls.Add(this.lblSerial);
            this.gbPlc.Controls.Add(this.cbPort);
            this.gbPlc.Controls.Add(this.lblBaud);
            this.gbPlc.Controls.Add(this.cbBaud);
            this.gbPlc.Controls.Add(this.btnRefresh);
            this.gbPlc.Controls.Add(this.lblSlave);
            this.gbPlc.Controls.Add(this.numSlave);
            this.gbPlc.Controls.Add(this.lblAddr);
            this.gbPlc.Controls.Add(this.numAddr);
            this.gbPlc.Controls.Add(this.lblOk);
            this.gbPlc.Controls.Add(this.numOk);
            this.gbPlc.Controls.Add(this.lblNg);
            this.gbPlc.Controls.Add(this.numNg);
            this.gbPlc.Controls.Add(this.chkWrite);
            this.gbPlc.Controls.Add(this.btnConnect);
            this.gbPlc.Controls.Add(this.lblPlcStatus);
            this.gbPlc.Location = new System.Drawing.Point(492, 8);
            this.gbPlc.Name = "gbPlc";
            this.gbPlc.Size = new System.Drawing.Size(488, 224);
            this.gbPlc.TabStop = false;
            this.gbPlc.Text = "结果写回 PLC（可选，功能码 0x06）";
            //
            // lblTrans
            //
            this.lblTrans.AutoSize = true;
            this.lblTrans.Location = new System.Drawing.Point(14, 24);
            this.lblTrans.Name = "lblTrans";
            this.lblTrans.Text = "方式";
            //
            // cbTrans
            //
            this.cbTrans.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTrans.Items.AddRange(new object[] { "TCP 网络", "串口 RTU" });
            this.cbTrans.Location = new System.Drawing.Point(52, 21);
            this.cbTrans.Name = "cbTrans";
            this.cbTrans.SelectedIndex = 0;
            this.cbTrans.Size = new System.Drawing.Size(80, 23);
            //
            // lblIp
            //
            this.lblIp.AutoSize = true;
            this.lblIp.Location = new System.Drawing.Point(140, 24);
            this.lblIp.Name = "lblIp";
            this.lblIp.Text = "IP";
            //
            // txtIp
            //
            this.txtIp.Location = new System.Drawing.Point(166, 21);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(105, 23);
            this.txtIp.Text = "127.0.0.1";
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(278, 24);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "端口";
            //
            // numTcpPort
            //
            this.numTcpPort.Location = new System.Drawing.Point(312, 21);
            this.numTcpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numTcpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTcpPort.Name = "numTcpPort";
            this.numTcpPort.Size = new System.Drawing.Size(55, 23);
            this.numTcpPort.Value = new decimal(new int[] { 502, 0, 0, 0 });
            //
            // lblSerial
            //
            this.lblSerial.AutoSize = true;
            this.lblSerial.Location = new System.Drawing.Point(14, 52);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Text = "串口";
            //
            // cbPort
            //
            this.cbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPort.Location = new System.Drawing.Point(52, 49);
            this.cbPort.Name = "cbPort";
            this.cbPort.Size = new System.Drawing.Size(88, 23);
            //
            // lblBaud
            //
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(148, 52);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Text = "波特率";
            //
            // cbBaud
            //
            this.cbBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            this.cbBaud.Location = new System.Drawing.Point(188, 49);
            this.cbBaud.Name = "cbBaud";
            this.cbBaud.SelectedItem = "9600";
            this.cbBaud.Size = new System.Drawing.Size(70, 23);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(266, 48);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(50, 25);
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            //
            // lblSlave
            //
            this.lblSlave.AutoSize = true;
            this.lblSlave.Location = new System.Drawing.Point(14, 82);
            this.lblSlave.Name = "lblSlave";
            this.lblSlave.Text = "从站";
            //
            // numSlave
            //
            this.numSlave.Location = new System.Drawing.Point(48, 79);
            this.numSlave.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
            this.numSlave.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSlave.Name = "numSlave";
            this.numSlave.Size = new System.Drawing.Size(45, 23);
            this.numSlave.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblAddr
            //
            this.lblAddr.AutoSize = true;
            this.lblAddr.Location = new System.Drawing.Point(102, 82);
            this.lblAddr.Name = "lblAddr";
            this.lblAddr.Text = "地址";
            //
            // numAddr
            //
            this.numAddr.Location = new System.Drawing.Point(136, 79);
            this.numAddr.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numAddr.Name = "numAddr";
            this.numAddr.Size = new System.Drawing.Size(55, 23);
            //
            // lblOk
            //
            this.lblOk.AutoSize = true;
            this.lblOk.Location = new System.Drawing.Point(200, 82);
            this.lblOk.Name = "lblOk";
            this.lblOk.Text = "OK值";
            //
            // numOk
            //
            this.numOk.Location = new System.Drawing.Point(244, 79);
            this.numOk.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numOk.Name = "numOk";
            this.numOk.Size = new System.Drawing.Size(50, 23);
            this.numOk.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblNg
            //
            this.lblNg.AutoSize = true;
            this.lblNg.Location = new System.Drawing.Point(302, 82);
            this.lblNg.Name = "lblNg";
            this.lblNg.Text = "NG值";
            //
            // numNg
            //
            this.numNg.Location = new System.Drawing.Point(344, 79);
            this.numNg.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numNg.Name = "numNg";
            this.numNg.Size = new System.Drawing.Size(50, 23);
            //
            // chkWrite
            //
            this.chkWrite.Checked = true;
            this.chkWrite.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkWrite.Location = new System.Drawing.Point(14, 108);
            this.chkWrite.Name = "chkWrite";
            this.chkWrite.Size = new System.Drawing.Size(140, 20);
            this.chkWrite.Text = "检测后自动写回";
            this.chkWrite.UseVisualStyleBackColor = true;
            //
            // btnConnect
            //
            this.btnConnect.Location = new System.Drawing.Point(300, 104);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(80, 25);
            this.btnConnect.Text = "连接PLC";
            this.btnConnect.UseVisualStyleBackColor = true;
            //
            // lblPlcStatus
            //
            this.lblPlcStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblPlcStatus.Location = new System.Drawing.Point(388, 108);
            this.lblPlcStatus.Name = "lblPlcStatus";
            this.lblPlcStatus.Size = new System.Drawing.Size(90, 17);
            this.lblPlcStatus.Text = "未连接";
            //
            // dgv
            //
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colTime,
                this.colName,
                this.colCount,
                this.colResult,
                this.colMsg});
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 240);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(1000, 490);
            //
            // colTime
            //
            this.colTime.HeaderText = "时间";
            this.colTime.Name = "colTime";
            //
            // colName
            //
            this.colName.HeaderText = "图片";
            this.colName.Name = "colName";
            //
            // colCount
            //
            this.colCount.HeaderText = "目标数";
            this.colCount.Name = "colCount";
            //
            // colResult
            //
            this.colResult.HeaderText = "判定";
            this.colResult.Name = "colResult";
            //
            // colMsg
            //
            this.colMsg.HeaderText = "说明";
            this.colMsg.Name = "colMsg";
            //
            // pnlBottom
            //
            this.pnlBottom.Controls.Add(this.btnHistory);
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 730);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1000, 30);
            //
            // btnHistory
            //
            this.btnHistory.Location = new System.Drawing.Point(10, 4);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(100, 23);
            this.btnHistory.Text = "加载历史记录";
            this.btnHistory.UseVisualStyleBackColor = true;
            //
            // lblStatus
            //
            this.lblStatus.Location = new System.Drawing.Point(120, 7);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(820, 17);
            this.lblStatus.Text = "就绪";
            //
            // VisionAutoForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 760);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 640);
            this.Name = "VisionAutoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "自动视觉检测（文件夹模拟相机）";
            this.pnlTop.ResumeLayout(false);
            this.gbImage.ResumeLayout(false);
            this.gbImage.PerformLayout();
            this.gbPlc.ResumeLayout(false);
            this.gbPlc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMatch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoiX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoiY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoiW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoiH)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTcpPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAddr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.GroupBox gbImage;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblOut;
        private System.Windows.Forms.Button btnOutBrowse;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblMatch;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.Label lblRoi;
        private System.Windows.Forms.Label lblRoiX;
        private System.Windows.Forms.Label lblRoiY;
        private System.Windows.Forms.Label lblRoiW;
        private System.Windows.Forms.Label lblRoiH;
        private System.Windows.Forms.Label lblRoiHint;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox gbPlc;
        private System.Windows.Forms.Label lblTrans;
        private System.Windows.Forms.Label lblIp;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblSerial;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.Label lblSlave;
        private System.Windows.Forms.Label lblAddr;
        private System.Windows.Forms.Label lblOk;
        private System.Windows.Forms.Label lblNg;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResult;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMsg;
        private System.Windows.Forms.Panel pnlBottom;
    }
}
