using System;
using System.Collections.Generic;
using System.IO.Ports;

namespace ModbusCollector.Core
{
    public class RtuSerialChannel : IModbusChannel
    {
        private readonly SerialPort _port;

        public RtuSerialChannel(string portName, int baudRate)
        {
            _port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
            _port.DataReceived += Port_DataReceived;
        }

        public bool IsOpen { get { return _port.IsOpen; } }

        public event Action<byte[]> DataReceived;
        public event Action<string> ErrorOccurred;

        public void Open()
        {
            _port.Open();
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int n = _port.BytesToRead;
                if (n <= 0) return;

                byte[] tmp = new byte[n];
                _port.Read(tmp, 0, n);
                DataReceived?.Invoke(tmp);
            }
            catch (Exception ex)
                {
                ErrorOccurred?.Invoke("串口接收异常：" + ex.Message);
            }
        }

        public void Close()
        {
            if (_port.IsOpen) _port.Close();
        }

        public void Send(byte[] frame)
        {
            _port.Write(frame, 0, frame.Length);
        }

        public byte[] BuildReadRequest(byte slave, ushort startAddr, ushort count)
            => ModbusCrc.BuildReadHoldingRegisters(slave, startAddr, count);

        public byte[] BuildWriteSingleRequest(byte slave, ushort addr, ushort value)
            => ModbusCrc.BuildWriteSingleRegister(slave, addr, value);

        public List<int> ParseReadResponse(byte[] frame, byte slave, ushort count, out string error)
            => ModbusCrc.ParseReadResponse(frame, slave, count, out error);

        public void Dispose()
        {
            _port.DataReceived -= Port_DataReceived;
            _port.Dispose();
        }
    }
}
