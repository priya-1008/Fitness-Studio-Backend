using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataModels.DBModels;

namespace DataModels.IOModels
{
    public class AddMembershipInputModel
    {
        public int GymID { get; set; }
        public string MembershipTitle { get; set; } = string.Empty;
        public string MembershipDescription { get; set; } = string.Empty;
        public int Duration { get; set; }
        public double Price { get; set; }
    }
    public class UpdateMembershipInputModel
    {
        public int GymMembershipID { get; set; }
        public int GymID { get; set; }
        public string MembershipTitle { get; set; } = string.Empty;
        public string MembershipDescription { get; set; } = string.Empty;
        public int Duration { get; set; }
        public double Price { get; set; }
    }
    public class FetchMemberDetailsResponseModel
    {
        public int GymID { get; set; }
        public int GymMembershipID { get; set; }
        public int GymMembershipMappingID { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public double Price { get; set; }
    }
    public class PreviousMembershipResponseModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime MembershipStartDate { get; set; }
        public DateTime MembershipEndDate { get; set; }
        public int Duration { get; set; }
        public double Price { get; set; }
        //public List<UserMaster> userData { get; set; } = new List<UserMaster>();
    }
}
