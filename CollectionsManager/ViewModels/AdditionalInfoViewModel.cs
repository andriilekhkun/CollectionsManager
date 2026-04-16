using CollectionsManager.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsManager.ViewModels
{
    public class AdditionalInfoViewModel : ObservableObject
    {
        private AdditionalInfo _additionalInfo;

        public List<string> Options
        {
            get => _additionalInfo.Options;
            set
            {
                if (_additionalInfo.Options != value)
                {
                    _additionalInfo.Options = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _additionalInfo.Name;
            set
            {
                if(_additionalInfo.Name != value)
                {
                    _additionalInfo.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DataType
        {
            get => _additionalInfo.DataType;
            set
            {
                if (_additionalInfo.DataType != value)
                {
                    _additionalInfo.DataType = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Value
        {
            get => _additionalInfo.Value;
            set
            {
                if (_additionalInfo.Value != value)
                {
                    _additionalInfo.Value = value;
                    OnPropertyChanged();
                }
            }
        }

        public AdditionalInfoViewModel(AdditionalInfo additionalInfo)
        {
            _additionalInfo = additionalInfo;
        }
    }
}
