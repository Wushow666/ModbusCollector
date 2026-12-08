using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace ModbusCollector.Vision
{
    public partial class VisionDetectForm : Form
    {
        private Mat _srcMat;
        private Mat _resultMat;

        public VisionDetectForm()
        {
            InitializeComponent();
        }

        private void VisionDetectForm_Load(object sender, EventArgs e)
        {
            // 窗体加载、布局完成后再设分隔位置，避免构造时宽度过小导致 SplitterDistance 越界
            if (split.Width > 200)
                split.SplitterDistance = split.Width / 2;
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "图片文件(*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    Mat newImg = ImageProcessor.LoadImage(dlg.FileName);

                    _srcMat?.Dispose();
                    _resultMat?.Dispose();
                    _srcMat = newImg;
                    _resultMat = null;

                    ShowMat(picOriginal, _srcMat);
                    picResult.Image = null;
                    lblInfo.Text = "已加载：" + Path.GetFileName(dlg.FileName) + "，选择处理方式后点“执行处理”";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("图片加载失败：" + ex.Message);
                }
            }
        }

        private void BtnRun_Click(object sender, EventArgs e)
        {
            if (_srcMat == null)
            {
                MessageBox.Show("请先打开图片");
                return;
            }

            try
            {
                VisionMode mode;
                switch (cbMode.SelectedIndex)
                {
                    case 0: mode = VisionMode.Gray; break;
                    case 1: mode = VisionMode.Binary; break;
                    case 2: mode = VisionMode.Canny; break;
                    default: mode = VisionMode.BlobCount; break;
                }

                VisionResult r = ImageProcessor.Process(_srcMat, mode, (int)numThreshold.Value);

                _resultMat?.Dispose();
                _resultMat = r.Output;

                ShowMat(picResult, _resultMat);
                lblInfo.Text = r.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show("处理失败：" + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_resultMat == null)
            {
                MessageBox.Show("还没有处理结果可保存");
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG 图片(*.png)|*.png|JPG 图片(*.jpg)|*.jpg";
                dlg.FileName = "vision_result_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                Cv2.ImWrite(dlg.FileName, _resultMat);
                lblInfo.Text = "已保存：" + dlg.FileName;
            }
        }

        private static void ShowMat(PictureBox box, Mat mat)
            {
            Image old = box.Image;
            box.Image = BitmapConverter.ToBitmap(mat);
            old?.Dispose();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _srcMat?.Dispose();
            _resultMat?.Dispose();
            picOriginal.Image?.Dispose();
            picResult.Image?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
