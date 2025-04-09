using DataModels.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddMaintenanceDetailsInputModel
    {
        public string Description { get; set; }
        public double PaidPrice { get; set; }
        public int EquipmentID { get; set; }
        public bool InUse { get; set; }
    }

    public class UpdateMaintenanceDetailsInputModel
    {
        public int MaintenanceID { get; set; }
        public string Description { get; set; }
        public double PaidPrice { get; set; }
        public int EquipmentID { get; set; }
    }
    public class MaintenanceHistoryResponseModel
    {
        public int EquipmentID { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public double EquipmentPrice { get; set; }
        public List<EquipmentMaintenanceMaster>Maintenancedata { get; set; }= new List<EquipmentMaintenanceMaster>();
    }
}
