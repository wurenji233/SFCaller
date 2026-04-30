using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.Hosting;
using SFCaller.PnP.Models;
using SFCaller.PnP.Views.Windows;
using System.IO;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Text;

namespace SFCaller.PnP.Models
{
    public class NotificationProvider
    {
        static private Prompt? prompt = null;
        static private System.Windows.Media.MediaPlayer player = new();
        static public SpeechSynthesizer synth = new();
        VoiceGender[] GenderList = { VoiceGender.Male, VoiceGender.Female, VoiceGender.Neutral };
        public NotificationProvider()
        {
            player.MediaEnded += (sender, e) =>
            {
                if (Settings.Instance.Sound.IsLoop)
                {
                    player.Position = TimeSpan.Zero;
                    player.Play();
                }
            };
        }
        public async void RandomCall(int stunum)
        {
            IntPtr ptr1 = IntPtr.Zero;
            string output;
            try
            {
                ptr1 = Core.SimpleRandom(stunum, Settings.Instance.General.RandomType,
                    Settings.Instance.General.RandomRatePercent,
                    Settings.Instance.General.IsWriteBack ? 1 : 0);
                output = Marshal.PtrToStringBSTR(ptr1);
            }
            finally
            {
                if(ptr1 != IntPtr.Zero)
                    Marshal.FreeBSTR(ptr1); // 释放分配的 BSTR 内存
            }
            output = output.Substring(0, output.Length - 1); // 去掉末尾的换行符
            var sb = new StringBuilder();
            int count = 0,hashCount,c0,end;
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
            var lines = ShowerOutput.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var showers = new List<FluentShower>();
            for (int i = 0; i < lines.Length; i++)
            {
                int dh = i * 150 - (lines.Length >= 6 ? 75 * 6 : lines.Length * 75) + 75;
                var shower = new FluentShower(lines[i], dh);
                shower.Show();
                try
                {
                    shower.Top += dh;
                }
                catch { }
                showers.Add(shower);
            }
            if(Settings.Instance.Sound.IsOpenNotice)
            {
                Uri uri = new(Path.Combine(Environment.CurrentDirectory, "Sounds", Settings.Instance.Sound.NoticeSound), UriKind.Relative);
                if (!(Settings.Instance.Sound.IsContinue && player.Source != null && player.Source == uri))
                {
                    player.Open(uri);
                }
                player.Volume = Settings.Instance.Sound.NoticeVolume / 100.0;
                player.Play();
            }

            if (Settings.Instance.Sound.IsOpenTTS)
            {
                synth.Rate = Settings.Instance.Sound.TTSRate;
                synth.Volume = Settings.Instance.Sound.TTSVolume;
                synth.SelectVoiceByHints(GenderList[Settings.Instance.Sound.TTSGender]);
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
                string TTSOutput = sb.ToString().Replace('\x1F', '，').Replace('\n', '，');
                prompt = synth.SpeakAsync(TTSOutput);
                await Task.Delay(TTSOutput.Length * (-Settings.Instance.Sound.TTSRate + 25) * 1000 / 15 / 5 + 200);
            }
            else
            {

                await Task.Delay(ShowerOutput.Length * 1000 / 5 + 200);
            }
            if (Settings.Instance.Sound.IsOpenNotice && !Settings.Instance.Sound.IsPreventStopNotice)
            {
                player.Pause();
            }
            if (Settings.Instance.Sound.IsOpenTTS&&prompt!=null) synth.SpeakAsyncCancel(prompt);
            // 关闭所有弹窗
            foreach (var s in showers)
            {
                try { s.Close(); } catch { }
            }
        }
    }
}
