using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class StaffMaster : TableBase
    {
        [Key]
        public int StaffID { get; set; }
        public int UserID { get; set; }
        public int GymID { get; set; }
        public string StaffType { get; set; } = string.Empty;
    }
}
