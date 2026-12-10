using System.Collections.Generic;

namespace ModbusCollector.Core
{
    public static class ModbusCrc
    {
        public static ushort CalcCRC16(byte[] data, int len)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < len; i++)
            {
                crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return crc;
        }

        public static byte[] BuildReadHoldingRegisters(byte slave, ushort startAddr, ushort count)
        {
            byte[] body = new byte[6]
            {
                slave,
                0x03,
                (byte)(startAddr >> 8),
                (byte)(startAddr & 0xFF),
                (byte)(count >> 8),
                (byte)(count & 0xFF)
            };

            byte[] frame = new byte[8];
            System.Array.Copy(body, 0, frame, 0, 6);
            ushort crc = CalcCRC16(body, 6);
            frame[6] = (byte)(crc & 0xFF);
            frame[7] = (byte)(crc >> 8);
            return frame;
        }

        /// <summary>
        /// 构造 0x06 写单个保持寄存器请求：
        /// 从站地址 + 功能码06 + 寄存器地址(2) + 写入值(2) + CRC(2)，共 8 字节。
        /// </summary>
        public static byte[] BuildWriteSingleRegister(byte slave, ushort addr, ushort value)
        {
            byte[] body = new byte[6]
            {
                slave,
                0x06,
                (byte)(addr >> 8),
                (byte)(addr & 0xFF),
                (byte)(value >> 8),
                (byte)(value & 0xFF)
            };

            byte[] frame = new byte[8];
            System.Array.Copy(body, 0, frame, 0, 6);
            ushort crc = CalcCRC16(body, 6);
            frame[6] = (byte)(crc & 0xFF);
            frame[7] = (byte)(crc >> 8);
            return frame;
        }

        public static List<int> ParseReadResponse(byte[] frame, byte slave, ushort count, out string error)
        {
            error = "";
            if (frame == null || frame.Length < 5) { error = "帧过短"; return null; }
            if (frame[0] != slave) { error = "从站地址不符"; return null; }

            // CRC 校验
            ushort crcCalc = CalcCRC16(frame, frame.Length - 2);
            ushort crcRecv = (ushort)(frame[frame.Length - 1] << 8 | frame[frame.Length - 2]);
            if (crcCalc != crcRecv) { error = "CRC 校验失败"; return null; }

            byte func = frame[1];

            // 异常应答：功能码最高位置 1，第 3 字节是异常码
            if ((func & 0x80) != 0)
            {
                error = "异常应答，异常码 0x" + frame[2].ToString("X2");
                return null;
            }
            if (func != 0x03) { error = "功能码不匹配"; return null; }

            byte byteCount = frame[2];
            if (byteCount != count * 2) { error = "数据长度不符"; return null; }

            var values = new List<int>();
            for (int i = 0; i < count; i++)
            {
                int hi = frame[3 + i * 2];
                int lo = frame[3 + i * 2 + 1];
                values.Add((hi << 8) | lo);
            }
            return values;
        }
    }
}
