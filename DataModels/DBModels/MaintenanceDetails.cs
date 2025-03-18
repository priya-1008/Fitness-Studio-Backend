using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class MaintenanceDetails
    {
        public int MaintenanceID { get; set; }
        public string Description { get; set; }
        public double PaidPrice { get; set; }
        public int EquipmentID { get; set; }

    }
}
