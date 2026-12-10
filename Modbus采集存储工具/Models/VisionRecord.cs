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

        /// <summary>
        /// 是否为处理异常（读图失败、算法抛错等）。仅用于界面显示与写回判断，
        /// 不入库；异常不等于产品 NG，不应触发 PLC 写回。
        /// </summary>
        public bool IsError { get; set; }
    }
}
