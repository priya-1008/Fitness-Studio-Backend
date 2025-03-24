using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text;

namespace DataModels.DBModels
{
    public class EquipmentMaintenanceMaster : TableBase
    {
        [Key]
        public int MaintenanceID { get; set; }
        public string Description { get; set; } = string.Empty;
        public double PaidPrice { get; set; }
        public int EquipmentID { get; set; }
    }

}