using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferralApp128
{
    public class ReferralDeal : INotifyPropertyChanged
    {
        private int _dealID;
        private string _title;
        private string _subtitle;
        private string _dollarAmount;
        private string _expirationDate;

        public event PropertyChangedEventHandler PropertyChanged;

        public int DealID
        {
            get => _dealID;
            set
            {
                _dealID = value;
                NotifyPropertyChanged();
            }
        }

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                NotifyPropertyChanged();
            }
        }

        public string Subtitle
        {
            get => _subtitle;
            set
            {
                _subtitle = value;
                NotifyPropertyChanged();
            }
        }

        public string DollarAmount
        {
            get => _dollarAmount;
            set
            {
                _dollarAmount = value;
                NotifyPropertyChanged();
            }
        }

        public string ExpirationDate
        {
            get => _expirationDate;
            set
            {
                _expirationDate = value;
                NotifyPropertyChanged();
            }
        }

        private void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
