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
}
