using System;
using OpenCvSharp;

namespace ModbusCollector.Vision
{
    public enum VisionMode
    {
        Gray,           // 灰度化
        Binary,         // 二值化
        Canny,          // 边缘检测
        BlobCount,      // 连通域计数（找零件/目标）
        TemplateMatch   // 模板匹配（在图中找与模板相似的位置）
    }

    public class VisionResult
    {
        public Mat Output;
        public int TargetCount;
        public string Message;

        /// <summary>模板匹配时的最高相似度（0~1），其他模式为 0。</summary>
        public double BestScore;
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

        /// <summary>
        /// 模板匹配：在搜索图（可先按 ROI 裁剪）中寻找与模板最相似的位置。
        /// 用 TM_CCOEFF_NORMED 得到 0~1 的相似度矩阵，超过阈值的峰值画框；
        /// 每找到一个峰值就把它周围约一个模板大小的区域清零，做简单的非极大值抑制，
        /// 避免同一个目标因相邻像素得分都很高而被重复框选。
        /// </summary>
        /// <param name="colorSrc">待检测原图（BGR）。</param>
        /// <param name="template">模板图（BGR），尺寸必须小于搜索区域。</param>
        /// <param name="scoreThreshold">相似度阈值，0~1，越高越严格，常用 0.6~0.8。</param>
        /// <param name="roi">感兴趣区域；宽高为 0 表示在整幅图上搜索。</param>
        /// <param name="count">命中的目标数量（抑制重复框之后）。</param>
        /// <param name="bestScore">所有命中里的最高相似度；一个都没命中时为 0。</param>
        public static Mat MatchTemplate(Mat colorSrc, Mat template,
            double scoreThreshold, Rect roi, out int count, out double bestScore)
        {
            Mat annotated = colorSrc.Clone();
            Mat search = null;
            Mat graySearch = null;
            Mat grayTemplate = null;
            Mat match = null;

            try
            {
                // 1) ROI 裁剪：只在指定区域内搜索，减少计算量、排除干扰
                Rect offset = new Rect(0, 0, 0, 0);
                Mat work = colorSrc;

                if (roi.Width > 0 && roi.Height > 0)
                {
                    int x1 = Math.Max(roi.X, 0);
                    int y1 = Math.Max(roi.Y, 0);
                    int x2 = Math.Min(roi.X + roi.Width, colorSrc.Width);
                    int y2 = Math.Min(roi.Y + roi.Height, colorSrc.Height);
                    Rect clamped = new Rect(x1, y1, x2 - x1, y2 - y1);

                    if (clamped.Width > 0 && clamped.Height > 0)
                    {
                        search = new Mat(colorSrc, clamped);
                        work = search;
                        offset = clamped;
                    }
                }

                if (template == null || template.Empty())
                    throw new InvalidOperationException("模板图为空，请先选择模板图片");

                if (template.Width > work.Width || template.Height > work.Height)
                    throw new InvalidOperationException("模板图比搜索区域还大，请缩小模板或检查 ROI");

                // 2) 转灰度后做归一化相关系数匹配
                graySearch = new Mat();
                grayTemplate = new Mat();
                Cv2.CvtColor(work, graySearch, ColorConversionCodes.BGR2GRAY);
                Cv2.CvtColor(template, grayTemplate, ColorConversionCodes.BGR2GRAY);

                match = new Mat();
                Cv2.MatchTemplate(graySearch, grayTemplate, match,
                    TemplateMatchModes.CCoeffNormed);

                // 3) 反复取全局最大值，超过阈值就记录并抑制其邻域
                bestScore = 0;
                int found = 0;
                int suppressW = Math.Max(1, template.Width / 2);
                int suppressH = Math.Max(1, template.Height / 2);

                while (true)
                {
                    Cv2.MinMaxLoc(match, out double minVal, out double maxVal,
                        out Point minLoc, out Point maxLoc);

                    if (maxVal < scoreThreshold) break;
                    if (maxVal > bestScore) bestScore = maxVal;

                    // 匹配结果坐标是相对裁剪区域的，画回原图要加回 ROI 偏移
                    Rect box = new Rect(
                        maxLoc.X + offset.X,
                        maxLoc.Y + offset.Y,
                        template.Width,
                        template.Height);

                    Cv2.Rectangle(annotated, box, new Scalar(0, 255, 0), 2);
                    Cv2.PutText(annotated, (found + 1).ToString(),
                        new Point(box.X, Math.Max(box.Y - 5, 12)),
                        HersheyFonts.HersheySimplex, 0.6, new Scalar(0, 255, 0), 2);

                    found++;

                    // 把当前峰值周围约一个模板大小的得分清零，避免重叠重复检测
                    int sx1 = Math.Max(maxLoc.X - suppressW, 0);
                    int sy1 = Math.Max(maxLoc.Y - suppressH, 0);
                    int sx2 = Math.Min(maxLoc.X + suppressW, match.Width);
                    int sy2 = Math.Min(maxLoc.Y + suppressH, match.Height);
                    Rect suppress = new Rect(sx1, sy1, sx2 - sx1, sy2 - sy1);
                    if (suppress.Width > 0 && suppress.Height > 0)
                        Cv2.Rectangle(match, suppress, new Scalar(0), -1);
                }

                count = found;
            }
            finally
            {
                match?.Dispose();
                grayTemplate?.Dispose();
                graySearch?.Dispose();
                search?.Dispose();
            }

            return annotated;
        }
    }
}
