using iNKORE.UI.WPF.Modern.Controls;
using SFCaller.PnP.Models;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Windows;
using Ring = iNKORE.UI.WPF.Modern.Controls.ProgressRing;

namespace SFCaller.PnP.Views.Windows
{
    /// <summary>
    /// FluentSettingWindow.xaml 的交互逻辑
    /// </summary>
    public partial class FluentCallerGUI : Window
    {
        private bool isDisableRandom;
        private List<string> FillListCombo()
        {
            var txtFiles = ProfileControler.GetProfileList()?.Select(path =>
                {
                    string fileName = Path.GetFileName(path);

                    if (fileName.EndsWith(".profile.txt", StringComparison.OrdinalIgnoreCase))
                    {
                        return fileName.Substring(0, fileName.Length - ".profile.txt".Length);
                    }
                    else
                    {
                        string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                        return "* " + nameWithoutExt;
                    }
                })?.ToList() ?? new List<string>();
            ListCombo.ItemsSource = txtFiles;
            if (ListCombo.SelectedItem != null && ListCombo.SelectedItem as string != string.Empty && !txtFiles.Contains(ListCombo.SelectedItem as string))
            {
                ListCombo.SelectedItem=null;
            }
            return txtFiles;
        }

        private bool LoadSelectedProfile(string? Profile)
        {
            int ret;
            if (Profile == null || Profile == string.Empty)
                return false;
            if (Profile.StartsWith("* "))
            {
                Profile = Profile.Substring(2);
                ret = Core.RandomInit(Environment.CurrentDirectory + "\\Profile\\" + Profile);
                if (ret >= 0x5F000000)
                {
                    System.Windows.MessageBox.Show(String.Format("名单初始化失败。\r\n错误代码：0x{0:X2}", ret), "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                ListCombo.SelectedItem = (ListCombo.SelectedItem as string)?.Substring(2);
            }
            Profile = Path.Combine(Environment.CurrentDirectory, "Profile", Profile + ".profile.txt");
            ret = Core.RandomImport(Profile);
            if (ret >= 0x3F000000)
            {
                System.Windows.MessageBox.Show(String.Format("名单读取失败。\r\n错误代码：0x{0:X2}", ret), "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }
        public FluentCallerGUI(bool IsInitProgram)
        {
            var ring = new Ring
            {
                IsActive = true,
            };
            InitializeComponent();
            this.Loaded += FluentCallerGUI_Loaded;
            if (IsInitProgram) this.Height = 320;
            isDisableRandom= IsInitProgram;
            this.DataContext = this;
            NumberCard.Visibility = Random.Visibility = IsInitProgram ? Visibility.Collapsed : Visibility.Visible;
            this.Closing += (s, e) => Window_Closing();
        }

        private void FluentCallerGUI_Loaded(object? sender, System.EventArgs e)
        {
            var items = FillListCombo();

            if (Core.GetIsInitialized())
            {
                IntPtr ptr = Core.GetFilePath();
                if (ptr != IntPtr.Zero)
                {
                    try
                    {
                        string fileName = Path.GetFileName(Marshal.PtrToStringBSTR(ptr));
                        ListCombo.SelectedItem = fileName.Substring(0, fileName.Length - ".profile.txt".Length);
                    }
                    finally
                    {
                        Marshal.FreeBSTR(ptr);
                    }
                }
            }
        }
        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.GetIsInitialized())
            {
                System.Windows.MessageBox.Show("需要选择一个名单。", "提醒", MessageBoxButton.OK, MessageBoxImage.Information);
                FillListCombo();
                return;
            }
            isDisableRandom = false;
            this.Close();
        }

        private void Random_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            Program.notice.RandomCall((int)NumberSlider.Value);
        }

        private void Setting_Click(object sender, RoutedEventArgs e)
        {
            if (!isDisableRandom)
                this.Close();
            new SFCaller.PnP.Views.Windows.FluentSettingWindow().Show();
        }
        private void Window_Closing()
        {
            if(isDisableRandom)
                System.Windows.Application.Current.Shutdown();
        }

        private void ListCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            FillListCombo();
            LoadSelectedProfile(ListCombo.SelectedItem as string);

        }

        private void Quit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            System.Windows.Application.Current.Shutdown();
        }

        private void ListCombo_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            FillListCombo();
        }

        private void NumberCard_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
