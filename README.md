[Uploading 旅笺.md…]()
# 旅笺 (TravelScript) v0.61.3-alpha.3 软件总结

## 一句话定位

> 原神英文台词实时翻译学习悬浮窗 —— 边玩游戏边学英语，不切窗口、不打断游戏体验。

---

## 核心数据流

```
DXGI 截屏 (50ms)
  → 双区裁剪 (78-95% / 65-82% 窗口)
  → PaddleOCR V4En (ONNX + DirectML GPU加速)
  → SHA256 去重 (2秒滑动窗口)
  → TextProcessor 清洗分句
  → SpeakerIdentifier 说话人识别
  → DictionaryEngine 离线英汉词典
  → DeepSeek API 在线翻译
  → TranslationPipeline 合并结果
  → TranslationCacheService 本地缓存
  → WPF 半透明悬浮窗叠加在游戏上
       ├── 折叠态：中英翻译窄条
       └── 展开态：四栏学习卡片
```

---

## 技术栈

| 层 | 技术 |
|---|---|
| **运行时** | .NET 8.0 x64, Windows 10.0.22621+, C# 12 |
| **UI 框架** | WPF + Windows Forms, WPF-UI 4.3 + Violeta |
| **MVVM** | CommunityToolkit.Mvvm 8.2.2 |
| **DI/生命周期** | Microsoft.Extensions.Hosting 9.0 |
| **截屏** | DXGI/DWM (Fischless.GameCapture, SharpDX) |
| **OCR** | PaddleOCR V4En ONNX + YOLO + SVTR (DirectML) |
| **图像处理** | OpenCvSharp4 4.11 |
| **AI 翻译** | DeepSeek API (deepseek-chat) |
| **TTS 朗读** | Windows SAPI 离线 + AI 云 TTS |
| **日志** | Serilog → 文件 + 控制台 |
| **Win32 互操作** | Vanara.PInvoke 4.1.3 |

---

## 解决方案结构

> 5 工程, 438 文件, 55,557 行

```
TravelScript.sln
├── TravelScript/              ★ 主程序 (WinExe WPF, 93 NuGet)
├── Fischless.GameCapture/     截屏库 (DXGI/DWM)
├── Fischless.HotkeyCapture/   全局热键钩子
├── TravelScript.Test/         集成测试
└── TravelScript.UnitTest/     单元测试
```

---

## 主程序核心模块

### 引擎层 (Core/)

| 模块 | 功能 |
|---|---|
| **Translation** | 翻译流水线：预处理 → 词典 → API → 语法分析 → 缓存 |
| **Recognition** | PaddleOCR + YOLO + SVTR 游戏画面文字识别 |
| **OpenCv** | 图像模板匹配、特征检测 |
| **Training** | OCR 自训练：字幕采集 → 畸变 → 模型更新 |
| **Dictionary** | 离线英汉词典 |
| **TTS** | Windows SAPI 离线朗读 + AI 云 TTS |
| **Theme** | config.json → WPF 动态资源字典（9大原神主题） |
| **WordBook** | 单词本、收藏夹、知识内化 |
| **Config** | 应用配置持久化 (60+ 属性) |
| **Process** | 游戏进程检测、窗口激活 |
| **Network** | 网络连通检测 (8.8.8.8) |
| **Tray** | 系统托盘菜单 |

### 视图层 (View/ + ViewModel/)

| 视图 | 功能 |
|---|---|
| **SubtitleOverlay** (1400行VM) | ★ 核心悬浮窗：折叠窄条 / 展开四栏学习卡片 |
| **MainWindow** | WPF-UI 导航主窗口 |
| **MaskWindow** | 游戏遮罩层 |
| **LauncherPage** | 启动器 |
| **DictionaryManagePage** | 离线词典管理 |
| **WordBookPage** | 单词本（多选联动 + Galaxy 可视化） |
| **HotkeysPage** | 全局热键设置 |
| **GlobalSettingsPage** | 全局设置 |

### 展开态学习卡片四栏布局

| 栏目 | 内容 |
|---|---|
| 📐 **句型语法解析** | 句型结构、时态语态、从句类型、语法要点 |
| 📖 **生词深度解析** | 音标、词根溯源、衍生词例句、一键加入单词本/黑名单 |
| ✍️ **整合造句** | AI 生成包含生词的造句 + 中文翻译 |
| 📘 **选词解析** | 点击英文单词 → AI 批量解析（释义/搭配/语法/例句/易错提醒） |

---

## 翻译子系统

| 模式 | 策略 |
|---|---|
| **Offline** | 仅离线词典 + 本地缓存 |
| **Online** | 仅 DeepSeek API |
| **Hybrid** | API 优先 → 缓存降级 |

| 精度 | Token 预算 | 内容 |
|---|---|---|
| **Concise** | ~400 | 翻译 + 关键词汇 |
| **Balanced** | ~800 | + 词根 + 1 衍生词 |
| **Detailed** | ~2000 | 完整词源 + 全部衍生词 + 造句 |

---

## 9 大原神主题皮肤

> 璃月·星空 / 蒙德·羊皮纸 / 深渊·暗夜 / 樱花纷飞 / 永恒冰霜 / 赤红烈焰 / 翡翠苍翠 / 水波涟漪 / 电光雷鸣

支持自定义配色：说话人颜色、主翻译颜色、生词标题颜色、例句颜色、卡片背景色。

---

## 窗口交互

