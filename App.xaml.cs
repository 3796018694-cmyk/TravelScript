using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using TravelScript.Core.Recognition.OCR;
using TravelScript.Core.Recognition.ONNX;
using TravelScript.GameTask;
using TravelScript.Helpers;
using TravelScript.Helpers.Extensions;
using TravelScript.Helpers.Win32;
using TravelScript.Hutao;
using TravelScript.Service;
using TravelScript.Service.Interface;

// using TravelScript.Service.Notifier; // deleted: NotifierManager
using TravelScript.View;
using TravelScript.View.Pages;
using TravelScript.ViewModel;
using TravelScript.ViewModel.Pages;
using TravelScript.ViewModel.Pages.View;
using LazyCache;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.RichTextBox.Abstraction;
using Wpf.Ui;
using Wpf.Ui.DependencyInjection;
using Wpf.Ui.Violeta.Appearance;
using Wpf.Ui.Violeta.Controls;

// Wine 平台适配
using TravelScript.Platform.Wine;
using TravelScript.Service.Tavern;

namespace TravelScript;

public partial class App : Application
{
    // The.NET Generic Host provides dependency injection, configuration, logging, and other services.
    // https://docs.microsoft.com/dotnet/core/extensions/generic-host
    // https://docs.microsoft.com/dotnet/core/extensions/dependency-injection
    // https://docs.microsoft.com/dotnet/core/extensions/configuration
    // https://docs.microsoft.com/dotnet/core/extensions/logging
    private static readonly IHost _host = Host.CreateDefaultBuilder()
        .CheckIntegration()
        .UseElevated()
        .UseSingleInstance("TravelScript")
        .ConfigureLogging(builder => { builder.ClearProviders(); })
        .ConfigureServices((context, services) =>
            {
                // 提前初始化配置
                var configService = new ConfigService();
                services.AddSingleton<IConfigService>(sp => configService);
                var all = configService.Get();

                var logFolder = Path.Combine(AppContext.BaseDirectory, "log");
                Directory.CreateDirectory(logFolder);
                var logFile = Path.Combine(logFolder, "travel-script.log");

                // RichTextBoxImpl/IRichTextBox were deleted
                // var richTextBox = new RichTextBoxImpl();
                // services.AddSingleton<IRichTextBox>(richTextBox);

                var loggerConfiguration = new LoggerConfiguration()
                    .WriteTo.File(logFile,
                        outputTemplate:
                        "[{Timestamp:HH:mm:ss.fff}] [{Level:u3}] {SourceContext}{NewLine}{Message}{NewLine}{Exception}{NewLine}",
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 31,
                        retainedFileTimeLimit: TimeSpan.FromDays(21))
                    .WriteTo.Console(outputTemplate:
                        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                    .MinimumLevel.Debug()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Warning);
                // RichTextBox logger was deleted
                // if (all.MaskWindowConfig is { MaskEnabled: true, ShowLogBox: true })
                // {
                //     loggerConfiguration.WriteTo.RichTextBox(richTextBox, LogEventLevel.Information,
                //         "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}");
                // }

                Log.Logger = loggerConfiguration.CreateLogger();
                services.AddSingleton<IMissingTranslationReporter, SupabaseMissingTranslationReporter>();
                // services.AddSingleton<ITranslationService, JsonTranslationService>(); // deleted

                services.AddLogging(c => c.AddSerilog());
                // if ("zh-Hans".Equals(all.OtherConfig.UiCultureInfoName, StringComparison.OrdinalIgnoreCase))
                // {
                //     services.AddLogging(c => c.AddSerilog());
                // }
                // else
                // {
                //     services.AddLogging(logging =>
                //     {
                //         logging.ClearProviders();
                //         logging.SetMinimumLevel(LogLevel.Debug);
                //         logging.AddFilter("Microsoft", LogLevel.Warning);
                //         logging.AddFilter("Microsoft.Hosting.Lifetime", LogLevel.Warning);
                //         logging.Services.AddSingleton<ILoggerProvider, TranslatingSerilogLoggerProvider>();
                //     });
                // }

                services.AddLocalization();

                services.AddNavigationViewPageProvider();
                // App Host
                services.AddHostedService<ApplicationHostService>();
                // Page resolver service
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<IUpdateService, UpdateService>();

                // Service containing navigation, same as INavigationWindow... but without window
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<ISnackbarService, SnackbarService>();

                // Main window with navigation
                services.AddView<INavigationWindow, MainWindow, MainWindowViewModel>();
                services.AddSingleton<NotifyIconViewModel>();

                // Views — most pages deleted; only HardwareAccelerationView remains under View/Pages/View/
                // services.AddView<HomePage, HomePageViewModel>();
                // services.AddView<ScriptControlPage, ScriptControlViewModel>();
                // services.AddView<TriggerSettingsPage, TriggerSettingsPageViewModel>();
                // services.AddView<MacroSettingsPage, MacroSettingsPageViewModel>();
                // services.AddView<CommonSettingsPage, CommonSettingsPageViewModel>();
                // services.AddView<TaskSettingsPage, TaskSettingsPageViewModel>();
                // services.AddView<HotKeyPage, HotKeyPageViewModel>();
                // services.AddView<NotificationSettingsPage, NotificationSettingsPageViewModel>();
                // services.AddView<KeyMouseRecordPage, KeyMouseRecordPageViewModel>();
                // services.AddView<JsListPage, JsListViewModel>();
                // services.AddView<MapPathingPage, MapPathingViewModel>();
                // services.AddView<OneDragonFlowPage, OneDragonFlowViewModel>();
                // services.AddSingleton<PathingConfigViewModel>();
                // services.AddView<PathingConfigView, PathingConfigViewModel>();
                // services.AddView<KeyBindingsSettingsPage, KeyBindingsSettingsPageViewModel>();

                // ==================== Task: Navigation Pages ====================
                services.AddView<LauncherPage, LauncherViewModel>();
                services.AddView<DictionaryManagePage, DictionaryManageViewModel>();
                services.AddView<WordBookPage, WordBookPageViewModel>();
                services.AddView<NotificationsPage, NotificationsViewModel>();
                services.AddView<HotkeysPage, HotkeysViewModel>();
                services.AddView<GlobalSettingsPage, GlobalSettingsViewModel>();

                // 一条龙 ViewModels
                // services.AddSingleton<CraftViewModel>();
                // services.AddSingleton<DailyCommissionViewModel>();
                // services.AddSingleton<DailyRewardViewModel>();
                // services.AddSingleton<DomainViewModel>();
                // services.AddSingleton<ForgingViewModel>();
                // services.AddSingleton<LeyLineBlossomViewModel>();
                // services.AddSingleton<MailViewModel>();
                // services.AddSingleton<SereniteaPotViewModel>();
                // services.AddSingleton<TcgViewModel>();

                // My Services
                services.AddSingleton<OverlayMetricsService>();
                services.AddSingleton<TaskTriggerDispatcher>();
                // services.AddSingleton<NotificationService>(); // deleted
                // services.AddHostedService(sp => sp.GetRequiredService<NotificationService>()); // deleted
                // services.AddSingleton<NotifierManager>(); // deleted
                // services.AddSingleton<IScriptService, ScriptService>(); // deleted
                services.AddSingleton<HutaoNamedPipe>();
                services.AddSingleton<BgiOnnxFactory>();
                services.AddSingleton<OcrFactory>();

                // OCR 自训练模块 — 通过工厂方法从 ConfigService 获取 TrainingConfig
                services.AddSingleton(sp => sp.GetRequiredService<IConfigService>().Get().TrainingConfig);

                services.AddSingleton<Core.Training.SubtitleCollector>();
                services.AddSingleton<Core.Training.ImageDistortionPipeline>();
                services.AddSingleton<Core.Training.ConfusableCharEnricher>();
                services.AddSingleton<Core.Training.LabelPairingService>();
                services.AddSingleton<Core.Training.VideoFrameCollector>();
                services.AddSingleton<Core.Training.FontResourceCrawler>();
                services.AddSingleton<Core.Training.TrainingDatasetManager>();
                services.AddSingleton<Core.Training.ModelUpdateService>();
                services.AddSingleton<Core.Recognition.OCR.CustomOcrModelManager>();
                services.AddMemoryCache();
                services.AddSingleton<IAppCache, CachingService>();
                services.AddSingleton<MemoryFileCache>();
                services.AddSingleton<IMihoyoMapApiService, MihoyoMapApiService>();
                services.AddSingleton<IKongyingTavernApiService, KongyingTavernApiService>();
                // services.AddSingleton<IHoYoLabMapApiService, HoYoLabMapApiService>(); // deleted
                // services.AddSingleton<IMaskMapPointService, MaskMapPointService>(); // deleted

                // ==================== Task 2: 系统检测与语音 ====================

                // 进程检测器（通过工厂方法设置扫描间隔）
                services.AddSingleton(sp =>
                {
                    var config = sp.GetRequiredService<IConfigService>().Get();
                    var intervalMs = config.SubtitleToolConfig.ProcessScanIntervalSeconds * 1000;
                    return new Core.Process.GenshinProcessDetector(
                        sp.GetRequiredService<ILogger<Core.Process.GenshinProcessDetector>>(),
                        intervalMs);
                });

                // 网络检测器
                services.AddSingleton(sp =>
                {
                    var config = sp.GetRequiredService<IConfigService>().Get();
                    var intervalSec = config.SubtitleToolConfig.NetworkCheckIntervalSeconds;
                    return new Core.Network.NetworkChecker(
                        sp.GetRequiredService<ILogger<Core.Network.NetworkChecker>>(),
                        "8.8.8.8",
                        intervalSec);
                });

                // 自动激活控制器
                services.AddSingleton(sp =>
                {
                    var config = sp.GetRequiredService<IConfigService>().Get();
                    var hideDelay = config.SubtitleToolConfig.HideDelaySeconds;
                    return new Core.Process.AutoActivationController(
                        sp.GetRequiredService<ILogger<Core.Process.AutoActivationController>>(),
                        sp.GetRequiredService<Core.Process.GenshinProcessDetector>(),
                        sp.GetRequiredService<Core.Network.NetworkChecker>(),
                        hideDelay);
                });

                // 系统托盘管理器
                services.AddSingleton<Core.Tray.SystemTrayManager>();

                // 语音配置
                services.AddSingleton(sp =>
                {
                    var config = sp.GetRequiredService<IConfigService>().Get();
                    var toolConfig = config.SubtitleToolConfig;
                    return new Model.VoiceConfig
                    {
                        Accent = toolConfig.TtsAccent,
                        Speed = toolConfig.TtsSpeed,
                        Engine = toolConfig.TtsEngine,
                        ReadMode = toolConfig.DefaultReadMode
                    };
                });

                // TTS 提供者（离线引擎）
                services.AddSingleton<Core.TTS.OfflineTTSProvider>();
                services.AddSingleton<Core.TTS.AITTSProvider>(sp =>
                {
                    var config = sp.GetRequiredService<IConfigService>().Get();
                    var apiKey = config.SubtitleToolConfig.DeepSeekApiKey;
                    return new Core.TTS.AITTSProvider(
                        sp.GetRequiredService<ILogger<Core.TTS.AITTSProvider>>(),
                        apiKey);
                });

                // ITTSProvider 默认使用离线引擎
                services.AddSingleton<Core.TTS.ITTSProvider>(sp =>
                    sp.GetRequiredService<Core.TTS.OfflineTTSProvider>());

                // 播放控制器
                services.AddSingleton<Core.TTS.PlaybackController>();

                // ==================== 翻译子系统 ====================

                // 离线词典引擎
                services.AddSingleton(sp =>
                {
                    var engine = new Core.Dictionary.DictionaryEngine();

                    // 多路径查找离线词库
                    var baseDir = AppContext.BaseDirectory;
                    var candidatePaths = new[]
                    {
                        System.IO.Path.Combine(baseDir, "Assets", "Dict", "offline_dict.json"),
                        System.IO.Path.Combine(baseDir, "Assets", "offline_dict.json"),
                        System.IO.Path.Combine(baseDir, "offline_dict.json"),
                    };

                    var logger = sp.GetRequiredService<Microsoft.Extensions.Logging
                        .ILogger<Core.Dictionary.DictionaryEngine>>();

                    foreach (var dictPath in candidatePaths)
                    {
                        if (System.IO.File.Exists(dictPath))
                        {
                            var count = engine.Load(dictPath);
                            logger.LogInformation("离线词库已加载: {Count} 条词条 (路径={Path})", count, dictPath);
                            return engine;
                        }
                    }

                    logger.LogWarning("未找到离线词库文件，已搜索: {Paths}", string.Join(", ", candidatePaths));
                    return engine;
                });

                // DeepSeek 翻译 API 服务
                services.AddSingleton(sp =>
                {
                    var config = sp.GetRequiredService<IConfigService>().Get();
                    var apiKey = config.SubtitleToolConfig.DeepSeekApiKey;

                    // Fallback: check root config.json (where the user's API key is stored)
                    if (string.IsNullOrWhiteSpace(apiKey))
                    {
                        var rootConfigPath = System.IO.Path.Combine(AppContext.BaseDirectory, "config.json");
                        if (System.IO.File.Exists(rootConfigPath))
                        {
                            try
                            {
                                var rootJson = System.IO.File.ReadAllText(rootConfigPath);
                                var rootCfg = Newtonsoft.Json.JsonConvert
                                    .DeserializeObject<Core.Config.SubtitleToolConfig>(rootJson);
                                apiKey = rootCfg?.DeepSeekApiKey ?? "";
                            }
                            catch { }
                        }
                    }

                    var tlogger = sp.GetRequiredService<Microsoft.Extensions.Logging
                        .ILogger<Core.Translation.TranslationService>>();
                    if (!string.IsNullOrWhiteSpace(apiKey))
                        tlogger.LogInformation("DeepSeek API Key 已配置 ({Len} 字符)", apiKey.Length);
                    else
                        tlogger.LogWarning("DeepSeek API Key 未配置 — 翻译将仅使用离线词典");

                    var targetLang = config.SubtitleToolConfig.TargetLanguage;
                    if (string.IsNullOrWhiteSpace(targetLang)) targetLang = "Chinese";
                    tlogger.LogInformation("目标翻译语言: {Lang}", targetLang);

                    return new Core.Translation.TranslationService(apiKey, System.TimeSpan.FromSeconds(8), tlogger)
                    {
                        TargetLanguage = targetLang
                    };
                });

                // 翻译缓存服务
                services.AddSingleton(sp =>
                {
                    var config = sp.GetRequiredService<IConfigService>().Get();
                    var cachePath = config.LocalDataSettings.CacheFilePath;
                    return new Core.Translation.TranslationCacheService(
                        sp.GetRequiredService<ILogger<Core.Translation.TranslationCacheService>>(),
                        cachePath);
                });

                // 翻译流水线
                services.AddSingleton(sp =>
                {
                    var dictEngine = sp.GetRequiredService<Core.Dictionary.DictionaryEngine>();
                    var translationService = sp.GetRequiredService<Core.Translation.TranslationService>();
                    var cacheService = sp.GetRequiredService<Core.Translation.TranslationCacheService>();
                    var knowledgeStorage = sp.GetRequiredService<Core.WordBook.KnowledgeStorage>();
                    return new Core.Translation.TranslationPipeline(dictEngine, translationService, cacheService, knowledgeStorage);
                });

                // ==================== WordBook: 单词本持久化 ====================
                services.AddSingleton<Core.WordBook.WordBookStorage>();
                services.AddSingleton<Core.WordBook.WordBookService>();

                // ==================== Favorites: 收藏夹持久化 ====================
                services.AddSingleton<Core.WordBook.FavoriteStorage>();
                services.AddSingleton<Core.WordBook.FavoriteService>();

                // ==================== Knowledge: 知识内化沉淀 ====================
                services.AddSingleton<Core.WordBook.KnowledgeStorage>();

                // ==================== Task 3: 悬浮窗 UI ====================

                // 配置管理器（读写 config.json）
                services.AddSingleton<Core.Config.ConfigManager>();

                // 主题模板引擎（将 config.json 主题配置转为 WPF 视觉资源）
                services.AddSingleton(sp =>
                {
                    var configMgr = sp.GetRequiredService<Core.Config.ConfigManager>();
                    return new Core.Theme.ThemeManager(
                        configMgr.Config,
                        sp.GetRequiredService<ILogger<Core.Theme.ThemeManager>>());
                });

                // 字幕悬浮窗 ViewModel
                services.AddSingleton<ViewModel.SubtitleOverlayViewModel>();

                // 生命周期宿主服务：自动启停进程检测和网络检测
                services.AddHostedService<SubtitleToolHostedService>();

                // ServerTimeProvider/IServerTimeProvider were deleted
                // services.AddSingleton(TimeProvider.System);
                // services.AddSingleton<IServerTimeProvider, ServerTimeProvider>();

                // Configuration
                //services.Configure<AppConfig>(context.Configuration.GetSection(nameof(AppConfig)));

                // I18N was deleted
                // I18N.Culture = new CultureInfo("zh-Hans"); // #1846
            }
        )
        .Build();

