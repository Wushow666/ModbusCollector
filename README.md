# Modbus 数据采集与本地存储工具（项目二）

C# WinForms 上位机工具：后台线程按固定周期轮询 Modbus 设备，支持**串口 RTU 与 TCP 网络**两种链路，把寄存器数值写入本地 SQLite，支持组合查询、CSV 导出、JSON 参数持久化；集成 OpenCvSharp 做轮廓目标计数与**模板匹配（含 ROI、相似度阈值、非极大值抑制）**，并提供**文件夹轮询模拟相机的自动视觉检测**，结果入库、可查询，还能通过功能码 0x06 把 OK/NG 判定写回 PLC。另附 Python 批量模板匹配脚本。

## 一、功能清单

1. **双链路采集**：串口 Modbus RTU（CRC16 校验）与 Modbus TCP（MBAP 头、事务号、粘包/半包切分），通过统一的 `IModbusChannel` 接口切换；可配置串口、波特率、IP、端口、从站地址、起始寄存器、数量、采集周期。
2. **本地数据库存储**：SQLite 单文件库；一批采集结果在同一事务内参数化批量提交，数据库连接统一复用。
3. **历史查询**：按时间范围 + 从站地址 + 寄存器地址组合过滤，条件留空即不参与过滤；按采集时间倒序（Id 兜底），最多返回 2000 条。
4. **CSV 导出**：把当前表格内容导出为带 BOM 的 CSV，Excel 打开中文不乱码。
5. **异常记录**：应答超时 / 解析失败时，对应寄存器记一条状态为“异常”的记录（数值记 0），历史里能看出断点；异常同时写入界面日志。
6. **JSON 配置持久化**：开始采集时把通信与采集参数保存到程序目录 `config.json`，下次启动自动回填；文件缺失、损坏或字段越界时自动回退默认值，不影响启动。
7. **视觉检测（扩展）**：使用 OpenCvSharp 对本地图片做灰度、二值化、开运算去噪、轮廓检测与面积过滤，在图上标注目标编号并统计数量；另支持**模板匹配**（`TM_CCOEFF_NORMED` 归一化相关系数），可设置相似度阈值、ROI 搜索区域，并用邻域清零做简单非极大值抑制，输出命中数量、最高相似度与画框结果。
8. **自动视觉检测与结果入库**：`VisionService` 后台轮询图片目录（无工业相机时用文件夹模拟连续拍照），支持“连通域计数 / 模板匹配”两种模式，按目标数量上下限判定 OK/NG，保存标注图，结果写入独立的 `VisionRecord` 表，支持历史查询与双击回看标注图。
9. **视觉结果写回 PLC（可选）**：自动检测完成后，可通过 `IModbusChannel` 的 0x06 写单寄存器请求，把 OK/NG 数值写入指定保持寄存器；RTU 与 TCP 均支持，写回参数随 JSON 持久化。

## 二、系统架构

```
┌────────────────┐   Modbus RTU / TCP（03 读、06 写）   ┌──────────────────────────┐
│ PLC / 从站 /    │ ◄──────────────────────────────────► │        WinForms 上位机      │
│ Modbus Slave   │                                      │  ├─ Collector 采集线程      │
└────────────────┘                                      │  └─ VisionService 视觉线程  │
                                                        │        │                    │
┌────────────────┐  文件夹轮询（模拟相机连续取图）  ┌───────▼─────────┐           │
│ 图片目录 / 模板 │ ───────────────────────────► │ ImageProcessor   │           │
└────────────────┘                              │ 计数/模板匹配/ROI │           │
                                                └───────┬─────────┘           │
                                                        │ 采集值/判定结果          │
                            ┌──────────────────────────▼───────────────────────┐ │
                            │ SQLite：DataRecord（采集）/ VisionRecord（视觉）  │ │
                            └──────────────────────────────────────────────────┘ │
```

两条后台线程（采集、视觉）互不阻塞，结果经事件 + `BeginInvoke` 回 UI；视觉 OK/NG 可经 0x06 写回 PLC。读图或算法异常记为“异常”，**不**当作产品 NG 写回，避免误触发设备动作。

## 三、演示与截图（建议补充）

