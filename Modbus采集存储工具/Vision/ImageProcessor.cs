using System;
using OpenCvSharp;

namespace ModbusCollector.Vision
{
    public enum VisionMode
    {
        Gray,       // 灰度化
        Binary,     // 二值化
        Canny,      // 边缘检测
        BlobCount   // 连通域计数（找零件/目标）
    }

    public class VisionResult
    {
        public Mat Output;
        public int TargetCount;
        public string Message;
    }

    public static class ImageProcessor
    {
        public static Mat LoadImage(string path)
        {
            Mat img = Cv2.ImRead(path, ImreadModes.Color);
            if (img.Empty())
                throw new InvalidOperationException("图片读取失败，请确认文件格式是否为 jpg/png/bmp");
            return img;
        }

        public static VisionResult Process(Mat src, VisionMode mode, int threshold)
        {
            var result = new VisionResult();

            // 所有模式都先转灰度，灰度图是后续算法的基础
            using (Mat gray = new Mat())
            {
                Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

                switch (mode)
                {
                    case VisionMode.Gray:
                        result.Output = gray.Clone();
                        result.Message = "灰度图";
                        break;

                    case VisionMode.Binary:
                        result.Output = new Mat();
                        // 大于阈值的像素变白(255)，其余变黑(0)
                        Cv2.Threshold(gray, result.Output, threshold, 255, ThresholdTypes.Binary);
                        result.Message = "二值化，阈值=" + threshold;
                        break;

                    case VisionMode.Canny:
                        result.Output = new Mat();
                        // 50/150 是 Canny 常用的低/高阈值，边缘强弱由它们决定
                        Cv2.Canny(gray, result.Output, 50, 150);
                        result.Message = "Canny 边缘检测";
                        break;

                    case VisionMode.BlobCount:
                        result.Output = CountBlobs(src, gray, threshold, out int count);
                        result.TargetCount = count;
                        result.Message = "连通域计数：检测到 " + count + " 个目标（已过滤小于 100 像素的噪点）";
                        break;

                    default:
                        result.Output = src.Clone();
                        result.Message = "未选择处理模式";
                        break;
                }
            }

            return result;
        }

        private static Mat CountBlobs(Mat colorSrc, Mat gray, int threshold, out int count)
        {
            Mat annotated = colorSrc.Clone();

            using (Mat binary = new Mat())
            using (Mat cleaned = new Mat())
            using (Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(3, 3)))
            {
                // 1) 二值化：目标区域变白
                Cv2.Threshold(gray, binary, threshold, 255, ThresholdTypes.Binary);

                // 2) 开运算（先腐蚀后膨胀）：去掉孤立的小白点噪点
                Cv2.MorphologyEx(binary, cleaned, MorphTypes.Open, kernel);

                // 3) 找最外层轮廓
                Cv2.FindContours(cleaned, out Point[][] contours, out HierarchyIndex[] hierarchy,
                    RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                int index = 1;
                foreach (Point[] contour in contours)
                {
                    double area = Cv2.ContourArea(contour);
                    if (area < 100) continue;   // 面积太小视为噪点，跳过

                    Rect rect = Cv2.BoundingRect(contour);

                    // 画绿色矩形框（OpenCV 颜色顺序是 BGR，这里 0,255,0 是绿色）
                    Cv2.Rectangle(annotated, rect, new Scalar(0, 255, 0), 2);

                    // 在框左上角写编号（OpenCV 内置字体不支持中文，所以只写数字）
                    Cv2.PutText(annotated, index.ToString(),
                        new Point(rect.X, Math.Max(rect.Y - 5, 12)),
                        HersheyFonts.HersheySimplex, 0.6, new Scalar(0, 255, 0), 2);

                    index++;
                }

                count = index - 1;
            }

            return annotated;
        }
    }
}