    public static IServiceProvider ServiceProvider => _host.Services;

    public static ILogger<T> GetLogger<T>()
    {
        return _host.Services.GetService<ILogger<T>>()!;
    }

    /// <summary>
    /// Gets registered service.
    /// </summary>
    /// <typeparam name="T">Type of the service to get.</typeparam>
    /// <returns>Instance of the service or <see langword="null"/>.</returns>
    public static T? GetService<T>() where T : class
    {
        return _host.Services.GetService(typeof(T)) as T;
    }

    /// <summary>
    /// Gets registered service.
    /// </summary>
    /// <returns>Instance of the service or <see langword="null"/>.</returns>
    /// <returns></returns>
    public static object? GetService(Type type)
    {
        return _host.Services.GetService(type);
    }

    /// <summary>
    /// Occurs when the application is loading.
    /// </summary>
    protected override async void OnStartup(StartupEventArgs e)
    {
        Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.Normal;
        // Wine 平台适配
        WinePlatformAddon.ApplyApplicationConfig();
        base.OnStartup(e);

        try
        {
            // 分配控制台窗口以支持控制台输出
            ConsoleHelper.AllocateConsole("Travel Script Console");
            RegisterEvents();
            await _host.StartAsync();
            // ServerTimeHelper/IServerTimeProvider were deleted
            // ServerTimeHelper.Initialize(_host.Services.GetRequiredService<IServerTimeProvider>());
            await UrlProtocolHelper.RegisterAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ConsoleHelper.WriteError($"应用程序启动失败: {ex.Message}");

            try
            {
                HandleException(ex);
            }
            catch (Exception ex2)
            {
                Debug.WriteLine(ex2);
                ConsoleHelper.WriteError($"应用程序启动失败打印日志时又失败了: {ex2.Message}");
            }

            if (Debugger.IsAttached)
            {
                Debugger.Break();
            }
        }
    }

