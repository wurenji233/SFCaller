using iNKORE.UI.WPF.Modern;
using iNKORE.UI.WPF.Modern.Controls;
using SFCaller.PnP.Models;
using SFCaller.PnP.Views.Pages;
using SFCaller.PnP.Views.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Diagnostics;

namespace SFCaller.PnP
{
    public class Program
    {
        public static NotificationProvider notice = new();
        [STAThread]
        public static void Main(string[] args)
        {
            new Models.Settings().Load();
            string dllPath = ".\\iNKORE.UI.WPF.Modern.Controls";
           if (File.Exists(dllPath))
           {
               Assembly.LoadFrom(dllPath);
           }
            var app = System.Windows.Application.Current ?? new System.Windows.Application();
            var hover = new Views.Windows.HoverFluent();
            var resources = new ResourceDictionary();
            resources.MergedDictionaries.Add(new ThemeResources());
            resources.MergedDictionaries.Add(new XamlControlsResources());
            app.Resources = resources;
            var ProfileList = ProfileControler.GetProfileList() ?? Array.Empty<string>();
            if (ProfileList.Length == 0)
            {
                if(System.Windows.MessageBox.Show("欢迎使用 SFCaller！\r\n" +
                    "目前，没有检测到已导入的名单。\r\n" +
                    "\r\n" +
                    "要开始，请向本软件下的 Profile 文件夹中添加名单文件。操作如下：\r\n" +
                    "1.打开 Profile 文件夹；\r\n" +
                    "2.单击右键，选择“新建” -> “文本文档”，按需重命名;\r\n" +
                    "3.打开该文件，输入名单，确保每行一个条目;\r\n" +
                    "4.完成后保存文件，重新打开本软件，即可加载该名单。\r\n" +
                    "需要注意，本软件包含对多名单的支持，您可以轻松使用多个名单。\r\n" +
                    "\r\n" +
                    "按下下面的“确定”按钮来快速打开 Profile 文件夹。"
                    , "首次使用", MessageBoxButton.OKCancel, MessageBoxImage.Information)==MessageBoxResult.OK)
                {
                    Process.Start("Explorer.exe", '\"' + System.IO.Path.Combine(Environment.CurrentDirectory, "Profile") + '\"');
                    return;
                }
            }
            if (!(ProfileList.Length == 1&& ProfileControler.LoadProfile(ProfileList.First())))
                new FluentCallerGUI(true).ShowDialog();
            app.Run(hover);
        }

    }
}