| 交互 | 方式 |
|---|---|
| 移动悬浮窗 | 展开态空白区拖拽 |
| 缩放窗口 | 8px 边缘双向拉伸（原生 Win32 WndProc） |
| 折叠/展开 | 双击空白区 / 点击 ▲ 按钮 |
| 鼠标穿透 | 折叠态默认穿透到游戏 |
| 全文朗读 | Windows SAPI 离线 TTS + 语速/口音切换 |
| 全局热键 | 显隐 `Ctrl+F10` / 朗读 `Ctrl+Space` / 主题 `Ctrl+T` / 面板 `O` |

---

## 特色功能

- **自训练系统**：游戏字幕自动采集 → 图像畸变增强 → 标注 → PaddleOCR 模型更新
- **知识沉淀**：单词本 + 收藏夹 + 内化知识三级存储，支持从解析结果一键收藏
- **翻译黑名单**：忽略不需要翻译的词/短语（如专有名词）
- **自动激活**：检测原神进程，游戏启动时自动弹出悬浮窗
- **网络自适应**：在线/离线模式自动切换

---

## 编译状态

```
Release | net8.0-windows10.0.22621.0 | x64
0 Error | 186 Warning (全为既有)
TravelScript.exe  323,584 bytes
```
---

## 完整源码文件清单