    /// <summary>
    /// Occurs when the application is closing.
    /// </summary>
    protected override async void OnExit(ExitEventArgs e)
    {
        base.OnExit(e);

        ConsoleHelper.WriteLine("Travel Script 应用程序正在关闭...");

        TempManager.CleanUp();

        await _host.StopAsync();
        _host.Dispose();

        // 释放控制台窗口
        ConsoleHelper.FreeConsoleWindow();
    }

    /// <summary>
    /// 注册事件
    /// </summary>
    private void RegisterEvents()
    {
        //Task线程内未捕获异常处理事件
        TaskScheduler.UnobservedTaskException += TaskSchedulerUnobservedTaskException;

        //UI线程未捕获异常处理事件（UI主线程）
        this.DispatcherUnhandledException += AppDispatcherUnhandledException;

        //非UI线程未捕获异常处理事件(例如自己创建的一个子线程)
        AppDomain.CurrentDomain.UnhandledException += CurrentDomainUnhandledException;
    }

    private static void TaskSchedulerUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        try
        {
            // 忽略V8引擎释放后pending的Task回调抛出的异常
            if (IsV8EngineReleasedException(e.Exception))
            {
                return;
            }

            HandleException(e.Exception);
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }
        finally
        {
            e.SetObserved();
        }
    }

    private static bool IsV8EngineReleasedException(Exception? ex)
    {
        while (ex != null)
        {
            if (ex.Message?.Contains("V8 object has been released") == true)
            {
                return true;
            }

            ex = ex.InnerException;
        }

        return false;
    }

    //非UI线程未捕获异常处理事件(例如自己创建的一个子线程)
    private static void CurrentDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        try
        {
            if (e.ExceptionObject is Exception exception)
            {
                HandleException(exception);
            }
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }
        finally
        {
            //ignore
        }
    }

    //UI线程未捕获异常处理事件（UI主线程）
    private static void AppDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            HandleException(e.Exception);
        }
        catch (Exception ex)
        {
            HandleException(ex);
        }
        finally
        {
            //处理完后，我们需要将Handler=true表示已此异常已处理过
            e.Handled = true;
        }
    }

    private static void HandleException(Exception e)
    {
        if (e.InnerException != null)
        {
            e = e.InnerException;
        }

        // ExceptionReport was deleted; use fallback directly
        // try
        // {
        //     ExceptionReport.Show(e);
        // }
        // catch
        // {
        //     // Fallback.
            System.Windows.Forms.MessageBox.Show(
                $"""
                 程序异常：{e.Source}
                 --
                 {e.StackTrace}
                 --
                 {e.Message}
                 """
            );
        // }

        // log
        GetLogger<App>().LogDebug(e, "UnHandle Exception");
    }
}
