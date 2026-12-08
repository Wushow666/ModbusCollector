# Modbus 数据采集与本地存储工具（项目二）

C# WinForms 上位机工具：后台线程按固定周期轮询 Modbus 设备，支持**串口 RTU 与 TCP 网络**两种链路，把寄存器数值写入本地 SQLite，支持组合查询、CSV 导出、JSON 参数持久化，并集成 OpenCvSharp 对本地图片做轮廓目标计数。

## 一、功能清单

1. **双链路采集**：串口 Modbus RTU（CRC16 校验）与 Modbus TCP（MBAP 头、事务号、粘包/半包切分），通过统一的 `IModbusChannel` 接口切换；可配置串口、波特率、IP、端口、从站地址、起始寄存器、数量、采集周期。
2. **本地数据库存储**：SQLite 单文件库；一批采集结果在同一事务内参数化批量提交，数据库连接统一复用。
3. **历史查询**：按时间范围 + 从站地址 + 寄存器地址组合过滤，条件留空即不参与过滤；按采集时间倒序（Id 兜底），最多返回 2000 条。
4. **CSV 导出**：把当前表格内容导出为带 BOM 的 CSV，Excel 打开中文不乱码。
5. **异常记录**：应答超时 / 解析失败时，对应寄存器记一条状态为“异常”的记录（数值记 0），历史里能看出断点；异常同时写入界面日志。
6. **JSON 配置持久化**：开始采集时把通信与采集参数保存到程序目录 `config.json`，下次启动自动回填；文件缺失、损坏或字段越界时自动回退默认值，不影响启动。
7. **视觉检测（扩展）**：使用 OpenCvSharp 对本地图片做灰度、二值化、开运算去噪、轮廓检测与面积过滤，在图上标注目标编号并统计数量。

## 二、目录结构

```
Modbus采集存储工具/
├─ Modbus采集存储工具.sln              VS 解决方案
└─ Modbus采集存储工具/
   ├─ Modbus采集存储工具.csproj       SDK 风格工程（net48）
   ├─ Program.cs                      程序入口
   ├─ MainForm.cs / MainForm.Designer.cs  主界面：参数输入、TCP/RTU 切换、表格、查询、导出
   ├─ Core/
   │  ├─ IModbusChannel.cs            通信通道抽象：打开/关闭/收发/组帧/解析
   │  ├─ RtuSerialChannel.cs          串口 RTU 实现，复用 CRC16
   │  ├─ TcpChannel.cs               TCP 实现：MBAP 头 + 按长度字段切帧
   │  ├─ Collector.cs                后台采集线程、超时处理、事件回传
   │  └─ ModbusCrc.cs                CRC16、RTU 组帧与应答解析
   ├─ Data/
   │  ├─ DbHelper.cs                  SQLite 建表、事务批量插入、组合查询
   │  └─ AppConfig.cs                JSON 配置模型、读写与异常兜底
   ├─ Models/CollectRecord.cs         一条采集记录（对应数据库一行）
   └─ Vision/
      ├─ ImageProcessor.cs            灰度/二值化/形态学处理/轮廓计数
      └─ VisionDetectForm.cs         图片选择、检测结果展示
```

## 三、编译与运行

* **VS2022**：双击 `Modbus采集存储工具.sln`，F5 运行。
* **命令行**：在工程目录执行 `dotnet build`。
* 依赖 NuGet：`System.Data.SQLite.Core`、`OpenCvSharp4`（含对应运行时包）；`System.Web.Extensions` 为 .NET Framework 自带程序集。
* 数据库文件默认生成在程序目录 `data\ModbusData.db`；配置文件为程序目录 `config.json`。二者均为运行时生成，不纳入版本库。

## 四、自测步骤

### 串口 RTU（VSPD + Modbus Slave）

1. VSPD 创建一对虚拟串口，例如 **COM2 ↔ COM3**。
2. Modbus Slave 连接口选 **COM3**，波特率 9600、8-N-1；从站地址 1，保持寄存器从 0 开始放几个数值。
3. 本工具选串口模式、端口 **COM2**、9600、从站 1、起始地址 0、数量与 Slave 一致，周期 1000ms。
4. 点“开始采集”，表格按周期刷新；数据库中可查到入库记录。

### Modbus TCP

1. Modbus Slave 选择 `Connection → Connect → TCP/IP`，端口默认 **502**，先连接再开始采集。
2. 本工具切换到 TCP 模式，IP 填 `127.0.0.1`、端口 `502`，点“开始采集”。
3. 注意：**Modbus Poll 是主站（客户端），不能当作从站**；需要用 Modbus Slave 或真实 PLC/设备作为服务端。
4. 若提示“目标计算机积极拒绝”，通常是从站 TCP 服务未启动或端口不一致。

### 配置持久化

1. 修改若干参数后点“开始采集”，程序目录生成 `config.json`。
2. 关闭并重新打开程序，参数应自动回填；手工把 JSON 改坏后启动，应回退默认值且不崩溃。

### 查询 / 导出 / 异常 / 视觉

* 查询：按时间范围、从站、寄存器组合过滤；“全部”清空条件。
* 导出：导出 CSV，用 Excel 打开确认中文与数值正常。
* 异常：关闭 Slave 或使用不存在的从站地址，观察“异常”状态记录。
* 视觉：打开本地图片，查看轮廓标注与目标计数（当前为离线图片算法验证，未接工业相机）。
