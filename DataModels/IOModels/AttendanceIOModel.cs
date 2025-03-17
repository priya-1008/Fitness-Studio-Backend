using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddAttendanceInputModel
    {
        public int GymID { get; set; }
        public int UserID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
    }

    public class UpdateAttendanceInputModel
    {
        public int GymAttendanceID { get; set; }
        public int GymID { get; set; }
        public int UserID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
    }
}
