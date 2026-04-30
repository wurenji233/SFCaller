using Newtonsoft.Json.Linq;
using static System.Guid;
using System.ComponentModel;

namespace SFCaller.PnP.Models
{
    public class SettingsModel
    {
        public GeneralSetting General { get; set; } = new GeneralSetting();

        public SoundSetting Sound { get; set; } = new SoundSetting();


        public PositionSetting Position { get; set; } = new PositionSetting();
    }

    public class GeneralSetting : INotifyPropertyChanged
    {
        public GeneralSetting()
        {
            _breakdisable = false;
            _creditRatePercent = 60;
            _randomType = 1;
            _isWriteBack = true;
        }


        private bool _breakdisable;
        public bool BreakDisable
        {
            get => _breakdisable;
            set { if (_breakdisable != value) { _breakdisable = value; OnPropertyChanged(nameof(BreakDisable)); } }
        }

        private int _creditRatePercent;
        public int RandomRatePercent
        {
            get => _creditRatePercent;
            set { if (_creditRatePercent != value) { _creditRatePercent = value; OnPropertyChanged(nameof(RandomRatePercent)); } }
        }

        private int _randomType;
        public int RandomType
        {
            get => _randomType;
            set { if (_randomType != value) { _randomType = value; OnPropertyChanged(nameof(RandomType)); } }
        }

        private bool _isWriteBack;
        public bool IsWriteBack
        {
            get => _isWriteBack;
            set { if (_isWriteBack != value) { _isWriteBack = value; OnPropertyChanged(nameof(IsWriteBack)); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }



    public class SoundSetting : INotifyPropertyChanged
    {
        public SoundSetting()
        {
            _isOpenNotice = true;
            _isOpenTTS = true;
            _isPreventStopNotice = false;
            _isLoop = false;
            _isContinue = false;
            _noticeVolume = 50;
            _ttsRate = 0;
            _ttsVolume = 100;
            _ttsGender = 1;
            _noticeSound = "Hometown.wav";
        }

        private bool _isOpenNotice;
        private bool _isOpenTTS;
        private bool _isPreventStopNotice;
        private bool _isLoop;
        private bool _isContinue;
        private int _noticeVolume;
        private int _ttsRate;
        private int _ttsVolume;
        private int _ttsGender;
        private string _noticeSound;
        public bool IsOpenNotice
        {
            get => _isOpenNotice;
            set { if (_isOpenNotice != value) { _isOpenNotice = value; OnPropertyChanged(nameof(IsOpenNotice)); } }
        }
        public bool IsOpenTTS
        {
            get => _isOpenTTS;
            set { if (_isOpenTTS != value) { _isOpenTTS = value; OnPropertyChanged(nameof(IsOpenTTS)); } }
        }
        public bool IsPreventStopNotice
        {
            get => _isPreventStopNotice;
            set { if (_isPreventStopNotice != value) { _isPreventStopNotice = value; OnPropertyChanged(nameof(IsPreventStopNotice)); } }
        }
        public bool IsLoop
        {
            get => _isLoop;
            set { if (_isLoop != value) { _isLoop = value; OnPropertyChanged(nameof(IsLoop)); } }
        }
        public bool IsContinue
        {
            get => _isContinue;
            set { if (_isContinue != value) { _isContinue = value; OnPropertyChanged(nameof(IsContinue)); } }
        }
        public int NoticeVolume
        {
            get => _noticeVolume;
            set { if (_noticeVolume != value) { _noticeVolume = value; OnPropertyChanged(nameof(NoticeVolume)); } }
        }
        public int TTSRate
        {
            get => _ttsRate;
            set { if (_ttsRate != value) { _ttsRate = value; OnPropertyChanged(nameof(TTSRate)); } }
        }
        public int TTSVolume
        {
            get => _ttsVolume;
            set { if (_ttsVolume != value) { _ttsVolume = value; OnPropertyChanged(nameof(TTSVolume)); } }
        }
        public int TTSGender
        {
            get => _ttsGender;
            set { if (_ttsGender != value) { _ttsGender = value; OnPropertyChanged(nameof(TTSGender)); } }
        }
        public string NoticeSound
        {
            get => _noticeSound;
            set { if (_noticeSound != value) { _noticeSound = value; OnPropertyChanged(nameof(NoticeSound)); } }
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class PositionSetting : INotifyPropertyChanged
    {
        public PositionSetting()
        {
            _x = 200.0;
            _y = 200.0;
        }

        private double _x;
        public double X
        {
            get => _x;
            set { if (_x != value) { _x = value; OnPropertyChanged(nameof(X)); } }
        }

        private double _y;
        public double Y
        {
            get => _y;
            set { if (_y != value) { _y = value; OnPropertyChanged(nameof(Y)); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}