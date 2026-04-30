using System;
using System.Collections.Generic;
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

namespace SFCaller.PnP.Controls.FluentShower
{
    /// <summary>
    /// FluentShowerControl.xaml 的交互逻辑
    /// </summary>
    public partial class FluentShowerControl : System.Windows.Controls.UserControl // 明确指定命名空间
    {
        public FluentShowerControl(string name)
        {
            InitializeComponent();
            textblock.Text = name;
        }
    }
}
