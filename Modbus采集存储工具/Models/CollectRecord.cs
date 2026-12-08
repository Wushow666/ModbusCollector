namespace ModbusCollector.Models
{
    public class CollectRecord
    {
        public int Id { get; set; }

        public string CollectTime { get; set; }

        public int SlaveAddr { get; set; }

        public int RegAddr { get; set; }

        public int RegValue { get; set; }

        public int Status { get; set; }
    }
}
