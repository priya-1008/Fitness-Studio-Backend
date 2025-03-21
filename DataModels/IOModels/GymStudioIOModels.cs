using DataModels.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddGymStudioInputModel
    {
        public string GymName { get; set; } = string.Empty;
        public string GymContactNo { get; set; } = string.Empty;
        public string GymEmail { get; set; } = string.Empty;
        public string GymLogo { get; set; } = string.Empty;
        public string GymAddress { get; set; } = string.Empty;
        public int UserID { get; set; }
        public bool IsActive { get; set; }
    }
    public class UpdateGymStudioInputModel
    {
        public int GymID { get; set; }
        public string GymName { get; set; } = string.Empty;
        public string GymContactNo { get; set; } = string.Empty;
        public string GymEmail { get; set; } = string.Empty;
        public string GymLogo { get; set; } = string.Empty;
        public string GymAddress { get; set; } = string.Empty;
        public int UserID { get; set; }
        public bool IsActive { get; set; }
    }
    public class AddGymMemberInputModel
    {
        public int GymID { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserType UserType { get; set; }
        public int GymMembershipID { get; set; }
        public double PricePaid { get; set; }
        public DateTime MembershipStartDate { get; set; }
        public DateTime MembershipEndDate { get; set; }
        public DateTime PricePaidDate { get; set; }
    }
}
