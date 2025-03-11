using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class GymAttendanceMaster : TableBase
    {
        [Key]
        public int GymAttendanceID {  get; set; }
        public int GymID { get; set; }
        public int UserID {  get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent {  get; set; }
    }
}
