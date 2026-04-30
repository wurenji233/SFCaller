using System.Windows.Controls;
namespace SFCaller.Controls.NotificationProviders;

public partial class SFCallerNotificationControl : UserControl
{
    public SFCallerNotificationControl(string studentName)
    {
        InitializeComponent();
        RandomStudent.Text = studentName;
    }
}