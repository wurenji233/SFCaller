using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SFCaller.PnP.Models
{
    class ProfileControler
    {
        public static string[]? GetProfileList()
        {
            try
            {
                string profileDir = System.IO.Path.Combine(Environment.CurrentDirectory, "Profile");

                if (!Directory.Exists(Path.Combine(Environment.CurrentDirectory, "Profile")))
                {
                    Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory, "Profile"));
                    return null;
                }
                return Directory.GetFiles(profileDir, "*.txt");
            }
            catch 
            { 
                return null;
            }
        }
        public static bool LoadProfile(string? Profile)
        {
            if(Profile== null)
                return false;
            int ret;
            if (!Profile.EndsWith(".profile.txt", StringComparison.OrdinalIgnoreCase))
            {
                ret = Core.RandomInit(Profile.Substring(0, Profile.Length - 4));
                if (ret >= 0x5F000000)
                {
                    System.Windows.MessageBox.Show(String.Format("自动化名单初始化失败。\r\n错误代码：0x{0:X2}", ret), "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            ret = Core.RandomImport(Profile);
            if (ret >= 0x3F000000)
            {
                System.Windows.MessageBox.Show(String.Format("自动化名单读取失败。\r\n错误代码：0x{0:X2}", ret), "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }
    }
}
