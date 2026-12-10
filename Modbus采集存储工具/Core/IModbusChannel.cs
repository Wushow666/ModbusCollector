using System;
using System.Collections.Generic;

namespace ModbusCollector.Core
{
    public interface IModbusChannel : IDisposable
    {
        bool IsOpen { get; }

        void Open();

        void Close();

        void Send(byte[] frame);

        event Action<byte[]> DataReceived;

        event Action<string> ErrorOccurred;

        byte[] BuildReadRequest(byte slave, ushort startAddr, ushort count);

        /// <summary>构造功能码 0x06 写单个保持寄存器请求帧（用于把 OK/NG 结果写回 PLC）。</summary>
        byte[] BuildWriteSingleRequest(byte slave, ushort addr, ushort value);

        List<int> ParseReadResponse(byte[] frame, byte slave, ushort count, out string error);
    }
}
