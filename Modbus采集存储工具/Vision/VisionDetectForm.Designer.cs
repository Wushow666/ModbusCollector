namespace ModbusCollector.Vision
{
    partial class VisionDetectForm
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
            this.top = new System.Windows.Forms.Panel();
            this.btnOpen = new System.Windows.Forms.Button();
            this.lblMode = new System.Windows.Forms.Label();
            this.cbMode = new System.Windows.Forms.ComboBox();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.numThreshold = new System.Windows.Forms.NumericUpDown();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.split = new System.Windows.Forms.SplitContainer();
            this.picOriginal = new System.Windows.Forms.PictureBox();
            this.lblOrig = new System.Windows.Forms.Label();
            this.picResult = new System.Windows.Forms.PictureBox();
            this.lblRes = new System.Windows.Forms.Label();
            this.top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picResult)).BeginInit();
            this.SuspendLayout();
            //
            // top
            //
            this.top.Controls.Add(this.btnOpen);
            this.top.Controls.Add(this.lblMode);
            this.top.Controls.Add(this.cbMode);
            this.top.Controls.Add(this.lblThreshold);
            this.top.Controls.Add(this.numThreshold);
            this.top.Controls.Add(this.btnRun);
            this.top.Controls.Add(this.btnSave);
            this.top.Controls.Add(this.lblInfo);
            this.top.Dock = System.Windows.Forms.DockStyle.Top;
            this.top.Location = new System.Drawing.Point(0, 0);
            this.top.Name = "top";
            this.top.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.top.Size = new System.Drawing.Size(1100, 46);
            this.top.TabIndex = 0;
            //
            // btnOpen
            //
            this.btnOpen.Location = new System.Drawing.Point(10, 9);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(90, 25);
            this.btnOpen.TabIndex = 0;
            this.btnOpen.Text = "打开图片";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.BtnOpen_Click);
            //
            // lblMode
            //
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(116, 13);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(56, 17);
            this.lblMode.TabIndex = 1;
            this.lblMode.Text = "处理方式";
            //
            // cbMode
            //
            this.cbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMode.Items.AddRange(new object[] {
            "灰度化",
            "二值化",
            "Canny边缘",
            "连通域计数"});
            this.cbMode.Location = new System.Drawing.Point(178, 9);
            this.cbMode.Name = "cbMode";
            this.cbMode.Size = new System.Drawing.Size(130, 25);
            this.cbMode.TabIndex = 2;
            //
            // lblThreshold
            //
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new System.Drawing.Point(324, 13);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(44, 17);
            this.lblThreshold.TabIndex = 3;
            this.lblThreshold.Text = "阈值";
            //
            // numThreshold
            //
            this.numThreshold.Location = new System.Drawing.Point(362, 9);
            this.numThreshold.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.numThreshold.Name = "numThreshold";
            this.numThreshold.Size = new System.Drawing.Size(60, 25);
            this.numThreshold.TabIndex = 4;
            this.numThreshold.Value = new decimal(new int[] { 128, 0, 0, 0 });
            //
            // btnRun
            //
            this.btnRun.Location = new System.Drawing.Point(440, 9);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(90, 25);
            this.btnRun.TabIndex = 5;
            this.btnRun.Text = "执行处理";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.BtnRun_Click);
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(540, 9);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "保存结果图";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            //
            // lblInfo
            //
            this.lblInfo.AutoSize = true;
            this.lblInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location = new System.Drawing.Point(650, 13);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(332, 17);
            this.lblInfo.TabIndex = 7;
            this.lblInfo.Text = "请先打开一张图片（建议用零件/色块/带明显轮廓的图）";
            //
            // split
            //
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 46);
            this.split.Name = "split";
            this.split.Panel1.Controls.Add(this.picOriginal);
            this.split.Panel1.Controls.Add(this.lblOrig);
            this.split.Panel1MinSize = 100;
            this.split.Panel2.Controls.Add(this.picResult);
            this.split.Panel2.Controls.Add(this.lblRes);
            this.split.Panel2MinSize = 100;
            this.split.Size = new System.Drawing.Size(1100, 634);
            this.split.TabIndex = 1;
            //
            // picOriginal
            //
            this.picOriginal.BackColor = System.Drawing.Color.Black;
            this.picOriginal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picOriginal.Location = new System.Drawing.Point(0, 22);
            this.picOriginal.Name = "picOriginal";
            this.picOriginal.Size = new System.Drawing.Size(548, 612);
            this.picOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOriginal.TabIndex = 0;
            this.picOriginal.TabStop = false;
            //
            // lblOrig
            //
            this.lblOrig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lblOrig.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrig.Location = new System.Drawing.Point(0, 0);
            this.lblOrig.Name = "lblOrig";
            this.lblOrig.Size = new System.Drawing.Size(548, 22);
            this.lblOrig.TabIndex = 1;
            this.lblOrig.Text = "原图";
            this.lblOrig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // picResult
            //
            this.picResult.BackColor = System.Drawing.Color.Black;
            this.picResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picResult.Location = new System.Drawing.Point(0, 22);
            this.picResult.Name = "picResult";
            this.picResult.Size = new System.Drawing.Size(548, 612);
            this.picResult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picResult.TabIndex = 0;
            this.picResult.TabStop = false;
            //
            // lblRes
            //
            this.lblRes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lblRes.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRes.Location = new System.Drawing.Point(0, 0);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(548, 22);
            this.lblRes.TabIndex = 1;
            this.lblRes.Text = "处理结果";
            this.lblRes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // VisionDetectForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.split);
            this.Controls.Add(this.top);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.Name = "VisionDetectForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "视觉检测模块（OpenCvSharp 调库练习）";
            this.Load += new System.EventHandler(this.VisionDetectForm_Load);
            this.top.ResumeLayout(false);
            this.top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).EndInit();
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picResult)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel top;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cbMode;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.NumericUpDown numThreshold;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.PictureBox picOriginal;
        private System.Windows.Forms.Label lblOrig;
        private System.Windows.Forms.PictureBox picResult;
        private System.Windows.Forms.Label lblRes;
    }
}
