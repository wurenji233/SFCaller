using iNKORE.UI.WPF.Modern.Controls;
using SFCaller.PnP.Models;
using System;
using System.Collections.Generic;
using System.IO;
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
using Page = iNKORE.UI.WPF.Modern.Controls.Page;

namespace SFCaller.PnP.Views.Pages
{
    /// <summary>
    /// SoundPage.xaml 的交互逻辑
    /// </summary>
    public partial class SoundPage : Page
    {
        private void FillNoticeSoundCombo()
        {
            string profileDir = System.IO.Path.Combine(Environment.CurrentDirectory, "Sounds");
            if (Directory.Exists(profileDir))
            {
                var txtFiles = Directory.GetFiles(profileDir, "*.wav")
                    .Concat(Directory.GetFiles(profileDir, "*.mp3"))
                    .Select(path =>
                    {
                        return Path.GetFileName(Path.GetFileName(path));
                    }).ToList();
                NoticeSoundCombo.ItemsSource = txtFiles;
            }
            else
            {
                NoticeSoundCombo.ItemsSource = new List<string>();
            }
        }
        public SoundPage()
        {
            InitializeComponent();
            FillNoticeSoundCombo();
            NoticeSoundCombo.SelectedItem = Settings.Instance.Sound.NoticeSound;

        }

        private void NoticeSoundCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Settings.Instance.Sound.NoticeSound = NoticeSoundCombo.SelectedItem as string ?? "";
        }
    }
}
        