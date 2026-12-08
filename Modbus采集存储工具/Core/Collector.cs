using System;
using System.Collections.Generic;
using System.Threading;
using ModbusCollector.Data;
using ModbusCollector.Models;

namespace ModbusCollector.Core
{
    public class CollectorSettings
    {
        public bool UseTcp;

        public string PortName;
        public int BaudRate = 9600;

        public string IpAddress = "127.0.0.1";
        public int TcpPort = 502;

        public int SlaveAddr = 1;
        public ushort StartAddr = 0;
        public ushort Count = 1;
        public int PeriodMs = 1000;
    }

    public class Collector
    {
        public event Action<List<CollectRecord>> RecordsReady;

        public event Action<string> OnLog;

        public bool IsRunning { get { return _running; } }

        private volatile bool _running;
        private Thread _worker;
        private readonly IModbusChannel _channel;
        private readonly CollectorSettings _s;
        private readonly DbHelper _db;

        private readonly List<byte> _buffer = new List<byte>();
        private readonly object _bufLock = new object();
        private readonly ManualResetEvent _respReady = new ManualResetEvent(false);

        private const int ResponseTimeoutMs = 800;

        public Collector(CollectorSettings settings, IModbusChannel channel, DbHelper db)
        {
            _s = settings;
            _channel = channel;
            _db = db;
        }

        public void Start()
        {
            if (_running) return;

            // 先挂事件再打开链路，避免漏掉到达的首帧
            _channel.DataReceived += OnChannelData;
            _channel.ErrorOccurred += OnChannelError;
            _channel.Open();

            _running = true;
            _worker = new Thread(WorkerLoop) { IsBackground = true };
            _worker.Start();

            OnLog?.Invoke(_s.UseTcp
                ? "已连接 TCP " + _s.IpAddress + ":" + _s.TcpPort + "，开始采集"
                : "串口已打开 " + _s.PortName + "，开始采集");
        }

        public void Stop()
        {
            _running = false;
            if (_worker != null && _worker.IsAlive) _worker.Join(1500);

            _channel.DataReceived -= OnChannelData;
            _channel.ErrorOccurred -= OnChannelError;
            try { _channel.Close(); } catch { }
            _channel.Dispose();

            OnLog?.Invoke("采集已停止");
        }

        private void OnChannelError(string msg)
        {
            OnLog?.Invoke(msg);
        }

        private void OnChannelData(byte[] data)
        {
            lock (_bufLock)
            {
                _buffer.AddRange(data);
            }
            _respReady.Set();
        }

        private void WorkerLoop()
        {
            while (_running)
            {
                var cycle = new List<CollectRecord>();
                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

                try
                {
                    byte[] req = _channel.BuildReadRequest((byte)_s.SlaveAddr, _s.StartAddr, _s.Count);

                    lock (_bufLock) { _buffer.Clear(); }
                    _respReady.Reset();
                    _channel.Send(req);

                    bool got = _respReady.WaitOne(ResponseTimeoutMs);

                    if (!got)
                    {
                        OnLog?.Invoke("应答超时（" + ResponseTimeoutMs + "ms 未收到设备回复）");
                        AddErrorRecords(cycle, now, "应答超时");
                    }
                    else
                    {
                        byte[] frame;
                        lock (_bufLock) { frame = _buffer.ToArray(); }

                        string err;
                        List<int> values = _channel.ParseReadResponse(frame, (byte)_s.SlaveAddr, _s.Count, out err);
                        if (values == null)
                        {
                            OnLog?.Invoke("解析失败：" + err);
                            AddErrorRecords(cycle, now, err);
                        }
                        else
                        {
                            for (int i = 0; i < values.Count; i++)
                            {
                                cycle.Add(new CollectRecord
                                {
                                    CollectTime = now,
                                    SlaveAddr = _s.SlaveAddr,
                                    RegAddr = _s.StartAddr + i,
                                    RegValue = values[i],
                                    Status = 0
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    OnLog?.Invoke("采集异常：" + ex.Message);
                    AddErrorRecords(cycle, now, ex.Message);
                }

                if (cycle.Count > 0)
                {
                    _db.InsertBatch(cycle);
                    RecordsReady?.Invoke(cycle);
                }

                // 周期等待，可被 Stop 打断
                for (int waited = 0; waited < _s.PeriodMs && _running; waited += 50)
                    Thread.Sleep(50);
            }
        }

        private void AddErrorRecords(List<CollectRecord> cycle, string now, string reason)
        {
            for (int i = 0; i < _s.Count; i++)
            {
                cycle.Add(new CollectRecord
                {
                    CollectTime = now,
                    SlaveAddr = _s.SlaveAddr,
                    RegAddr = _s.StartAddr + i,
                    RegValue = 0,
                    Status = 1
                });
            }
        }
    }
}
