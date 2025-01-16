using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferralApp111
{
    public class UserSession
    {
        private static UserSession _instance;
        public static UserSession Instance => _instance ??= new UserSession();

        // Private constructor to enforce singleton pattern
        private UserSession() { }

        // Properties mapping to the Users table
        public int UserID { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string FullName { get; set; }
        public string UserType { get; set; } // 'Referrer' or 'Referrant'
        public byte[] ProfilePicture { get; set; }
        public int Level { get; set; }
        public DateTime JoinDate { get; set; }
        public string Address { get; set; }
        public string HoursOfOperation { get; set; }
        public string Description { get; set; }
        public string AdditionalInfo { get; set; }
        public DateTime? LastLoginDate { get; set; } // Nullable to handle null values
        public bool IsActive { get; set; } // Account status (active/inactive)
        public DateTime? EmailChangeDate { get; set; } // Nullable to handle null values
        public DateTime? PhoneNumberChangeDate { get; set; } // Nullable to handle null values
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
