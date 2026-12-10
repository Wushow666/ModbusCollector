namespace ModbusCollector.Models
{
    /// <summary>
    /// 一次视觉检测的结果记录。
    /// IsOk=1 表示合格（目标数量在设定范围内），0 表示 NG。
    /// </summary>
    public class VisionRecord
    {
        public int Id { get; set; }

        public string DetectTime { get; set; }

        /// <summary>原始图片文件名（不含目录）。</summary>
        public string ImageName { get; set; }

        /// <summary>检测到的目标数量（连通域计数）。</summary>
        public int TargetCount { get; set; }

        /// <summary>判定结果：1=OK，0=NG。</summary>
        public int IsOk { get; set; }

        /// <summary>标注结果图的保存路径。</summary>
        public string ImagePath { get; set; }

        /// <summary>检测说明/异常信息。</summary>
        public string Message { get; set; }
    }
}