> 595 个源码文件 · 排除 bin/ obj/ backup/ ReleasePublish/ · 根目录 `d:\zhuomian\AI\TravelScript\`

```
TravelScript/
  AGENTS.md
  CodeMaid.config
  Fischless.GameCapture/BitBlt/BitBltCapture.cs
  Fischless.GameCapture/BitBlt/BitBltMat.cs
  Fischless.GameCapture/BitBlt/BitBltRegistryHelper.cs
  Fischless.GameCapture/BitBlt/BitBltSession.cs
  Fischless.GameCapture/CaptureModeExtensions.cs
  Fischless.GameCapture/CaptureModes.cs
  Fischless.GameCapture/DwmSharedSurface/SharedSurfaceCapture.cs
  Fischless.GameCapture/Fischless.GameCapture.csproj
  Fischless.GameCapture/GameCaptureFactory.cs
  Fischless.GameCapture/Graphics/GraphicsCapture.cs
  Fischless.GameCapture/Graphics/Helpers/CaptureHelper.cs
  Fischless.GameCapture/Graphics/Helpers/Direct3D11Helper.cs
  Fischless.GameCapture/Graphics/Helpers/HdrToSdrShader.cs
  Fischless.GameCapture/Graphics/Helpers/Texture2DExtensions.cs
  Fischless.GameCapture/Graphics/Helpers/WinRT.cs
  Fischless.GameCapture/IGameCapture.cs
  Fischless.HotkeyCapture/Fischless.HotkeyCapture.csproj
  Fischless.HotkeyCapture/Hotkey.cs
  Fischless.HotkeyCapture/HotkeyHolder.cs
  Fischless.HotkeyCapture/HotkeyHook.cs
  Fischless.HotkeyCapture/KeyPressedEventArgs.cs
  Fischless.HotkeyCapture/SystemErrorCodes.cs
  MEMORY.md
  Test/TravelScript.Test/App.xaml
  Test/TravelScript.Test/App.xaml.cs
  Test/TravelScript.Test/AssemblyInfo.cs
  Test/TravelScript.Test/Cv/ImageDifferenceDetectorTest.cs
  Test/TravelScript.Test/Cv/ImagePixelPrint.cs
  Test/TravelScript.Test/Cv/ThresholdWindow.cs
  Test/TravelScript.Test/Dataset/AvatarClassifyGen.cs
  Test/TravelScript.Test/Dataset/AvatarClassifyTransparentGen.cs
  Test/TravelScript.Test/MainWindow.xaml
  Test/TravelScript.Test/MainWindow.xaml.cs
  Test/TravelScript.Test/Simple/AllMap/BigMapMatchTest.cs
  Test/TravelScript.Test/Simple/AllMap/EntireMapTest.cs
  Test/TravelScript.Test/Simple/AllMap/ImageSplitter.cs
  Test/TravelScript.Test/Simple/AllMap/KeyPointMatchTest.cs
  Test/TravelScript.Test/Simple/AllMap/LargeSIFTExtractor.cs
  Test/TravelScript.Test/Simple/AllMap/MapPuzzle.cs
  Test/TravelScript.Test/Simple/AllMap/MapPuzzleOther.cs
  Test/TravelScript.Test/Simple/AllMap/MapTeleportPointDraw.cs
  Test/TravelScript.Test/Simple/AllMap/MatchTemplateTest.cs
  Test/TravelScript.Test/Simple/AllMap/NormalSIFTExtractor.cs
  Test/TravelScript.Test/Simple/AutoCookTest.cs
  Test/TravelScript.Test/Simple/FeatureMatcher.cs
  Test/TravelScript.Test/Simple/HsvTestWindow.cs
  Test/TravelScript.Test/Simple/MiniMap/CameraOrientationTest.cs
  Test/TravelScript.Test/Simple/MiniMap/CharacterOrientationTest.cs
  Test/TravelScript.Test/Simple/OcrTest.cs
  Test/TravelScript.Test/Simple/ScaleTest.cs
  Test/TravelScript.Test/Simple/TeyvatMapCoordinate.cs
  Test/TravelScript.Test/Simple/Track/MapPathTest.cs
  Test/TravelScript.Test/TravelScript.Test.csproj
  Test/TravelScript.Test/View/CameraRecViewModel.cs
  Test/TravelScript.Test/View/CameraRecWindow.xaml
  Test/TravelScript.Test/View/CameraRecWindow.xaml.cs
  Test/TravelScript.UnitTest/CoreTests/RecognitionTests/OCRTests/PaddleFixture.cs
  Test/TravelScript.UnitTest/CoreTests/RecognitionTests/OCRTests/PaddleOcrServiceTests.cs
  Test/TravelScript.UnitTest/CoreTests/RecognitionTests/RectClampTests.cs
  Test/TravelScript.UnitTest/FakeLogger.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoArtifactSalvageTests/AutoArtifactSalvageTaskTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoDomainTests/ResinStatusTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFightTests/DefaultAutoFightConfigTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFightTests/PartyAvatarInitTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/AutoFishingAssets.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/AutoFishingImageRecognitionTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/BehavioursTests.CheckRaiseHook.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/BehavioursTests.ChooseBait.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/BehavioursTests.FishBite.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/BehavioursTests.Fishing.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/BehavioursTests.GetFishBoxArea.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/BehavioursTests.GetFishpond.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/BehavioursTests.ThrowRod.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/BehavioursTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/FakeDrawContent.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/FakeInputSimulator.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/RodNetTests.Training.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/RodNetTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/AutoFishingTests/TorchFixture.cs
  Test/TravelScript.UnitTest/GameTaskTests/FakeSystemInfo.cs
  Test/TravelScript.UnitTest/GameTaskTests/GetGridIconsTests/GetGridIconsTaskTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/GetGridIconsTests/GridIconModelFixture.cs
  Test/TravelScript.UnitTest/GameTaskTests/GetGridIconsTests/GridIconsAccuracyTestTaskTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/Model/GameUI/ArtifactSetFilterScreenTests.cs
  Test/TravelScript.UnitTest/GameTaskTests/Model/GameUI/GridScreenTests.cs
  Test/TravelScript.UnitTest/HttpApi/Tavern/KongyingTavernApiServiceTests.cs
  Test/TravelScript.UnitTest/InitCollection.cs
  Test/TravelScript.UnitTest/LocalizationFixture.cs
  Test/TravelScript.UnitTest/ServiceTests/NotificationTests/NotificationEventSubscriptionHelperTests.cs
  Test/TravelScript.UnitTest/TravelScript.UnitTest.csproj
  Test/TravelScript.UnitTest/UnitTest1.cs
  TravelScript.sln
  TravelScript/.config/dotnet-tools.json
  TravelScript/6ar84-pbz9j-001.ico
  TravelScript/App.xaml
  TravelScript/App.xaml.cs
  TravelScript/AssemblyInfo.cs
  TravelScript/Assets/Dict/bulk_dict.json
  TravelScript/Assets/Dict/expanded_words.json
  TravelScript/Assets/Dict/genshin_terms_raw.json
  TravelScript/Assets/Dict/offline_dict.json
  TravelScript/Assets/Dict/vocabulary_raw.json
  TravelScript/Core/Config/AllConfig.cs
  TravelScript/Core/Config/CommonConfig.cs
  TravelScript/Core/Config/ConfigManager.cs
  TravelScript/Core/Config/DevConfig.cs
  TravelScript/Core/Config/GenshinStartConfig.cs
  TravelScript/Core/Config/Global.cs
  TravelScript/Core/Config/HardwareAccelerationConfig.cs
  TravelScript/Core/Config/HotKeyConfig.cs
  TravelScript/Core/Config/LocalDataSettings.cs
  TravelScript/Core/Config/MaskWindowConfig.cs
  TravelScript/Core/Config/OverlayMetricItem.cs
  TravelScript/Core/Config/RectConfig.cs
  TravelScript/Core/Config/SkillCdConfig.cs
  TravelScript/Core/Config/SubtitleToolConfig.cs
  TravelScript/Core/Config/TrainingConfig.cs
  TravelScript/Core/Dictionary/DictionaryEngine.cs
  TravelScript/Core/Network/NetworkChecker.cs
  TravelScript/Core/Process/AutoActivationController.cs
  TravelScript/Core/Process/GenshinProcessDetector.cs
  TravelScript/Core/Recognition/OCR/CustomOcrModelManager.cs
  TravelScript/Core/Recognition/OCR/Engine/OcrUtils.cs
  TravelScript/Core/Recognition/OCR/Engine/OcrVersionConfig.cs
  TravelScript/Core/Recognition/OCR/Engine/data/OcrImgMode.cs
  TravelScript/Core/Recognition/OCR/Engine/data/OcrMatOrder.cs
  TravelScript/Core/Recognition/OCR/Engine/data/OcrNormalizeImage.cs
  TravelScript/Core/Recognition/OCR/Engine/data/OcrShape.cs
  TravelScript/Core/Recognition/OCR/IOcrService.cs
  TravelScript/Core/Recognition/OCR/OcrFactory.cs
  TravelScript/Core/Recognition/OCR/OcrResult.cs
  TravelScript/Core/Recognition/OCR/OcrResultExtension.cs
  TravelScript/Core/Recognition/OCR/Paddle/Det.cs
  TravelScript/Core/Recognition/OCR/Paddle/PaddleOcrService.cs
  TravelScript/Core/Recognition/OCR/Paddle/Rec.cs
  TravelScript/Core/Recognition/ONNX/BgiOnnxFactory.cs
  TravelScript/Core/Recognition/ONNX/BgiOnnxModel.cs
  TravelScript/Core/Recognition/ONNX/BgiYoloPredictor.cs
  TravelScript/Core/Recognition/ONNX/InferenceDeviceType.cs
  TravelScript/Core/Recognition/ONNX/ProviderType.cs
  TravelScript/Core/Recognition/ONNX/SVTR/ITextInference.cs
  TravelScript/Core/Recognition/ONNX/SVTR/PickTextInference.cs
  TravelScript/Core/Recognition/ONNX/SVTR/TextInferenceFactory.cs
  TravelScript/Core/Recognition/ONNX/YOLO/Predictor.cs
  TravelScript/Core/Recognition/OcrEngineTypes.cs
  TravelScript/Core/Recognition/OpenCv/ArithmeticHelper.cs
  TravelScript/Core/Recognition/OpenCv/CommonExtension.cs
  TravelScript/Core/Recognition/OpenCv/CommonRecognition.cs
  TravelScript/Core/Recognition/OpenCv/ContoursHelper.cs
  TravelScript/Core/Recognition/OpenCv/CropHelper.cs
  TravelScript/Core/Recognition/OpenCv/FeatureMatch/DescriptorMatcherType.cs
  TravelScript/Core/Recognition/OpenCv/FeatureMatch/Feature2DExtensions.cs
  TravelScript/Core/Recognition/OpenCv/FeatureMatch/Feature2DFactory.cs
  TravelScript/Core/Recognition/OpenCv/FeatureMatch/Feature2DType.cs
  TravelScript/Core/Recognition/OpenCv/FeatureMatch/FeatureStorage.cs
  TravelScript/Core/Recognition/OpenCv/FeatureMatch/FeatureStorageHelper.cs
  TravelScript/Core/Recognition/OpenCv/FeatureMatch/KeyPointFeatureBlockHelper.cs
  TravelScript/Core/Recognition/OpenCv/ImageDifferenceDetector.cs
  TravelScript/Core/Recognition/OpenCv/MatchTemplateHelper.cs
  TravelScript/Core/Recognition/OpenCv/Model/KeyPointFeatureBlock.cs
  TravelScript/Core/Recognition/OpenCv/OpenCvCommonHelper.cs
  TravelScript/Core/Recognition/OpenCv/ResizeHelper.cs
  TravelScript/Core/Recognition/OpenCv/TemplateMatch/FastSqDiffMatcher.cs
  TravelScript/Core/Recognition/OpenCv/TemplateMatch/MatchContext.cs
  TravelScript/Core/Recognition/OpenCv/TemplateMatch/MiniMapMatchConfig.cs
  TravelScript/Core/Recognition/OpenCv/TemplateMatch/SubPixMatch.cs
  TravelScript/Core/Recognition/OpenCv/TemplateMatch/TemplateMatchHelper.cs
  TravelScript/Core/Recognition/OpenCv/TemplateMatch/TemplateMatchNormalizer.cs
  TravelScript/Core/Recognition/OpenCv/TemplateMatchStabilityDetector.cs
  TravelScript/Core/Recognition/PaddleOcrModelConfig.cs
  TravelScript/Core/Recognition/RecognitionObject.cs
  TravelScript/Core/Recognition/RecognitionTypes.cs
  TravelScript/Core/TTS/AITTSProvider.cs
  TravelScript/Core/TTS/ITTSProvider.cs
  TravelScript/Core/TTS/OfflineTTSProvider.cs
  TravelScript/Core/TTS/PlaybackController.cs
  TravelScript/Core/Theme/ThemeManager.cs
  TravelScript/Core/Training/ConfusableCharEnricher.cs
  TravelScript/Core/Training/FontResourceCrawler.cs
  TravelScript/Core/Training/ImageDistortionPipeline.cs
  TravelScript/Core/Training/LabelPairingService.cs
  TravelScript/Core/Training/ModelUpdateService.cs
  TravelScript/Core/Training/SubtitleCollector.cs
  TravelScript/Core/Training/TrainingDatasetManager.cs
  TravelScript/Core/Training/VideoFrameCollector.cs
  TravelScript/Core/Translation/GenshinGlossary.cs
  TravelScript/Core/Translation/GrammarParser.cs
  TravelScript/Core/Translation/LocalDialogueLibrary.cs
  TravelScript/Core/Translation/OcrFrameBuffer.cs
  TravelScript/Core/Translation/SpeakerIdentifier.cs
  TravelScript/Core/Translation/TextProcessor.cs
  TravelScript/Core/Translation/TranslationCacheService.cs
  TravelScript/Core/Translation/TranslationLogger.cs
  TravelScript/Core/Translation/TranslationPipeline.cs
  TravelScript/Core/Translation/TranslationService.cs
  TravelScript/Core/Tray/SystemTrayManager.cs
  TravelScript/Core/WordBook/FavoriteService.cs
  TravelScript/Core/WordBook/FavoriteStorage.cs
  TravelScript/Core/WordBook/KnowledgeStorage.cs
  TravelScript/Core/WordBook/WordBookService.cs
  TravelScript/Core/WordBook/WordBookStorage.cs
  TravelScript/GameTask/CaptureContent.cs
  TravelScript/GameTask/Common/BgiVision/GameUiCategory.cs
  TravelScript/GameTask/Common/Element/Assets/1920x1080/SereniteaPot.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/ayuan.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/ayuan_cloth.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/ayuan_magicmineralprecision.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/ayuan_mola.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/ayuan_resin.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_artifact_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_artifact_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_characterdevelopmentitem_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_characterdevelopmentitem_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_food_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_food_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_furnishing_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_furnishing_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_gadget_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_gadget_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_material_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_material_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_preciousitem_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_preciousitem_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_quest_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_quest_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_weapon_checked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/bag_weapon_unchecked.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/blue_track_point_28x.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_artifact_salvage.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_artifact_salvage_confirm.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_back_teyvat.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_black_cancel.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_black_confirm.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_claim_encounter_points_rewards.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_exit_door.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_online_no.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_online_yes.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_white_cancel.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_white_confirm.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/btn_white_recover.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/chest_tip.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/collect.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/condensed_resin_count.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/craft_condensed_resin.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/current_avatar_threshold.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/esc_down.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/esc_mail_reward.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/esc_wonderland_home.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/exp_book.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/exp_book_small.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/exp_bottle_big.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/exp_bottle_small.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/finger.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/fragile_resin_count.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/friend_chat.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/in_domain.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/index_1.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/index_2.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/index_3.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/index_4.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/inventory.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/key_increase.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/key_reduce.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/key_space.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/key_x.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/leyline_disorder_icon.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/page_close_white.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/paimon_menu.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/party_btn_choose_view.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/party_btn_delete.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/primogem.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/prompt_dialog_left_bottom_star.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/sereniteapot_home.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/sereniteapot_love.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/sereniteapot_money.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/sereniteapot_page_close.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/sereniteapot_shop_number_btn.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/ui_left_top_cook_icon.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/wonderland_close.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/wonderland_enter.png
  TravelScript/GameTask/Common/Element/Assets/1920x1080/yellow_track_point_28x.png
  TravelScript/GameTask/Common/Element/Assets/ElementAssets.cs
  TravelScript/GameTask/Common/Element/Assets/Json/冒险家协会_挪德卡莱.json
  TravelScript/GameTask/Common/Element/Assets/Json/冒险家协会_枫丹.json
  TravelScript/GameTask/Common/Element/Assets/Json/冒险家协会_璃月.json
  TravelScript/GameTask/Common/Element/Assets/Json/冒险家协会_稻妻.json
  TravelScript/GameTask/Common/Element/Assets/Json/冒险家协会_蒙德.json
  TravelScript/GameTask/Common/Element/Assets/Json/冒险家协会_须弥.json
  TravelScript/GameTask/Common/Element/Assets/Json/合成台_枫丹.json
  TravelScript/GameTask/Common/Element/Assets/Json/合成台_璃月.json
  TravelScript/GameTask/Common/Element/Assets/Json/合成台_稻妻.json
  TravelScript/GameTask/Common/Element/Assets/Json/合成台_蒙德.json
  TravelScript/GameTask/Common/Element/Assets/MapLazyAssets.cs
  TravelScript/GameTask/Common/TaskControl.cs
  TravelScript/GameTask/Common/YoloManager.cs
  TravelScript/GameTask/GameTaskManager.cs
  TravelScript/GameTask/ITaskTrigger.cs
  TravelScript/GameTask/Model/Area/Converter/ConvertRes.cs
  TravelScript/GameTask/Model/Area/Converter/INodeConverter.cs
  TravelScript/GameTask/Model/Area/Converter/ScaleConverter.cs
  TravelScript/GameTask/Model/Area/Converter/TranslationConverter.cs
  TravelScript/GameTask/Model/Area/DesktopRegion.cs
  TravelScript/GameTask/Model/Area/GameCaptureRegion.cs
  TravelScript/GameTask/Model/Area/ImageRegion.cs
  TravelScript/GameTask/Model/Area/Region.cs
  TravelScript/GameTask/Model/BaseAssets.cs
  TravelScript/GameTask/Model/BaseIndependentTask.cs
  TravelScript/GameTask/Model/ISystemInfo.cs
  TravelScript/GameTask/Model/RectArea.cs
  TravelScript/GameTask/Model/SystemInfo.cs
  TravelScript/GameTask/SubtitleTrigger/SubtitleTrigger.cs
  TravelScript/GameTask/SystemControl.cs
  TravelScript/GameTask/TaskContext.cs
  TravelScript/GameTask/TaskTriggerDispatcher.cs
  TravelScript/Genshin/Paths/GameExePath.cs
  TravelScript/Genshin/Paths/RegistryGameLocator.cs
  TravelScript/Genshin/Paths/UnityLogGameLocator.cs
  TravelScript/Genshin/Settings/GenshinRegistry.cs
  TravelScript/Genshin/Settings/InputDataSettings.cs
  TravelScript/Genshin/Settings/LanguageSettings.cs
  TravelScript/Genshin/Settings/MainJson.cs
  TravelScript/Genshin/Settings/ResolutionSettings.cs
  TravelScript/Genshin/Settings/SettingsContainer.cs
  TravelScript/Genshin/Settings2/GameSettingsChecker.cs
  TravelScript/Genshin/Settings2/GenshinGameInputSettings.cs
  TravelScript/Genshin/Settings2/GenshinGameSettings.cs
  TravelScript/GlobalUsing.cs
  TravelScript/Helpers/AssertUtils.cs
  TravelScript/Helpers/Base64Helper.cs
  TravelScript/Helpers/CommandLineOptions.cs
  TravelScript/Helpers/Crud/ICrudHelper.cs
  TravelScript/Helpers/Crud/JsonCrudHelper.cs
  TravelScript/Helpers/CultureHelper.cs
  TravelScript/Helpers/DeviceIdHelper.cs
  TravelScript/Helpers/DirectoryHelper.cs
  TravelScript/Helpers/DomainCascadingItems.cs
  TravelScript/Helpers/DpiAwareness/DpiAwarenessController.cs
  TravelScript/Helpers/DpiAwareness/DpiAwarenessExtension.cs
  TravelScript/Helpers/DpiHelper.cs
  TravelScript/Helpers/ExpandoObjectConverter.cs
  TravelScript/Helpers/Extensions/BitmapExtension.cs
  TravelScript/Helpers/Extensions/BooleanExtension.cs
  TravelScript/Helpers/Extensions/DependencyInjectionExtensions.cs
  TravelScript/Helpers/Extensions/EnumExtensions.cs
  TravelScript/Helpers/Extensions/MatExtension.cs
  TravelScript/Helpers/Extensions/PointExtension.cs
  TravelScript/Helpers/Extensions/RectCutExtension.cs
  TravelScript/Helpers/Extensions/RectExtension.cs
  TravelScript/Helpers/Extensions/TaskExtension.cs
  TravelScript/Helpers/Http/HttpClientFactory.cs
  TravelScript/Helpers/Http/ProxySpeedTester.cs
  TravelScript/Helpers/MarkdownToFlowDocumentConverter.cs
  TravelScript/Helpers/MathHelper.cs
  TravelScript/Helpers/ObjectUtils.cs
  TravelScript/Helpers/OsVersionHelper.cs
  TravelScript/Helpers/PrimaryScreen.cs
  TravelScript/Helpers/RegexHelper.cs
  TravelScript/Helpers/ResourceHelper.cs
  TravelScript/Helpers/RuntimeHelper.cs
  TravelScript/Helpers/ScriptObjectConverter.cs
  TravelScript/Helpers/Security/MD5Helper.cs
  TravelScript/Helpers/SecurityControlHelper.cs
  TravelScript/Helpers/SemaphoreSlimParallel.cs
  TravelScript/Helpers/SpeedTimer.cs
  TravelScript/Helpers/StringUtils.cs
  TravelScript/Helpers/TempManager.cs
  TravelScript/Helpers/TranslatingSerilogLoggerProvider.cs
  TravelScript/Helpers/UIDispatcherHelper.cs
  TravelScript/Helpers/Ui/FileTreeNodeHelper.cs
  TravelScript/Helpers/Ui/WindowHelper.cs
  TravelScript/Helpers/UrlProtocolHelper.cs
  TravelScript/Helpers/User32Helper.cs
  TravelScript/Helpers/Win32/ConsoleHelper.cs
  TravelScript/Helpers/Win32/CredentialManagerHelper.cs
  TravelScript/Helpers/Win32/MirrorChyanHelper.cs
  TravelScript/Hutao/HutaoNamedPipe.cs
  TravelScript/Hutao/PipePacketCommand.cs
  TravelScript/Hutao/PipePacketContentType.cs
  TravelScript/Hutao/PipePacketHeader.cs
  TravelScript/Hutao/PipePacketType.cs
  TravelScript/Hutao/PipeStreamExtension.cs
  TravelScript/Markup/ConverterExtension.cs
  TravelScript/Markup/ServiceLocatorExtension.cs
  TravelScript/Model/EnumItem.cs
  TravelScript/Model/FavoriteAnalysisItem.cs
  TravelScript/Model/FavoriteEntry.cs
  TravelScript/Model/FileTreeNode{T}.cs
  TravelScript/Model/HotKey.cs
  TravelScript/Model/HotKeyTypeEnum.cs
  TravelScript/Model/InternalizedKnowledge.cs
  TravelScript/Model/KeyMouseScriptItem.cs
  TravelScript/Model/KeyboardHook.cs
  TravelScript/Model/MaskButton.cs
  TravelScript/Model/MaskMap/GameWebMapCoordinateConverter.cs
  TravelScript/Model/MaskMap/MaskMapPoint.cs
  TravelScript/Model/MaskMap/MaskMapPointClickArgs.cs
  TravelScript/Model/MaskMap/MaskMapPointLabel.cs
  TravelScript/Model/MaskMap/MaskMapPointQueryModels.cs
  TravelScript/Model/MouseHook.cs
  TravelScript/Model/Notice.cs
  TravelScript/Model/SentenceAnalysis.cs
  TravelScript/Model/SettingItem.cs
  TravelScript/Model/Singleton.cs
  TravelScript/Model/StatusItem.cs
  TravelScript/Model/TranslationResult.cs
  TravelScript/Model/UpdateOption.cs
  TravelScript/Model/VocabularyItem.cs
  TravelScript/Model/VoiceConfig.cs
  TravelScript/Model/WordAnalysis.cs
  TravelScript/Model/WordBookEntry.cs
  TravelScript/Model/WordEntry.cs
  TravelScript/Properties/launchSettings.json
  TravelScript/Resources/Fonts/Fgi-Regular.ttf
  TravelScript/Resources/Fonts/MiSans-Regular.ttf
  TravelScript/Resources/Fonts/deluge-led.ttf
  TravelScript/Resources/Images/drag.png
  TravelScript/Resources/Images/logo.ico
  TravelScript/Resources/Images/logo.png
  TravelScript/Resources/Themes/AbyssDarknight.xaml
  TravelScript/Resources/Themes/CrimsonFlame.xaml
  TravelScript/Resources/Themes/ElectroSpark.xaml
  TravelScript/Resources/Themes/EmeraldVerdure.xaml
  TravelScript/Resources/Themes/EternalFrost.xaml
  TravelScript/Resources/Themes/HydroWave.xaml
  TravelScript/Resources/Themes/LiyueStarrySky.xaml
  TravelScript/Resources/Themes/MondstadtParchment.xaml
  TravelScript/Resources/Themes/SakuraBlossom.xaml
  TravelScript/Service/ApplicationHostService.cs
  TravelScript/Service/ConfigService.cs
  TravelScript/Service/Interface/IConfigService.cs
  TravelScript/Service/Interface/IHoYoLabMapApiService.cs
  TravelScript/Service/Interface/IKongyingTavernApiService.cs
  TravelScript/Service/Interface/IMaskMapPointService.cs
  TravelScript/Service/Interface/IMihoyoMapApiService.cs
  TravelScript/Service/Interface/IMissingTranslationReporter.cs
  TravelScript/Service/Interface/ITranslationService.cs
  TravelScript/Service/Interface/IUpdateService.cs
  TravelScript/Service/MemoryFileCache.cs
  TravelScript/Service/MihoyoMapApiService.cs
  TravelScript/Service/MissingTranslationCollectionSettings.cs
  TravelScript/Service/Model/MihoyoMap/Requests/LabelTreeRequest.cs
  TravelScript/Service/Model/MihoyoMap/Requests/PointInfoRequest.cs
  TravelScript/Service/Model/MihoyoMap/Requests/PointListRequest.cs
  TravelScript/Service/Model/MihoyoMap/Responses/ApiResponse.cs
  TravelScript/Service/Model/MihoyoMap/Responses/LabelNode.cs
  TravelScript/Service/Model/MihoyoMap/Responses/LabelTreeData.cs
  TravelScript/Service/Model/MihoyoMap/Responses/PointGroup.cs
  TravelScript/Service/Model/MihoyoMap/Responses/PointInfoData.cs
  TravelScript/Service/Model/MihoyoMap/Responses/PointItem.cs
  TravelScript/Service/Model/MihoyoMap/Responses/PointListData.cs
  TravelScript/Service/Model/MirrorChyan/LatestResponse.cs
  TravelScript/Service/Model/Oauth/OauthTokenResponse.cs
  TravelScript/Service/Model/OverlayMetric/DispatcherTickMetrics.cs
  TravelScript/Service/Model/OverlayMetric/OverlayMetricsSnapshot.cs
  TravelScript/Service/Notifier/Exception/NotifierException.cs
  TravelScript/Service/OverlayMetricsService.cs
  TravelScript/Service/PageService.cs
  TravelScript/Service/SubtitleToolHostedService.cs
  TravelScript/Service/SupabaseMissingTranslationReporter.cs
  TravelScript/Service/Tavern/KongyingTavernApiService.cs
  TravelScript/Service/Tavern/Model/IconVo.cs
  TravelScript/Service/Tavern/Model/ItemDocModels.cs
  TravelScript/Service/Tavern/Model/ItemTypeVo.cs
  TravelScript/Service/Tavern/Model/MarkerExtraVo.cs
  TravelScript/Service/Tavern/Model/MarkerItemLinkVo.cs
  TravelScript/Service/Tavern/Model/MarkerVo.cs
  TravelScript/Service/UpdateService.cs
  TravelScript/TravelScript.csproj
  TravelScript/User/I18n/en.json
  TravelScript/User/I18n/ja.json
  TravelScript/User/avatar_macro_default.json
  TravelScript/View/AnalysisEntryTemplateSelector.cs
  TravelScript/View/Behavior/ClipboardInterceptor.cs
  TravelScript/View/Behavior/DomainCascadingComboBoxBehavior.cs
  TravelScript/View/Behavior/RightClickSelectBehavior.cs
  TravelScript/View/Behaviors/GenshinNameHighlighter.cs
  TravelScript/View/Behaviors/TextBlockHighlightBehavior.cs
  TravelScript/View/CaptureTestWindow.xaml
  TravelScript/View/CaptureTestWindow.xaml.cs
  TravelScript/View/Controls/CascadeSelector.xaml
  TravelScript/View/Controls/CascadeSelector.xaml.cs
  TravelScript/View/Controls/CodeEditor/CodeBox.cs
  TravelScript/View/Controls/CodeEditor/CodeBox.xaml
  TravelScript/View/Controls/CodeEditor/JsonCodeBox.cs
  TravelScript/View/Controls/Draggable/Adorners/DoubleFormatConverter.cs
  TravelScript/View/Controls/Draggable/Adorners/ResizeRotateAdorner.cs
  TravelScript/View/Controls/Draggable/Adorners/ResizeRotateChrome.cs
  TravelScript/View/Controls/Draggable/Adorners/SizeAdorner.cs
  TravelScript/View/Controls/Draggable/Adorners/SizeChrome.cs
  TravelScript/View/Controls/Draggable/DesignerItemDecorator.cs
  TravelScript/View/Controls/Draggable/DraggableResizableItem.xaml
  TravelScript/View/Controls/Draggable/MoveThumb.cs
  TravelScript/View/Controls/Draggable/ResizeRotateChrome.xaml
  TravelScript/View/Controls/Draggable/ResizeThumb.cs
  TravelScript/View/Controls/Draggable/RotateThumb.cs
  TravelScript/View/Controls/Draggable/SizeChrome.xaml
  TravelScript/View/Controls/Drawer/CustomDrawer.cs
  TravelScript/View/Controls/Drawer/DrawerStyles.xaml
  TravelScript/View/Controls/Drawer/DrawerViewModel.cs
  TravelScript/View/Controls/HotKey/HotKeyTextBox.cs
  TravelScript/View/Controls/MiniMapPointsCanvas.cs
  TravelScript/View/Controls/Overlay/AdjustableOverlayItem.cs
  TravelScript/View/Controls/Overlay/AdjustableOverlayItemStyles.xaml
  TravelScript/View/Controls/Overlay/OverlayLayoutCommittedEventArgs.cs
  TravelScript/View/Controls/PointsCanvas.cs
  TravelScript/View/Controls/Style/ListViewEx.xaml
  TravelScript/View/Controls/TwoStateButton.cs
  TravelScript/View/Controls/Webview/WebpagePanel.cs
  TravelScript/View/Controls/Webview/WebpageWindow.cs
  TravelScript/View/Controls/WpfUi/FaFontIconStyle.xaml
  TravelScript/View/Controls/WpfUiWindow.cs
  TravelScript/View/Converters/AdaptiveUniformGridColumnsConverter.cs
  TravelScript/View/Converters/BooleanToEnableTextConverter.cs
  TravelScript/View/Converters/BooleanToVisibilityRevertConverter.cs
  TravelScript/View/Converters/BorderEffectConverter.cs
  TravelScript/View/Converters/CultureInfoNameToKVPConverter.cs
  TravelScript/View/Converters/DomainNameToCascadingItemConverter.cs
  TravelScript/View/Converters/EnumToKVPConverter.cs
  TravelScript/View/Converters/FavoriteContainsConverter.cs
  TravelScript/View/Converters/HexToSolidColorBrushConverter.cs
  TravelScript/View/Converters/InverseBooleanConverter.cs
  TravelScript/View/Converters/NotNullConverter.cs
  TravelScript/View/Converters/NotNullToVisibilityConverter.cs
  TravelScript/View/Converters/OverlayRelativeOrAbsoluteConverter.cs
  TravelScript/View/Converters/StringToColorConverter.cs
  TravelScript/View/Converters/TrConverter.cs
  TravelScript/View/Converters/WordBookContainsConverter.cs
  TravelScript/View/Drawable/DrawContent.cs
  TravelScript/View/Drawable/LineDrawable.cs
  TravelScript/View/Drawable/RectDrawable.cs
  TravelScript/View/Drawable/TextDrawable.cs
  TravelScript/View/Drawable/VisionContext.cs
  TravelScript/View/MainWindow.xaml
  TravelScript/View/MainWindow.xaml.cs
  TravelScript/View/MaskWindow.xaml
  TravelScript/View/MaskWindow.xaml.cs
  TravelScript/View/Pages/DictionaryManagePage.xaml
  TravelScript/View/Pages/DictionaryManagePage.xaml.cs
  TravelScript/View/Pages/GlobalSettingsPage.xaml
  TravelScript/View/Pages/GlobalSettingsPage.xaml.cs
  TravelScript/View/Pages/HotkeysPage.xaml
  TravelScript/View/Pages/HotkeysPage.xaml.cs
  TravelScript/View/Pages/LauncherPage.xaml
  TravelScript/View/Pages/LauncherPage.xaml.cs
  TravelScript/View/Pages/NotificationsPage.xaml
  TravelScript/View/Pages/NotificationsPage.xaml.cs
  TravelScript/View/Pages/View/HardwareAccelerationView.xaml
  TravelScript/View/Pages/View/HardwareAccelerationView.xaml.cs
  TravelScript/View/Pages/WordBookPage.xaml
  TravelScript/View/Pages/WordBookPage.xaml.cs
  TravelScript/View/SubtitleOverlay.xaml
  TravelScript/View/SubtitleOverlay.xaml.cs
  TravelScript/View/Windows/AboutWindow.xaml
  TravelScript/View/Windows/AboutWindow.xaml.cs
  TravelScript/View/Windows/CheckUpdateWindow.xaml
  TravelScript/View/Windows/CheckUpdateWindow.xaml.cs
  TravelScript/View/Windows/JsonMonoDialog.xaml
  TravelScript/View/Windows/JsonMonoDialog.xaml.cs
  TravelScript/View/Windows/MapLabelSearchWindow.xaml
  TravelScript/View/Windows/MapLabelSearchWindow.xaml.cs
  TravelScript/View/Windows/PromptDialog.xaml
  TravelScript/View/Windows/PromptDialog.xaml.cs
  TravelScript/View/Windows/RepoUpdateDialog.xaml
  TravelScript/View/Windows/RepoUpdateDialog.xaml.cs
  TravelScript/View/Windows/ThemedMessageBox.xaml
  TravelScript/View/Windows/ThemedMessageBox.xaml.cs
  TravelScript/View/Windows/WelcomeDialog.xaml
  TravelScript/View/Windows/WelcomeDialog.xaml.cs
  TravelScript/View/Windows/WordBookWindow.xaml
  TravelScript/View/Windows/WordBookWindow.xaml.cs
  TravelScript/ViewModel/IViewModel.cs
  TravelScript/ViewModel/MainWindowViewModel.cs
  TravelScript/ViewModel/MapIconImageCache.cs
  TravelScript/ViewModel/MaskMapPointInfoPopupViewModel.cs
  TravelScript/ViewModel/MaskWindowViewModel.cs
  TravelScript/ViewModel/Message/RefreshDataMessage.cs
  TravelScript/ViewModel/NotifyIconViewModel.cs
  TravelScript/ViewModel/Pages/DictionaryManageViewModel.cs
  TravelScript/ViewModel/Pages/GlobalSettingsViewModel.cs
  TravelScript/ViewModel/Pages/HotkeysViewModel.cs
  TravelScript/ViewModel/Pages/LauncherViewModel.cs
  TravelScript/ViewModel/Pages/NotificationEventOption.cs
  TravelScript/ViewModel/Pages/NotificationsViewModel.cs
  TravelScript/ViewModel/Pages/View/HardwareAccelerationViewModel.cs
  TravelScript/ViewModel/Pages/WordBookPageViewModel.cs
  TravelScript/ViewModel/SubtitleOverlayViewModel.cs
  TravelScript/ViewModel/ViewModel.cs
  TravelScript/ViewModel/Windows/FormViewModel.cs
  TravelScript/ViewModel/Windows/JsonMonoViewModel.cs
  TravelScript/ViewModel/WordBookWindowViewModel.cs
  TravelScript/Wine/WinePlatformAddon.cs
  TravelScript/offline_dict.json
  build.ps1
```
