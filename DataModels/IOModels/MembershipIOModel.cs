using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
}
