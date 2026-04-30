using SFCaller.PnP.Models;
using SFCaller.PnP.Views.Windows;
using System.ComponentModel;

namespace SFCaller.PnP.ViewModel.Pages
{
    internal class SoundPageViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string? propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private bool _isopennotice;
        private bool _isopentts;
        private bool _isstopnotice;
        private bool _iscontinue;
        private bool _isloop;
        private int _noticevolume;
        private int _ttsrate;
        private int _ttsvolume;
        public bool IsOpenNotice
        {
            get => _isopennotice;
            set
            {
                if (_isopennotice != value)
                {
                    _isopennotice = value;
                    OnPropertyChanged(nameof(IsOpenNotice));
                    SaveSettings();
                }
            }
        }
        public bool IsPreventStopNotice
        {
            get => _isstopnotice;
            set
            {
                if (_isstopnotice == value) return;
                _isstopnotice = value;
                OnPropertyChanged(nameof(IsPreventStopNotice));
                if (_isstopnotice)
                {
                    IsLoop = false;
                }
                SaveSettings();
            }
        }

        public bool IsContinue
        {
            get => _iscontinue;
            set
            {
                if (_iscontinue == value) return;
                _iscontinue = value;
                OnPropertyChanged(nameof(IsContinue));
                SaveSettings();
            }
        }

        public bool IsLoop
        {
            get => _isloop;
            set
            {
                if (_isloop == value) return;
                _isloop = value;
                OnPropertyChanged(nameof(IsLoop));
                if (_isloop)
                {
                    IsPreventStopNotice = false;
                }
                SaveSettings();
            }
        }
        public int NoticeVolume
        {
            get => _noticevolume;
            set
            {
                if (_noticevolume != value)
                {
                    _noticevolume = value;
                    OnPropertyChanged(nameof(NoticeVolume));
                    SaveSettings();
                }
            }
        }
        public bool IsOpenTTS
            {
            get => _isopentts;
            set
            {
                if (_isopentts != value)
                {
                    _isopentts = value;
                    OnPropertyChanged(nameof(IsOpenTTS));
                    SaveSettings();
                }
            }
        }
        public int TTSRate
        {
            get => _ttsrate;
            set
            {
                if (_ttsrate != value)
                {
                    _ttsrate = value;
                    OnPropertyChanged(nameof(TTSRate));
                    SaveSettings();
                }
            }
        }
        public int TTSVolume
        {
            get => _ttsvolume;
            set
            {
                if (_ttsvolume != value)
                {
                    _ttsvolume = value;
                    OnPropertyChanged(nameof(TTSVolume));
                    SaveSettings();
                }
            }
        }
        public void SaveSettings()
        {
            Settings.Instance.Sound.IsOpenNotice = IsOpenNotice;
            Settings.Instance.Sound.IsPreventStopNotice = IsPreventStopNotice;
            Settings.Instance.Sound.IsContinue = IsContinue;
            Settings.Instance.Sound.IsLoop = IsLoop;
            Settings.Instance.Sound.NoticeVolume = NoticeVolume;
            Settings.Instance.Sound.IsOpenTTS = IsOpenTTS;
            Settings.Instance.Sound.TTSRate = TTSRate;
            Settings.Instance.Sound.TTSVolume = TTSVolume;

        }
        public SoundPageViewModel()
        {
            _isopennotice = Settings.Instance.Sound.IsOpenNotice;
            _isstopnotice = Settings.Instance.Sound.IsPreventStopNotice;
            _iscontinue = Settings.Instance.Sound.IsContinue;
            _isloop = Settings.Instance.Sound.IsLoop;
            _noticevolume = Settings.Instance.Sound.NoticeVolume;
            _isopentts = Settings.Instance.Sound.IsOpenTTS;
            _ttsrate = Settings.Instance.Sound.TTSRate;
            _ttsvolume = Settings.Instance.Sound.TTSVolume;


            // 使用属性以确保 UI 接收通知并同步互斥逻辑
            IsOpenNotice = Settings.Instance.Sound.IsOpenNotice;
            IsPreventStopNotice = Settings.Instance.Sound.IsPreventStopNotice;
            IsContinue = Settings.Instance.Sound.IsContinue;
            IsLoop = Settings.Instance.Sound.IsLoop;
            IsOpenTTS = Settings.Instance.Sound.IsOpenTTS;
            NoticeVolume = Settings.Instance.Sound.NoticeVolume;
            TTSRate = Settings.Instance.Sound.TTSRate;
            TTSVolume = Settings.Instance.Sound.TTSVolume;
        }
    }
}
