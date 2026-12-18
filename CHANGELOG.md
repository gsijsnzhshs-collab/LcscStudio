# Changelog

本文件记录 LcscLoader 的版本变更。格式参考 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，并遵循 [语义化版本](https://semver.org/lang/zh-CN/)。

## v1.2.0.2 — 2026-12-18

### Fixed
- **新版 EasyEDA 封装焊盘丢失**：上游层名改为小写（`topLayer` / `topSilkLayer` / `all`），`LayerMap` 精确匹配旧层名失败导致焊盘层无法识别并被跳过。层名统一按小写匹配并兼容新旧别名，修复 SOP-8 等新器件导入后封装为空白的问题。
- **封装预览全灰**：预览层色表同样改为大小写无关匹配，兼容 `topPasterLayer`、`topSolderLayer`、`BoardOutline`、`all` 等新层名，焊盘、丝印恢复正常配色。
- **国际站未收录器件搜不到**：关键字为纯立创编号（`C` + 数字）且 LCSC 商品搜索结果为 0 时，回退查询 EasyEDA 器件库构造结果。立创中文商城有货但 LCSC 国际站无记录的器件（如 C2848306 SHT40-AD1B-R3）现在可搜索、预览与导入。

### Tech
- `LayerMap.TryMap` 与 `PreviewCanvas.LayerColor` 统一 `Trim().ToLowerInvariant()` 后匹配层名。
- `SearchClient.SearchAsync` 增加编号回退查询，复用 `EasyEdaApi.GetPartAsync`。

## v1.2.0.1 — 2026-12-18

### Fixed
- 搜索不到器件：EasyEDA `/api/eda/product/list` 接口现在对所有关键字只返回筛选条件、`productList` 为空，搜索结果恒定 0 条。面板搜索改用 LCSC 官方商品查询接口 `POST https://wmsc.lcsc.com/ftps/wm/product/query/list`，支持按立创编号、型号与中文关键字搜索及分页。

### Changed
- 搜索请求由 GET 查询串改为 POST JSON（`keyword` / `currentPage` / `pageSize`）。
- 价格前显示接口返回的货币符号（当前为 `$`，LCSC 国际站为美元价），不再固定为 `¥`。

### Tech
- 搜索结果解析字段更新为 `productCode`、`productModel`、`encapStandard`、`brandNameEn`、`stockNumber`、`productImageUrl`、`isRohsCert`、`productPriceList[0]`（`productPrice` / `currencySymbol`），总数取 `totalRow`。

## v1.2.0.0 — 2026-11-13

### Added
- 「合并到已有的库文件」自动定位到当前项目目录：尚未选择库文件时，浏览框初始目录直接设为当前工程所在目录，不再从系统默认目录逐层查找。
- 工程目录下恰好只有一个 `.SchLib` / `.PcbLib` 时自动填入对应合并目标。
- 新增 `AdApi.CurrentProjectFolder`：以当前文档所属工程为锚点解析目录；自由文档退回文档所在目录，最后退回焦点工程目录。

### Changed
- 合并目标随当前工程切换：打开另一个项目的原理图后，上一项目的库路径不再沿用，避免器件被静默合并进其他项目的库。工程目录下多个或没有库时清空路径，由用户在已定位到工程目录的浏览框中选择。
- 同一工程内连续导入时合并路径保持稳定；用户在对话框中手动修改过的路径不被自动同步覆盖。

### Tech
- 通过 `EDP.IWorkspace.Internal_DM_GetProjectFromPath` + `EDP.IProject.DM_ProjectFullPath` 解析当前工程目录（AD22 SDK，`Altium.SDK.Interfaces.dll`）。
- 区分「设置带入的旧值」「程序自动填入的值」「用户手动修改的值」三类，仅前两类允许随工程切换被覆盖。

## v1.1.2.0 — 2026-11-12

放置链路精简与搜索提速。库索引刷新仍是“短暂切到库文档保存再切回”，本版实测确认没有可用的无界面替代方案。

### Changed

- **放置到原理图不再重复导入库**：原先只要开启“覆盖”设置，放置前会把封装和符号整体重建一次并各保存一遍，实测放置耗时是导入的数倍。现在库中已有该器件时直接放置，只有库里确实没有时才补一次导入
- **放置前等待改为按需**：刚导入过仍等 350ms 让 AD 落盘；库中已有时不再等待
- **搜索连接预热**：实测首次搜索的 TLS 握手耗时 14.2s，同一连接后续请求只需 1.1–1.8s。面板创建时即在后台预热连接，首次搜索不再吃这段握手
- **搜索结果缓存 60 秒**：同一关键字与页码在 60 秒内直接命中缓存，翻回上一页、重复搜索立即出结果
- **搜索日志加 `elapsed=`**：`panel search ... elapsed=1234ms` 便于后续核对真实耗时

### 已知限制

- **导入到库会短暂切到封装库再切回**：AD 会话内的库索引只能由编辑器保存命令重建。本版实测排除了三种替代方案——单独调用 `RefreshDocumentView`（封装仍 missing）、冻结主窗口重绘（标签栏照常重绘）、`LockWindowUpdate` 锁定窗口树（同样无效）。因此保留“激活库文档 → 模拟 Ctrl+S → 切回原文档”的做法
- **导入期间仍需保持 AD 为前台窗口**：`Ctrl+S` 通过模拟按键发送，焦点被抢走时索引可能不刷新

---

## v1.1.1.0 — 2026-11-12

针对“覆盖导入后原理图器件显示 `footprint is missing` / `Library: Not found`”的一组修复。
本版定位并修正了两处根因（模型记录缺库文件名、会话内库索引不刷新），并已在 Altium Designer 中完成导入实测。

### Fixed

- **覆盖导入后 SchLib 符号整条记录消失**：覆盖时删除旧元件后，新元件由工厂创建却没有重新 `AddSchComponent`，保存后库里查不到该符号。现在无论新建还是覆盖，都会把新实例加回库并设为当前元件
- **覆盖导入后引脚重复（脚号翻倍）**：`RemoveSchObject` 只移除元件容器，库部件仍持有旧引脚，保存后新旧引脚叠加。现改为在 SCH 事务（`SchServer.ProcessControl.PreProcess/PostProcess`）中删除整个旧元件并重建，事务提交后旧引脚不再残留
- **PcbLib 在事务提交前落盘**：`DoFileSave("PcbLib")` 原本在 `PcbServer.PostProcess()` 之前执行，写出的仍是事务开始前的内容。现改为事务提交后再保存，与 SchLib 的保存顺序一致
- **模型记录缺少库文件名（`Library: Not found` 的根因）**：AD 自己写入原理图的实现记录形如 `ModelDatafile0=CJ.PcbLib|ModelDatafileEntity0=<封装名>|ModelDatafileKind0=PCBLib`；插件原先调用 `AddDataFileLink(modelName, libraryPath, "PCBLIB")`，第一个参数误传为封装名，导致 `ModelDatafile0` 为空，AD 无法定位库。现改为 `AddDataFileLink(<库文件名>, <封装名>, "PCBLib")`
- **会话内库索引不刷新（`footprint is missing` 的最终根因）**：即使封装已写入 PcbLib、模型记录也正确，AD 仍不会重建库索引，只有编辑器自身的保存命令（Ctrl+S）才会触发。文档级 `DoFileSave`、`SetModified`，以及命令注入（`File:Save`、`File:SaveDocument`、`PcbLib:Save`、`Pcb:FileSave`、`File:SaveAll`）全部实测无效。现在导入结束时会显示库文档并模拟一次 `Ctrl+S`，保存成功后再切回原理图；三次尝试仍失败时回退到 `DoFileSave`，避免数据丢失
- **恢复视图时对隐藏文档调用 ShowDocument**：AD 会抛 `RPC_E_SERVERFAULT`，异常从 finally 冒泡覆盖导入结果。现在先判断文档是否隐藏，隐藏则跳过

### Changed

- **符号字体偏小**：位号、型号注释、引脚名 / 脚号原为 6pt / 5pt，在 AD 默认 10pt 的符号里明显偏小，现统一为 10pt
- **覆盖导入时重置部件数**：`PartCountNoPart0` 按本次实际部件数重置，避免上次多部件、本次单部件时留下空部件
- **移除临时诊断代码**：清理了排查期间加入的 `diag` 日志，以及被实测证明无法刷新 AD 库索引的“关闭重开库文档 + `File:Save`”实验代码

### 已知限制

- **库索引刷新依赖 AD 前台焦点**：刷新通过模拟 `Ctrl+S` 完成，导入期间请保持 Altium Designer 为前台窗口，并避免操作键盘鼠标。若焦点被其他程序抢走，索引可能不刷新，此时在封装库手动执行一次保存即可恢复
- **覆盖导入 `System.NullReferenceException`**：加入分段日志后连续多次导入均未复现，根因未定位，相关日志已随本版清理；若复现需重新插桩

---

## v1.1.0.0 — 2026-11-10

### Added

- **StoragePaths 统一路径入口**：插件 dll 旁边可选放一份 `paths.json`，四个字段（`logDir` / `cacheDir` / `settingsDir` / `libraryDir`）指定自定义根路径；不存在时回退 SpecialFolder 默认值，完全向后兼容
- **安装器 UI 支持自定义用户数据目录**：SetupForm 新增 CheckBox + TextBox + 浏览按钮；勾选后 Installer 在 AD System 目录写入 paths.json，并在自定义根目录下预创建 `logs/` `cache/` `settings/` `libraries/` 四个子目录

### Changed

- **PluginLog / PartCache / Settings 全部改用 StoragePaths**：`SpecialFolder.MyDocuments\AltiumLCSC`、`LocalApplicationData\LCSCLoader\cache`、`ApplicationData\LCSCLoader` 三处硬编码入口统一改为经 StoragePaths 读取，让一个 paths.json 就能控制所有用户数据落盘位置
- **Release 包新增 LcscSetup.exe**：GitHub Release 附件除了 DLL/Ins/build-info 外，还包含完整的安装器（内嵌 payload，双击即开 UI）

---

## v1.0.3.1 — 2026-11-10

EasyEDA API 最近在部分料号上返回 HTTP 200 + `success=false, code=404`（器件下架或索引残留），
以及 AD22.0.x 上 `ShowDocument` 对隐藏文档抛 `RPC_E_SERVERFAULT` 导致"导入实际成功但面板显示失败"。

### Fixed

- **EasyEDA 详情接口 `success=false` 被误解析**：easyeda.com / lceda.cn 常在 HTTP 200 里塞 `{"success":false,"code":404}` 表示"元件未找到"。旧代码只检查 HTTP status code，把空壳 JSON 当正常数据喂给 EasyEdaParser → 产出空壳 LcscPart → ImportService 带着 null/空值去调 AD COM → 抛 `RPC_E_SERVERFAULT`。现在 GetPartJsonAsync 额外解析 body 的 success/code 字段，`success=false, code=404` 直接抛 `EeNotFoundError`，面板显示"抓取失败：未找到器件 CXXXXXXX"后继续导入下一件
- **ShowDocument 异常从 finally 冒泡覆盖导入成功**：ImportService 用 `EnsureDocumentHidden()` 以隐藏方式打开 SchLib/PcbLib 目标库，导入结束后用 `IClient.ShowDocument(currentDoc)` 恢复用户原视图。但 AD22.0.x 对这类隐藏文档调用 ShowDocument 会抛 `RPC_E_SERVERFAULT (0x80010105)`，异常从 finally 冒泡后覆盖了已经计入的 `outcome.Imported++`，导致面板显示"导入失败"、但两个库文件实际已正确写入。抽 `RestoreView(IServerDocument)` 独立方法 try/catch 包住 ShowDocument，两处调用点（收尾 + finally）统一替换为 `RestoreView(currentDoc)`，失败只写 PluginLog，绝不冒泡

### Changed

- **ImportService 加细粒度 COM 日志**：PreProcess / FootprintImporter.Import / AddBody / DoFileSave / SymbolImporter.Import 每个 COM 调用前后都写 `PluginLog.Write("import: xxx start/ok <lcscId>")`，异常用 `ex.ToString()` 输出完整堆栈而不是 `ex.Message`。下次再有 AD22.0.2 / 其他 AD 版本的 COM 崩溃，plugin.log 会直接告诉我们具体是哪个调用点

---

## v1.0.3.0 — 2026-11-10

立创商城器件查找 / 封装导入 / 3D 预览插件，适配 Altium Designer 22。

### Added

- **3D 引脚识别三路径**：新增 `ModelCanvas.cs` 渲染画布。引脚依次走 连通块法 → 材质法 → 外形切片兜底（`MarkPinsBySilhouette`）。TO-220 类模型（L7812、L7809 等）本体与引脚焊死成同一块网格且同材质，旧逻辑无法区分；新增的外形切片沿 Z 轴切 40 层、按每层宽度定位引脚区，三根引脚自动变亮银色
- **符号多部件支持**：多 part 器件（如运算放大器）现在能正确解析、预览并导入到 AD 原理图库
- **商品参数面板**：选中器件时显示立创商品参数（输出电压、工作温度、封装类型等）
- **一键安装器**：`node LcscLoader/deploy.js --target system` 自动识别 AD 版本并支持安装/卸载，部署时备份最近 3 份旧版
- **部署工具**：支持 `--target-dir` 指定任意 AD System 目录，便于跨机器部署与 dry-run 预览

### Changed

- **2D 丝印层色**：TopSilk `#E6EAF0`、BottomSilk `#9CA8B8`，与 Multi-Layer 焊盘 `#C89632` 金铜色拉开，解决 C90797 / TO-126 (D882) 封装焊盘与丝印撞色问题
- **面板标题**：插件面板缩短为 **ADesignK**
- **构建产物路径**：`LcscLoader/bin/build-info.json` 附带每个源码文件的 sha256、编译器版本、SDK 引用，便于离线核对

### Fixed

- **TO-220 焊死模型**：本体与引脚同材质、厚度贯穿全高时旧逻辑直接放弃上色，现已由外形切片兜底接管
- **对话框定位**：`Theme.PlaceDialog()` 把对话框限制在 owner 所在显示器工作区内，并避开 Win11 右下角输入法工具栏浮层遮挡

### Tech

- .NET Framework 4.8，Roslyn 编译器 v4.13.0-3.25120.11
- SDK 自动探测：从 AD22 注册表路径加载 `Altium.SDK.dll`、`Altium.SDK.Interfaces.dll`、`Newtonsoft.Json.dll`

---

## pre-t4-6 — 2026-11-09

批量导入异步化、端点配置化、错误分类。

### Added

- **批量导入异步推进**：支持进度显示与取消
- **端点配置化**：host / API 版本 / 路径 / 超时可外置覆盖，默认走 `lceda.cn` / `easyeda.com`

### Fixed

- **错误分类**：接口错误区分网络失败、格式错误、未找到（返回 `EeNetworkError` / `EeFormatError` / `EeNotFoundError`）
- **符号覆盖**：覆盖已有符号改为原地清空，修复 AD 空引用
- **JSON 解析守卫**：字段不足或未知图元不再静默通过

---

## baseline — 2026-11-07

首次可运行基线：器件搜索、封装导入、3D 预览基础版。
