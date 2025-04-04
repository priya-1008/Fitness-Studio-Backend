using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataModels.DBModels;

namespace DataModels.IOModels
{
    public class AddAttendanceInputModel
    {
        public int GymAttendanceID { get; set; }
        public int GymID { get; set; }
        public int UserID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; } = false;
        public int AdminID { get; set; }
    }
    public class AttendanceByDateResponseModel : GymAttendanceMaster
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
