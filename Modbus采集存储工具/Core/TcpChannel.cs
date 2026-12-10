using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;

namespace ModbusCollector.Core
{
    public class TcpChannel : IModbusChannel
    {
        private readonly string _ip;
        private readonly int _port;

        private TcpClient _client;
        private NetworkStream _stream;
        private Thread _readThread;
        private volatile bool _running;
        private ushort _transactionId;

        private readonly List<byte> _recvBuffer = new List<byte>();
        private readonly object _bufLock = new object();

        public TcpChannel(string ip, int port)
        {
            _ip = ip;
            _port = port;
        }

        public bool IsOpen { get { return _client != null && _client.Connected; } }

        public event Action<byte[]> DataReceived;
        public event Action<string> ErrorOccurred;

        public void Open()
        {
            _client = new TcpClient();
            _client.Connect(_ip, _port);
            _stream = _client.GetStream();

            _running = true;
            _readThread = new Thread(ReadLoop) { IsBackground = true };
            _readThread.Start();
        }

        private void ReadLoop()
        {
            byte[] tmp = new byte[4096];
            try
            {
                while (_running)
                {
                    int n = _stream.Read(tmp, 0, tmp.Length);
                    if (n <= 0) break; // 对端关闭连接

                    lock (_bufLock)
                    {
                        for (int i = 0; i < n; i++) _recvBuffer.Add(tmp[i]);
                        ExtractFrames();
                    }
                }
            }
            catch (Exception ex)
            {
                if (_running) ErrorOccurred?.Invoke("TCP 接收异常：" + ex.Message);
            }
        }

        private void ExtractFrames()
        {
            while (_recvBuffer.Count >= 7)
            {
                int length = (_recvBuffer[4] << 8) | _recvBuffer[5]; // 含单元标识
                int frameLen = 6 + length;

                if (_recvBuffer.Count < frameLen) break; // 半包，等待剩余字节

                byte[] frame = _recvBuffer.GetRange(0, frameLen).ToArray();
                _recvBuffer.RemoveRange(0, frameLen);
                DataReceived?.Invoke(frame);
            }
        }

        public void Close()
        {
            _running = false;
            try { if (_stream != null) _stream.Close(); } catch { }
            try { if (_client != null) _client.Close(); } catch { }
        }

        public void Send(byte[] frame)
        {
            _stream.Write(frame, 0, frame.Length);
        }

        public byte[] BuildReadRequest(byte unitId, ushort startAddr, ushort count)
        {
            ushort tx = ++_transactionId;

            byte[] frame = new byte[12];
            frame[0] = (byte)(tx >> 8);
            frame[1] = (byte)(tx & 0xFF);
            frame[2] = 0;
            frame[3] = 0; // 协议标识：0 = Modbus
            frame[4] = 0;
            frame[5] = 6; // 长度 = 单元标识(1) + PDU(5)
            frame[6] = unitId;

            frame[7] = 0x03;
            frame[8] = (byte)(startAddr >> 8);
            frame[9] = (byte)(startAddr & 0xFF);
            frame[10] = (byte)(count >> 8);
            frame[11] = (byte)(count & 0xFF);
            return frame;
        }

        public byte[] BuildWriteSingleRequest(byte unitId, ushort addr, ushort value)
        {
            ushort tx = ++_transactionId;

            // MBAP 头 7 字节 + PDU(功能码06 + 地址2 + 值2) 5 字节 = 12 字节
            byte[] frame = new byte[12];
            frame[0] = (byte)(tx >> 8);
            frame[1] = (byte)(tx & 0xFF);
            frame[2] = 0;
            frame[3] = 0;
            frame[4] = 0;
            frame[5] = 6; // 长度 = 单元标识(1) + PDU(5)
            frame[6] = unitId;

            frame[7] = 0x06;
            frame[8] = (byte)(addr >> 8);
            frame[9] = (byte)(addr & 0xFF);
            frame[10] = (byte)(value >> 8);
            frame[11] = (byte)(value & 0xFF);
            return frame;
        }

        public List<int> ParseReadResponse(byte[] frame, byte unitId, ushort count, out string error)
        {
            error = "";

            if (frame == null || frame.Length < 9) { error = "帧过短"; return null; }
            if (frame[2] != 0 || frame[3] != 0) { error = "协议标识错误"; return null; }

            int length = (frame[4] << 8) | frame[5];
            if (frame.Length < 6 + length) { error = "响应长度不足"; return null; }
            if (frame[6] != unitId) { error = "单元标识不符"; return null; }

            byte func = frame[7];

            if ((func & 0x80) != 0)
            {
                error = "异常应答，异常码 0x" + frame[8].ToString("X2");
                return null;
            }
            if (func != 0x03) { error = "功能码不匹配"; return null; }

            byte byteCount = frame[8];
            if (byteCount != count * 2) { error = "数据长度不符"; return null; }

            var values = new List<int>();
            for (int i = 0; i < count; i++)
            {
                int hi = frame[9 + i * 2];
                int lo = frame[9 + i * 2 + 1];
                values.Add((hi << 8) | lo);
            }
            return values;
        }

        public void Dispose()
        {
            Close();
            _stream = null;
            _client = null;
        }
    }
}
