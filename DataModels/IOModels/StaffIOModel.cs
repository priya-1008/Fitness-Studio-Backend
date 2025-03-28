using DataModels.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddStaffInputModel
    {
        public int UserID { get; set; }
        public int GymID { get; set; }
        public StaffType StaffType { get; set; }

    }

    public class UpdateStaffInputModel
    {
        public int StaffID { get; set; }
        public int UserID { get; set; }
        public int GymID { get; set; }
        public StaffType StaffType { get; set; }

    }

    public class FetchStaffResponseModel
    {
        public int UserID { get; set; }
        public int StaffID { get; set; }
        public int GymID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public StaffType StaffType { get; set; }
    }
}
