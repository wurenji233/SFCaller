using ClassIsland.Shared.Enums;
using SFCaller.Views.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SFCaller.Models
{
    public class Status
    {
        public static Status Instance { get; set; } = new Status();
        public Window fluenthover = new HoverFluent();
        public TimeState lessonstatu;
    }
}
