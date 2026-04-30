using SFCaller.PnP.Models;
using System.ComponentModel;

namespace SFCaller.PnP.ViewModel.Pages
{
    internal class RandomPageViewModel : INotifyPropertyChanged
    {
        private int _randomType;
        private int _randomRatePercent;
        private bool _iswriteback;
        public int RandomType
        {
            get => _randomType;
            set
            {
                if (_randomType != value)
                {
                    _randomType = value;
                    SaveSettings();
                    OnPropertyChanged(nameof(RandomType));
                }
            }
        }

        public int RandomRatePercent
        {
            get => _randomRatePercent;
            set
            {
                if (_randomRatePercent != value)
                {
                    _randomRatePercent = value;
                    SaveSettings();
                    OnPropertyChanged(nameof(RandomRatePercent));
                }
            }
        }

        public bool IsWriteBack
        {
            get => _iswriteback;
            set
            {
                if (_iswriteback != value)
                {
                    _iswriteback = value;
                    SaveSettings();
                    OnPropertyChanged(nameof(IsWriteBack));
                }
            }
        }

        public void SaveSettings()
        {
            Settings.Instance.General.RandomType = RandomType;
            Settings.Instance.General.RandomRatePercent = RandomRatePercent;
            Settings.Instance.General.IsWriteBack = IsWriteBack;
        }

        public RandomPageViewModel()
        {
            _randomType = Settings.Instance.General.RandomType;
            _randomRatePercent = Settings.Instance.General.RandomRatePercent;
            _iswriteback = Settings.Instance.General.IsWriteBack;
            RandomType = Settings.Instance.General.RandomType;
            RandomRatePercent = Settings.Instance.General.RandomRatePercent;
            IsWriteBack = Settings.Instance.General.IsWriteBack;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}