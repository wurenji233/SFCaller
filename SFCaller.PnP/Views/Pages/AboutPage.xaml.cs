using iNKORE.UI.WPF.Modern.Controls;
using SFCaller.PnP.Models;
using SFCaller.PnP.ViewModel.Pages;
using SFCaller.PnP.Views.Pages;
using SFCaller.PnP.Views.Windows;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Page = iNKORE.UI.WPF.Modern.Controls.Page;
using Ring = iNKORE.UI.WPF.Modern.Controls.ProgressRing;

namespace SFCaller.PnP.Views.Pages
{
    /// <summary>
    /// AboutPage.xaml 的交互逻辑
    /// </summary>
    public partial class AboutPage : Page
    {
        private Random rand = new Random();
        private bool IsDisplayingEasterEgg = false;
        private int CountEasterEgg = 0;
        private int ProviousEasterEggIndex = 0;
        private string[] EasterEggList = new string[]
        {
            " 你在干什么？",
            " I like steam.",
            " Hello World!",
            " Good luck, I guess.",
            " 你能坚持到第1437次吗？",
            " The cake is a lie.",
            " Chinese people tell Chinese stories!",
            " Creeper? Aww man!",
            " There is a zombie on your lawn",
            " 它不应该出现 Bug 的！",
            " Visual Studio 2022 无响应",
            " Mozilla/5.0 (Android 15.0.0 r12; Mobile; rv:148.0) Gecko/148.0 Firefox/148.0",
            " 战术核显卡，一发就可以摧毁一个航母战斗群！",
            " https://www.bilibili.com/video/BV1GJ411x7h7/",
            " :）    你的设备没有遇到问题，不需要重启。我们什么也不收集，然后也不进行任何操作。",
            " 举起物理学的撬棍！",
            " (λ)",
            " 你好呀~ \\(@^0^@)/",
            " 前面的彩蛋，以后再来探索吧！"
        };
        public AboutPage()
        {
            InitializeComponent();
        }

        private void TextBlock_MouseLeftButtonDown_Github(object sender, MouseButtonEventArgs e)
        {
            System.Diagnostics.Process.Start(new ProcessStartInfo("https://github.com/wurenji233/SFCaller") { UseShellExecute = true });
        }

        private void TextBlock_MouseLeftButtonDown_License(object sender, MouseButtonEventArgs e)
        {
            System.Diagnostics.Process.Start(new ProcessStartInfo(System.IO.Path.Combine(Environment.CurrentDirectory, "license.htm")) { UseShellExecute = true });
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            EasterEgg();
        }
        private async Task EasterEgg()
        {
            if (IsDisplayingEasterEgg)
                return;
            CountEasterEgg++;
            WindowHelper.MessageBeep(0x00000000);
            if (CountEasterEgg < 10)
                return;
            IsDisplayingEasterEgg = true;
            int index = rand.Next(EasterEggList.Length);
            if(index == ProviousEasterEggIndex)
            {
                index = (index + 1) % EasterEggList.Length;
            }
            ProviousEasterEggIndex = index;
            string Text = EasterEggList[index];
            for (int i = 0; i <= Text.Length; ++i)
            {
                EditionTextBlock.Text = Text.Substring(0, i);
                await Task.Delay(70);
            }
            IsDisplayingEasterEgg= false;
        }
    }
}
