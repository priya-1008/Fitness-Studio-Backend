using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class GymAccessMaster : TableBase
    {
        [Key]
        public int GymAccessID { get; set; }
        public int GymID { get; set; }
        public string ModuleLists { get; set; } = string.Empty;
    }
}
