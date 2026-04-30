using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Core.Abstractions.Services.NotificationProviders;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Models.Notification;
using ClassIsland.Shared.Enums;
using ClassIsland.Shared.Interfaces;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.Hosting;
using SFCaller.Controls.NotificationProviders;
using SFCaller.Models;
using SFCaller.Views.Windows;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace SFCaller.Services.NotificationProvidersNew;

[NotificationProviderInfo(
    "9B570BF1-9A32-40C0-9D5D-4FFA69E03A37",
    "SFCallerServices",
    PackIconKind.AccountCheck,
    "用于为SFCaller提供通知接口")]
public class SFCallerNotificationProviderNew : NotificationProviderBase
{
    public async void RandomCall(int stunum)
    {
        if (Settings.Instance.General.BreakDisable & Status.Instance.lessonstatu == TimeState.Breaking) return;
        IntPtr ptr1 = Core.SimpleRandom(stunum, Plugin.RandomType, Plugin.CreditRatePercent,0);
        string output = Marshal.PtrToStringBSTR(ptr1);
        output=output.Substring(0,output.Length-1); // 去掉末尾的换行符
        var sb = new StringBuilder();
        int count = 0, hashCount, c0, end;
        while (count < output.Length)
        {
            if (output[count] == '#')
            {
                hashCount = 0;
                while (count < output.Length && output[count] == '#')
                {
                    hashCount++;
                    count++;
                }
                c0 = count;
                end = count + hashCount;
                while (c0 < output.Length && c0 < end)
                {
                    if (output[c0] == '\x1F' || output[c0] == '\n')
                        break;
                    c0++;
                    count++;
                }
            }
            else
            {
                sb.Append(output[count]);
                count++;
            }
        }
        string ShowerOutput = sb.ToString().Replace('\x1F', ' ');
        Marshal.FreeBSTR(ptr1); // 释放分配的 BSTR 内存

        sb = new StringBuilder();
        count = 0;
        while (count < output.Length)
        {
            if (output[count] == '#')
            {
                hashCount = 0;
                while (count < output.Length && output[count] == '#')
                {
                    hashCount++;
                    count++;
                }
                // 删除前面的 hashCount 个字符（如果不足则删除到空）
                for (int k = 0; k < hashCount && sb.Length > 0; k++)
                {
                    char lastChar = sb[sb.Length - 1];
                    if (lastChar == '\x1F' || lastChar == '\n')
                    {
                        break;
                    }
                    sb.Length--;
                }
            }
            else
            {
                sb.Append(output[count]);
                count++;
            }
        }
        string TTSOutput = sb.ToString().Replace('\x1F', ' ').Replace("\n", " ");
        ShowNotification(new NotificationRequest()
        {
            MaskContent = new NotificationContent()
            {
                Content = new SFCallerNotificationControl(ShowerOutput.Replace("\n", " ")),
                Duration = new TimeSpan(0, 0, 0, 0, TTSOutput.Length * 1000 / 5 + 200),
                IsSpeechEnabled = true,
                SpeechContent = TTSOutput,
            }
        });
        var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var showers = new System.Collections.Generic.List<SFCaller.Views.Windows.FluentShower>();
        for (int i = 0; i < lines.Length; i++)
        {
            int dh = i * 150 - (lines.Length >= 6 ? 75 * 6 : lines.Length * 75) + 75;
            var shower = new SFCaller.Views.Windows.FluentShower(lines[i], dh);
            shower.Show();
            try
            {
                shower.Top += dh;
            }
            catch { }
            showers.Add(shower);
        }

        await Task.Delay(TTSOutput.Length * 1000 / 5 + 200);

        // 关闭所有弹窗
        foreach (var s in showers)
        {
            try { s.Close(); } catch { }
        }
    }
}
