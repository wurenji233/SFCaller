using Google.Protobuf.WellKnownTypes;
using iNKORE.UI.WPF.Modern;
using iNKORE.UI.WPF.Modern.Controls;
using SFCaller.Services.NotificationProvidersNew;
using System.Net.NetworkInformation;
using System.Windows;
using Ring = iNKORE.UI.WPF.Modern.Controls.ProgressRing;

namespace SFCaller.Views.Windows
{
    /// <summary>
    /// FluentSettingWindow.xaml 的交互逻辑
    /// </summary>
    public partial class FluentCallerGUI : Window
    {
        public FluentCallerGUI()
        {
            var ring = new Ring
            {
                IsActive = true,
            };

            InitializeComponent();

            RateSlider.Value= Plugin.CreditRatePercent;
            RandomSlider.Value = Plugin.RandomType;
        }

        private void Quit_Click(object sender, RoutedEventArgs e)
        {
            Plugin.CreditRatePercent = (int)RateSlider.Value;
            Plugin.RandomType = (int)RandomSlider.Value;
            this.Close();
        }

        private void Random_Click(object sender, RoutedEventArgs e)
        {
            Plugin.CreditRatePercent = (int)RateSlider.Value;
            Plugin.RandomType = (int)RandomSlider.Value;
            this.Close();
            new SFCallerNotificationProviderNew().RandomCall((int)NumberSlider.Value);
        }
    }
}
