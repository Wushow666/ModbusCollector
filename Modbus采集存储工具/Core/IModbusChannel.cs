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

        List<int> ParseReadResponse(byte[] frame, byte slave, ushort count, out string error);
    }
}
