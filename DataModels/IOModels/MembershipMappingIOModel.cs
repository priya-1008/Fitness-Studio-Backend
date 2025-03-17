
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddMembershipMappingIOModel
    {
        public int GymMembershipID { get; set; }
        public int GymID { get; set; }
        public int UserID { get; set; }
        public double PricePaid { get; set; }
        public DateTime MembershipStartDate { get; set; }
        public DateTime MembershipEndDate { get; set; }
        public DateTime PricePaidDate { get; set; }
    }

    public class UpdateMembershipMappingIOModel
    {
        public int GymMembershipMappingID { get; set; }
        public int GymMembershipID { get; set; }
        public int GymID { get; set; }
        public int UserID { get; set; }
        public double PricePaid { get; set; }
        public DateTime MembershipStartDate { get; set; }
        public DateTime MembershipEndDate { get; set; }
        public DateTime PricePaidDate { get; set; }
    }
}
