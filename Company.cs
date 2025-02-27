using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;


namespace ReferralApp129
{
    public class Company : INotifyPropertyChanged
    {
        private int _userId;
        private string _title;
        private ImageSource _imageSource;
        private string _description;
        private string _miles;
        private string _hours;
        private bool _isOpen;
        private bool _hasHours;
        private ObservableCollection<ReferralDeal> _referralDeals;
        private string _website;
        private string _reviewLink;
        private string _phoneNumber;
        private string _address;
        private string[] _hoursArray;
        private bool _isFavorite;

        public event PropertyChangedEventHandler PropertyChanged;
        public bool IsFavorite
        {
            get => _isFavorite;
            set
            {
                _isFavorite = value;
                NotifyPropertyChanged();
            }
        }


        public int UserId
        {
            get => _userId;
            set
            {
                _userId = value;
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

        public ImageSource ImageSource
        {
            get => _imageSource;
            set
            {
                _imageSource = value;
                NotifyPropertyChanged();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                NotifyPropertyChanged();
            }
        }

        public string Miles
        {
            get => _miles;
            set
            {
                _miles = value;
                NotifyPropertyChanged();
            }
        }

        public string Hours
        {
            get => _hours;
            set
            {
                _hours = value;
                NotifyPropertyChanged();
            }
        }

        public bool IsOpen
        {
            get => _isOpen;
            set
            {
                _isOpen = value;
                NotifyPropertyChanged();
            }
        }

        public bool HasHours
        {
            get => _hasHours;
            set
            {
                _hasHours = value;
                NotifyPropertyChanged();
            }
        }

        public ObservableCollection<ReferralDeal> ReferralDeals
        {
            get => _referralDeals;
            set
            {
                _referralDeals = value;
                NotifyPropertyChanged();
            }
        }

        public string Website
        {
            get => _website;
            set
            {
                _website = value;
                NotifyPropertyChanged();
            }
        }

        public string ReviewLink
        {
            get => _reviewLink;
            set
            {
                _reviewLink = value;
                NotifyPropertyChanged();
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                _phoneNumber = value;
                NotifyPropertyChanged();
            }
        }

        public string Address
        {
            get => _address;
            set
            {
                _address = value;
                NotifyPropertyChanged();
            }
        }

        public string[] HoursArray
        {
            get => _hoursArray;
            set
            {
                _hoursArray = value;
                NotifyPropertyChanged();
            }
        }

        public void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
