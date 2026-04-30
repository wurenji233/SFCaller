using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Extensions.Registry;
using SFCaller.Models;
using SFCaller.PluginForClassIsland.Models;
using SFCaller.Services.SFCallerHostService;
using SFCaller.Services.NotificationProvidersNew;
using SFCaller.Views.Pages;
using SFCaller.Views.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;

namespace SFCaller;

[PluginEntrance]
public class Plugin : PluginBase
{
    public static string PlugincfgFolder;

    public static int CreditRatePercent = 80;
    public static int RandomType = 1;
    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        Log.WriteLog("Plugin.cs", "Debug", "SFCaller Plugin Initializing");
        PlugincfgFolder = PluginConfigFolder;
        services.AddHostedService<SFCallerHostService>();
        services.AddNotificationProvider<SFCallerNotificationProviderNew>();
        services.AddSettingsPage<ClassIslandSettingPage>();

        AppBase.Current.AppStarted += (_, _) =>
        {
            new Models.Settings().Load();
            string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins\\Plugin.SFCaller", "iNKORE.UI.WPF.Modern.Controls");
            if (File.Exists(dllPath))
            {
                Assembly.LoadFrom(dllPath);
            }

            if (Settings.Instance.Hover.IsEnable)
            {
                Status.Instance.fluenthover.Show();
            }
            
        };
    }

}
