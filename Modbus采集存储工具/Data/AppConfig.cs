using System;
using System.IO;
using System.Web.Script.Serialization;

namespace ModbusCollector.Data
{
    public class AppConfig
    {
        public string Transport { get; set; }

        public string PortName { get; set; }
        public int BaudRate { get; set; }

        public string IpAddress { get; set; }
        public int TcpPort { get; set; }

        public int SlaveAddr { get; set; }
        public int StartAddr { get; set; }
        public int Count { get; set; }
        public int PeriodMs { get; set; }

        // ===== 视觉自动检测配置 =====
        public string VisionFolder { get; set; }
        public string VisionOutputFolder { get; set; }
        public int VisionThreshold { get; set; }
        public int VisionMinCount { get; set; }
        public int VisionMaxCount { get; set; }
        public int VisionIntervalMs { get; set; }

        // 检测模式：Blob=连通域计数，Template=模板匹配
        public string VisionMode { get; set; }
        public string VisionTemplatePath { get; set; }
        public double VisionMatchThreshold { get; set; }
        public int VisionRoiX { get; set; }
        public int VisionRoiY { get; set; }
        public int VisionRoiW { get; set; }
        public int VisionRoiH { get; set; }

        // ===== 视觉结果写回 PLC（0x06）配置 =====
        public bool VisionWriteEnabled { get; set; }
        public string VisionTransport { get; set; }
        public string VisionPortName { get; set; }
        public int VisionBaudRate { get; set; }
        public string VisionIpAddress { get; set; }
        public int VisionTcpPort { get; set; }
        public int VisionSlaveAddr { get; set; }
        public int VisionWriteAddr { get; set; }
        public int VisionOkValue { get; set; }
        public int VisionNgValue { get; set; }

        public static AppConfig Default()
        {
            return new AppConfig
            {
                Transport = "RTU",
                PortName = "COM1",
                BaudRate = 9600,
                IpAddress = "127.0.0.1",
                TcpPort = 502,
                SlaveAddr = 1,
                StartAddr = 0,
                Count = 1,
                PeriodMs = 1000,

                VisionFolder = "",
                VisionOutputFolder = "",
                VisionThreshold = 128,
                VisionMinCount = 1,
                VisionMaxCount = 1,
                VisionIntervalMs = 2000,

                VisionMode = "Blob",
                VisionTemplatePath = "",
                VisionMatchThreshold = 0.6,
                VisionRoiX = 0,
                VisionRoiY = 0,
                VisionRoiW = 0,
                VisionRoiH = 0,

                VisionWriteEnabled = false,
                VisionTransport = "TCP",
                VisionPortName = "COM1",
                VisionBaudRate = 9600,
                VisionIpAddress = "127.0.0.1",
                VisionTcpPort = 502,
                VisionSlaveAddr = 1,
                VisionWriteAddr = 0,
                VisionOkValue = 1,
                VisionNgValue = 0
            };
        }
    }

    public static class ConfigStore
    {
        private static readonly string ConfigPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public static AppConfig Load()
        {
            try
            {
                if (!File.Exists(ConfigPath)) return AppConfig.Default();

                string json = File.ReadAllText(ConfigPath);
                AppConfig cfg = new JavaScriptSerializer().Deserialize<AppConfig>(json);
                if (cfg == null) return AppConfig.Default();

                // 兜底：旧版本/手工改坏的配置可能缺字段或越界
                if (string.IsNullOrWhiteSpace(cfg.Transport)) cfg.Transport = "RTU";
                if (string.IsNullOrWhiteSpace(cfg.PortName)) cfg.PortName = "COM1";
                if (cfg.BaudRate <= 0) cfg.BaudRate = 9600;
                if (string.IsNullOrWhiteSpace(cfg.IpAddress)) cfg.IpAddress = "127.0.0.1";
                if (cfg.TcpPort <= 0) cfg.TcpPort = 502;
                if (cfg.SlaveAddr < 1 || cfg.SlaveAddr > 247) cfg.SlaveAddr = 1;
                if (cfg.StartAddr < 0 || cfg.StartAddr > 65535) cfg.StartAddr = 0;
                if (cfg.Count < 1 || cfg.Count > 125) cfg.Count = 1;
                if (cfg.PeriodMs < 200 || cfg.PeriodMs > 60000) cfg.PeriodMs = 1000;

                // 视觉配置兜底
                if (cfg.VisionThreshold < 0 || cfg.VisionThreshold > 255) cfg.VisionThreshold = 128;
                if (cfg.VisionMinCount < 0) cfg.VisionMinCount = 1;
                if (cfg.VisionMaxCount < cfg.VisionMinCount) cfg.VisionMaxCount = cfg.VisionMinCount;
                if (cfg.VisionIntervalMs < 200 || cfg.VisionIntervalMs > 60000) cfg.VisionIntervalMs = 2000;
                if (cfg.VisionMode != "Template") cfg.VisionMode = "Blob";
                if (cfg.VisionMatchThreshold < 0.1 || cfg.VisionMatchThreshold > 1.0)
                    cfg.VisionMatchThreshold = 0.6;
                if (cfg.VisionRoiX < 0) cfg.VisionRoiX = 0;
                if (cfg.VisionRoiY < 0) cfg.VisionRoiY = 0;
                if (cfg.VisionRoiW < 0) cfg.VisionRoiW = 0;
                if (cfg.VisionRoiH < 0) cfg.VisionRoiH = 0;
                if (string.IsNullOrWhiteSpace(cfg.VisionTransport)) cfg.VisionTransport = "TCP";
                if (string.IsNullOrWhiteSpace(cfg.VisionPortName)) cfg.VisionPortName = "COM1";
                if (cfg.VisionBaudRate <= 0) cfg.VisionBaudRate = 9600;
                if (string.IsNullOrWhiteSpace(cfg.VisionIpAddress)) cfg.VisionIpAddress = "127.0.0.1";
                if (cfg.VisionTcpPort <= 0) cfg.VisionTcpPort = 502;
                if (cfg.VisionSlaveAddr < 1 || cfg.VisionSlaveAddr > 247) cfg.VisionSlaveAddr = 1;
                if (cfg.VisionWriteAddr < 0 || cfg.VisionWriteAddr > 65535) cfg.VisionWriteAddr = 0;
                if (cfg.VisionOkValue < 0 || cfg.VisionOkValue > 65535) cfg.VisionOkValue = 1;
                if (cfg.VisionNgValue < 0 || cfg.VisionNgValue > 65535) cfg.VisionNgValue = 0;

                return cfg;
            }
            catch
            {
                return AppConfig.Default();
            }
        }

        public static void Save(AppConfig cfg)
        {
            try
                {
                string json = new JavaScriptSerializer().Serialize(cfg);
                File.WriteAllText(ConfigPath, json);
            }
            catch
            {
                // 配置保存失败（如目录只读）不阻断采集主流程
            }
        }
    }
}
