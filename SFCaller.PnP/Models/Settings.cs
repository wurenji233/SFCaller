using System;
using System.IO;
using System.Text.Json;

namespace SFCaller.PnP.Models
{
    public class Settings
    {
        private static readonly string ConfigFilePath = Path.Combine(
            Environment.CurrentDirectory, "PnP.cfg");

        public static SettingsModel Instance { get; } = new SettingsModel();

        public void Load()
        {
            string directory = Path.GetDirectoryName(ConfigFilePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(ConfigFilePath))
            {
                Save();
            }
            else
            {
                try
                {
                    string json = File.ReadAllText(ConfigFilePath);
                    var temp = JsonSerializer.Deserialize<SettingsModel>(json);
                    if (temp != null)
                        CopyProperties(temp, Instance);
                }
                catch
                {
                    // 读取失败时保留默认值
                }
            }

            SettingsBinder.Bind(Instance, Save);
        }

        public void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(ConfigFilePath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                string json = JsonSerializer.Serialize(Instance, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigFilePath, json);
            }
            catch
            {
                // 保存失败时忽略
            }
        }

        private void CopyProperties(SettingsModel source, SettingsModel target)
        {
            // General
            target.General.BreakDisable = source.General.BreakDisable;
            target.General.RandomRatePercent = source.General.RandomRatePercent;
            target.General.RandomType = source.General.RandomType;
            target.General.IsWriteBack = source.General.IsWriteBack;

            // Sound
            target.Sound.IsOpenNotice = source.Sound.IsOpenNotice;
            target.Sound.IsOpenTTS = source.Sound.IsOpenTTS;
            target.Sound.IsPreventStopNotice = source.Sound.IsPreventStopNotice;
            target.Sound.IsLoop = source.Sound.IsLoop;
            target.Sound.IsContinue = source.Sound.IsContinue;
            target.Sound.NoticeVolume = source.Sound.NoticeVolume;
            target.Sound.TTSRate = source.Sound.TTSRate;
            target.Sound.TTSVolume = source.Sound.TTSVolume;
            target.Sound.TTSGender = source.Sound.TTSGender;
            target.Sound.NoticeSound = source.Sound.NoticeSound;
            target.Position.X = source.Position.X;
            target.Position.Y = source.Position.Y;

        }
    }

    public static class SettingsBinder
    {
        public static void Bind(SettingsModel model, Action onChange)
        {
            model.General.PropertyChanged += (_, _) => onChange();
            model.Sound.PropertyChanged += (_, _) => onChange();
            model.Position.PropertyChanged += (_, _) => onChange();
        }
    }
}