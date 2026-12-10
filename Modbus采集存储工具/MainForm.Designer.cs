namespace ModbusCollector
{
    partial class MainForm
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
            this.btnAutoVision = new System.Windows.Forms.Button();
            this.btnVision = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.numPeriod = new System.Windows.Forms.NumericUpDown();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.numCount = new System.Windows.Forms.NumericUpDown();
            this.lblCount = new System.Windows.Forms.Label();
            this.numStart = new System.Windows.Forms.NumericUpDown();
            this.lblStartAddr = new System.Windows.Forms.Label();
            this.numSlave = new System.Windows.Forms.NumericUpDown();
            this.lblSlave = new System.Windows.Forms.Label();
            this.cbBaud = new System.Windows.Forms.ComboBox();
            this.lblBaud = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cbPort = new System.Windows.Forms.ComboBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.numTcpPort = new System.Windows.Forms.NumericUpDown();
            this.lblTcpPort = new System.Windows.Forms.Label();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.lblIp = new System.Windows.Forms.Label();
            this.cbTransport = new System.Windows.Forms.ComboBox();
            this.lblTransport = new System.Windows.Forms.Label();
            this.pnlQuery = new System.Windows.Forms.Panel();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnQuery = new System.Windows.Forms.Button();
            this.numQReg = new System.Windows.Forms.NumericUpDown();
            this.lblQReg = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.lblQStatus = new System.Windows.Forms.Label();
            this.numQSlave = new System.Windows.Forms.NumericUpDown();
            this.lblQSlave = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblQEnd = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblQStart = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSlave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTcpPort)).BeginInit();
            this.pnlQuery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQReg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQSlave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.Controls.Add(this.btnAutoVision);
            this.pnlTop.Controls.Add(this.btnVision);
            this.pnlTop.Controls.Add(this.btnStop);
            this.pnlTop.Controls.Add(this.btnStart);
            this.pnlTop.Controls.Add(this.numPeriod);
            this.pnlTop.Controls.Add(this.lblPeriod);
            this.pnlTop.Controls.Add(this.numCount);
            this.pnlTop.Controls.Add(this.lblCount);
            this.pnlTop.Controls.Add(this.numStart);
            this.pnlTop.Controls.Add(this.lblStartAddr);
            this.pnlTop.Controls.Add(this.numSlave);
            this.pnlTop.Controls.Add(this.lblSlave);
            this.pnlTop.Controls.Add(this.cbBaud);
            this.pnlTop.Controls.Add(this.lblBaud);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.cbPort);
            this.pnlTop.Controls.Add(this.lblPort);
            this.pnlTop.Controls.Add(this.numTcpPort);
            this.pnlTop.Controls.Add(this.lblTcpPort);
            this.pnlTop.Controls.Add(this.txtIp);
            this.pnlTop.Controls.Add(this.lblIp);
            this.pnlTop.Controls.Add(this.cbTransport);
            this.pnlTop.Controls.Add(this.lblTransport);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 10, 12, 4);
            this.pnlTop.Size = new System.Drawing.Size(980, 104);
            this.pnlTop.TabIndex = 0;
            //
            // btnAutoVision
            //
            this.btnAutoVision.Location = new System.Drawing.Point(852, 44);
            this.btnAutoVision.Name = "btnAutoVision";
            this.btnAutoVision.Size = new System.Drawing.Size(90, 25);
            this.btnAutoVision.TabIndex = 22;
            this.btnAutoVision.Text = "自动检测";
            this.btnAutoVision.UseVisualStyleBackColor = true;
            this.btnAutoVision.Click += new System.EventHandler(this.btnAutoVision_Click);
            //
            // btnVision
            //
            this.btnVision.Location = new System.Drawing.Point(756, 44);
            this.btnVision.Name = "btnVision";
            this.btnVision.Size = new System.Drawing.Size(90, 25);
            this.btnVision.TabIndex = 15;
            this.btnVision.Text = "视觉检测";
            this.btnVision.UseVisualStyleBackColor = true;
            this.btnVision.Click += new System.EventHandler(this.btnVision_Click);
            //
            // btnStop
            //
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(636, 44);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(110, 25);
            this.btnStop.TabIndex = 14;
            this.btnStop.Text = "停止采集";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // btnStart
            //
            this.btnStart.Location = new System.Drawing.Point(516, 44);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(110, 25);
            this.btnStart.TabIndex = 13;
            this.btnStart.Text = "开始采集";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // numPeriod
            //
            this.numPeriod.Location = new System.Drawing.Point(384, 46);
            this.numPeriod.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            this.numPeriod.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            this.numPeriod.Name = "numPeriod";
            this.numPeriod.Size = new System.Drawing.Size(70, 23);
            this.numPeriod.TabIndex = 12;
            this.numPeriod.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            //
            // lblPeriod
            //
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(314, 50);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(56, 17);
            this.lblPeriod.TabIndex = 11;
            this.lblPeriod.Text = "周期(ms)";
            //
            // numCount
            //
            this.numCount.Location = new System.Drawing.Point(216, 46);
            this.numCount.Maximum = new decimal(new int[] { 125, 0, 0, 0 });
            this.numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numCount.Name = "numCount";
            this.numCount.Size = new System.Drawing.Size(70, 23);
            this.numCount.TabIndex = 10;
            this.numCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(176, 50);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(32, 17);
            this.lblCount.TabIndex = 9;
            this.lblCount.Text = "数量";
            //
            // numStart
            //
            this.numStart.Location = new System.Drawing.Point(78, 46);
            this.numStart.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numStart.Name = "numStart";
            this.numStart.Size = new System.Drawing.Size(70, 23);
            this.numStart.TabIndex = 8;
            //
            // lblStartAddr
            //
            this.lblStartAddr.AutoSize = true;
            this.lblStartAddr.Location = new System.Drawing.Point(12, 50);
            this.lblStartAddr.Name = "lblStartAddr";
            this.lblStartAddr.Size = new System.Drawing.Size(56, 17);
            this.lblStartAddr.TabIndex = 7;
            this.lblStartAddr.Text = "起始地址";
            //
            // numSlave
            //
            this.numSlave.Location = new System.Drawing.Point(516, 10);
            this.numSlave.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
            this.numSlave.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSlave.Name = "numSlave";
            this.numSlave.Size = new System.Drawing.Size(70, 23);
            this.numSlave.TabIndex = 6;
            this.numSlave.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblSlave
            //
            this.lblSlave.AutoSize = true;
            this.lblSlave.Location = new System.Drawing.Point(470, 14);
            this.lblSlave.Name = "lblSlave";
            this.lblSlave.Size = new System.Drawing.Size(32, 17);
            this.lblSlave.TabIndex = 5;
            this.lblSlave.Text = "从站";
            //
            // cbBaud
            //
            this.cbBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBaud.Location = new System.Drawing.Point(346, 10);
            this.cbBaud.Name = "cbBaud";
            this.cbBaud.Size = new System.Drawing.Size(100, 25);
            this.cbBaud.TabIndex = 4;
            //
            // lblBaud
            //
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(286, 14);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(44, 17);
            this.lblBaud.TabIndex = 3;
            this.lblBaud.Text = "波特率";
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(186, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(68, 25);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // cbPort
            //
            this.cbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPort.Location = new System.Drawing.Point(70, 10);
            this.cbPort.Name = "cbPort";
            this.cbPort.Size = new System.Drawing.Size(110, 25);
            this.cbPort.TabIndex = 1;
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(12, 14);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(32, 17);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "端口";
            //
            // lblTransport
            //
            this.lblTransport.AutoSize = true;
            this.lblTransport.Location = new System.Drawing.Point(600, 14);
            this.lblTransport.Name = "lblTransport";
            this.lblTransport.Size = new System.Drawing.Size(32, 17);
            this.lblTransport.TabIndex = 16;
            this.lblTransport.Text = "方式";
            //
            // cbTransport
            //
            this.cbTransport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTransport.Location = new System.Drawing.Point(636, 10);
            this.cbTransport.Name = "cbTransport";
            this.cbTransport.Size = new System.Drawing.Size(72, 25);
            this.cbTransport.TabIndex = 17;
            //
            // lblIp
            //
            this.lblIp.AutoSize = true;
            this.lblIp.Location = new System.Drawing.Point(718, 14);
            this.lblIp.Name = "lblIp";
            this.lblIp.Size = new System.Drawing.Size(20, 17);
            this.lblIp.TabIndex = 18;
            this.lblIp.Text = "IP";
            //
            // txtIp
            //
            this.txtIp.Location = new System.Drawing.Point(742, 10);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(104, 23);
            this.txtIp.TabIndex = 19;
            //
            // lblTcpPort
            //
            this.lblTcpPort.AutoSize = true;
            this.lblTcpPort.Location = new System.Drawing.Point(854, 14);
            this.lblTcpPort.Name = "lblTcpPort";
            this.lblTcpPort.Size = new System.Drawing.Size(32, 17);
            this.lblTcpPort.TabIndex = 20;
            this.lblTcpPort.Text = "端口";
            //
            // numTcpPort
            //
            this.numTcpPort.Location = new System.Drawing.Point(894, 10);
            this.numTcpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numTcpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTcpPort.Name = "numTcpPort";
            this.numTcpPort.Size = new System.Drawing.Size(60, 23);
            this.numTcpPort.TabIndex = 21;
            this.numTcpPort.Value = new decimal(new int[] { 502, 0, 0, 0 });
            //
            // pnlQuery
            //
            this.pnlQuery.Controls.Add(this.btnShowAll);
            this.pnlQuery.Controls.Add(this.btnExport);
            this.pnlQuery.Controls.Add(this.btnQuery);
            this.pnlQuery.Controls.Add(this.cbStatus);
            this.pnlQuery.Controls.Add(this.lblQStatus);
            this.pnlQuery.Controls.Add(this.numQReg);
            this.pnlQuery.Controls.Add(this.lblQReg);
            this.pnlQuery.Controls.Add(this.numQSlave);
            this.pnlQuery.Controls.Add(this.lblQSlave);
            this.pnlQuery.Controls.Add(this.dtpEnd);
            this.pnlQuery.Controls.Add(this.lblQEnd);
            this.pnlQuery.Controls.Add(this.dtpStart);
            this.pnlQuery.Controls.Add(this.lblQStart);
            this.pnlQuery.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlQuery.Location = new System.Drawing.Point(0, 104);
            this.pnlQuery.Name = "pnlQuery";
            this.pnlQuery.Padding = new System.Windows.Forms.Padding(12, 6, 12, 2);
            this.pnlQuery.Size = new System.Drawing.Size(980, 44);
            this.pnlQuery.TabIndex = 1;
            //
            // btnShowAll
            //
            this.btnShowAll.Location = new System.Drawing.Point(874, 7);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(56, 25);
            this.btnShowAll.TabIndex = 11;
            this.btnShowAll.Text = "全部";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            //
            // btnExport
            //
            this.btnExport.Location = new System.Drawing.Point(788, 7);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(80, 25);
            this.btnExport.TabIndex = 10;
            this.btnExport.Text = "导出 CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // btnQuery
            //
            this.btnQuery.Location = new System.Drawing.Point(710, 7);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(72, 25);
            this.btnQuery.TabIndex = 9;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            //
            // cbStatus
            //
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.Location = new System.Drawing.Point(638, 9);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(64, 25);
            this.cbStatus.TabIndex = 8;
            //
            // lblQStatus
            //
            this.lblQStatus.AutoSize = true;
            this.lblQStatus.Location = new System.Drawing.Point(600, 12);
            this.lblQStatus.Name = "lblQStatus";
            this.lblQStatus.Size = new System.Drawing.Size(32, 17);
            this.lblQStatus.TabIndex = 7;
            this.lblQStatus.Text = "状态";
            //
            // numQReg
            //
            this.numQReg.Location = new System.Drawing.Point(542, 9);
            this.numQReg.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numQReg.Name = "numQReg";
            this.numQReg.Size = new System.Drawing.Size(52, 23);
            this.numQReg.TabIndex = 6;
            //
            // lblQReg
            //
            this.lblQReg.AutoSize = true;
            this.lblQReg.Location = new System.Drawing.Point(496, 12);
            this.lblQReg.Name = "lblQReg";
            this.lblQReg.Size = new System.Drawing.Size(44, 17);
            this.lblQReg.TabIndex = 5;
            this.lblQReg.Text = "寄存器";
            //
            // numQSlave
            //
            this.numQSlave.Location = new System.Drawing.Point(438, 9);
            this.numQSlave.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
            this.numQSlave.Name = "numQSlave";
            this.numQSlave.Size = new System.Drawing.Size(52, 23);
            this.numQSlave.TabIndex = 4;
            //
            // lblQSlave
            //
            this.lblQSlave.AutoSize = true;
            this.lblQSlave.Location = new System.Drawing.Point(400, 12);
            this.lblQSlave.Name = "lblQSlave";
            this.lblQSlave.Size = new System.Drawing.Size(32, 17);
            this.lblQSlave.TabIndex = 3;
            this.lblQSlave.Text = "从站";
            //
            // dtpEnd
            //
            this.dtpEnd.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(244, 9);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(150, 23);
            this.dtpEnd.TabIndex = 2;
            //
            // lblQEnd
            //
            this.lblQEnd.AutoSize = true;
            this.lblQEnd.Location = new System.Drawing.Point(206, 12);
            this.lblQEnd.Name = "lblQEnd";
            this.lblQEnd.Size = new System.Drawing.Size(32, 17);
            this.lblQEnd.TabIndex = 1;
            this.lblQEnd.Text = "结束";
            //
            // dtpStart
            //
            this.dtpStart.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(50, 9);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(150, 23);
            this.dtpStart.TabIndex = 0;
            //
            // lblQStart
            //
            this.lblQStart.AutoSize = true;
            this.lblQStart.Location = new System.Drawing.Point(12, 12);
            this.lblQStart.Name = "lblQStart";
            this.lblQStart.Size = new System.Drawing.Size(32, 17);
            this.lblQStart.TabIndex = 0;
            this.lblQStart.Text = "起始";
            //
            // dgv
            //
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colSlave,
            this.colReg,
            this.colValue,
            this.colStatus});
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 148);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(980, 486);
            this.dgv.TabIndex = 2;
            //
            // colTime
            //
            this.colTime.HeaderText = "时间";
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            //
            // colSlave
            //
            this.colSlave.HeaderText = "从站";
            this.colSlave.Name = "colSlave";
            this.colSlave.ReadOnly = true;
            //
            // colReg
            //
            this.colReg.HeaderText = "寄存器地址";
            this.colReg.Name = "colReg";
            this.colReg.ReadOnly = true;
            //
            // colValue
            //
            this.colValue.HeaderText = "数值";
            this.colValue.Name = "colValue";
            this.colValue.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.HeaderText = "状态";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // lblStatus
            //
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Height = 26;
            this.lblStatus.Location = new System.Drawing.Point(0, 634);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(980, 26);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "就绪";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 660);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.pnlQuery);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modbus 数据采集与本地存储工具";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTcpPort)).EndInit();
            this.pnlQuery.ResumeLayout(false);
            this.pnlQuery.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQReg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQSlave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cbPort;
        private System.Windows.Forms.Label lblTransport;
        private System.Windows.Forms.ComboBox cbTransport;
        private System.Windows.Forms.Label lblIp;
        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.Label lblTcpPort;
        private System.Windows.Forms.NumericUpDown numTcpPort;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.ComboBox cbBaud;
        private System.Windows.Forms.Label lblSlave;
        private System.Windows.Forms.NumericUpDown numSlave;
        private System.Windows.Forms.Label lblStartAddr;
        private System.Windows.Forms.NumericUpDown numStart;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown numCount;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.NumericUpDown numPeriod;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnVision;
        private System.Windows.Forms.Button btnAutoVision;
        private System.Windows.Forms.Panel pnlQuery;
        private System.Windows.Forms.Label lblQStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblQEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblQSlave;
        private System.Windows.Forms.NumericUpDown numQSlave;
        private System.Windows.Forms.Label lblQReg;
        private System.Windows.Forms.NumericUpDown numQReg;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label lblQStatus;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReg;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblStatus;
    }
}