> 下面的截图位用于在简历/GitHub 展示真实运行效果。把截图放到 `docs/screenshots/` 后，取消对应图片行的注释即可；没有截图前保留文字步骤，不要放合成的假图。

1. 主界面：TCP/RTU 连接、周期采集、实时表格与日志。
   <!-- ![主界面](docs/screenshots/01-main.png) -->
2. 组合查询与 CSV 导出结果（Excel 打开中文正常）。
   <!-- ![查询导出](docs/screenshots/02-query-csv.png) -->
3. 自动视觉检测：连通域计数 / 模板匹配两种模式、ROI 与阈值设置、标注图。
   <!-- ![视觉检测](docs/screenshots/03-vision.png) -->
4. 历史记录与双击回看标注图。
   <!-- ![历史记录](docs/screenshots/04-history.png) -->
5. Modbus Slave 监视到 0x06 写回的 OK/NG 寄存器值。
   <!-- ![PLC写回](docs/screenshots/05-writeback.png) -->

建议录一段 30~60 秒操作 GIF（开始采集 → 放入图片 → 表格出现 OK/NG → Slave 寄存器变化），放到 README 顶部，比静态截图更有说服力。

## 四、目录结构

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
   ├─ Models/
   │  ├─ CollectRecord.cs            一条采集记录（对应 DataRecord 一行）
   │  └─ VisionRecord.cs             一条视觉检测记录（对应 VisionRecord 一行）
   └─ Vision/
      ├─ ImageProcessor.cs            灰度/二值化/形态学/轮廓计数/模板匹配与 ROI
      ├─ VisionDetectForm.cs         单张图片选择、检测结果展示
      ├─ VisionService.cs            文件夹轮询、OK/NG 判定、标注图保存、事件回传
      └─ VisionAutoForm.cs           自动检测参数、PLC 写回、结果表格与历史查询
└─ scripts/
   ├─ batch_template_match.py      Python 批量模板匹配脚本（离线批处理 + CSV 汇总）
   └─ requirements.txt              Python 依赖（opencv-python、numpy）
```

## 五、编译与运行

* **VS2022**：双击 `Modbus采集存储工具.sln`，F5 运行。
* **命令行**：在工程目录执行 `dotnet build`。
* 依赖 NuGet：`System.Data.SQLite.Core`、`OpenCvSharp4`（含对应运行时包）；`System.Web.Extensions` 为 .NET Framework 自带程序集。
* 数据库文件默认生成在程序目录 `data\ModbusData.db`；配置文件为程序目录 `config.json`。二者均为运行时生成，不纳入版本库。

## 六、测试步骤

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
* 视觉（单张）：点“视觉检测”打开本地图片，查看轮廓标注与目标计数（离线算法验证）。
* 自动检测（连通域计数）：点“自动检测”，方式选“连通域计数”，选择图片目录与结果目录，设置阈值、目标数量上下限和轮询间隔后开始；向图片目录放入图片即自动处理，表格实时追加 OK/NG，标注图保存到结果目录，双击行可回看。
* 自动检测（模板匹配）：方式选“模板匹配”，选择模板图、相似度阈值（常用 0.6~0.8），需要限定搜索范围时填写 ROI 的 X/Y/W/H（宽高填 0 表示整图）；命中数仍按“最少/最多”判定 OK/NG，说明列会显示命中数与最高相似度。
* Python 批量脚本：`pip install -r scripts/requirements.txt` 后执行
  `python scripts/batch_template_match.py --input 图片目录 --template 模板.png --output 标注目录 --threshold 0.6 --roi x,y,w,h --csv result.csv`，
  会为每张图保存画框结果并生成带 BOM 的汇总 CSV（image/count/best_score/result/annotated）。
* 结果入库与历史：自动检测结果写入 `VisionRecord` 表；点“加载历史记录”可回看，数据库文件与采集共用 `data\ModbusData.db`。
* 写回 PLC（可选）：在自动检测窗口选择 TCP/RTU 并连接从站，填写写回寄存器地址与 OK/NG 数值，勾选“检测后自动写回”；每次判定后通过 0x06 写单寄存器。可用 Modbus Slave 监视对应地址变化验证。注意：若串口已被主采集占用，RTU 写回需先停止采集或改用 TCP，避免同一串口重复打开。
