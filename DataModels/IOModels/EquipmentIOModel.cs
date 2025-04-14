using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddEquipmentIOInputModel
    {
        public string EquipmentName { get; set; } = string.Empty;
        public string EquipmentImage { get; set; } = string.Empty;
        public double EquipmentPrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string TotalWarranty { get; set; } = string.Empty;
        public int GymID { get; set; }
        public bool IsInUse { get; set; }
    }

    public class UpdateEquipmentIOInputModel
    {
        public int EquipmentID { get; set; }
        public int GymID { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public string EquipmentImage { get; set; } = string.Empty;
        public double EquipmentPrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string TotalWarranty { get; set; } = string.Empty;
        public bool IsInUse { get; set; }
    }
    public class ChangeEquipmentStatusInputModel
    {
        public int EquipmentID { get; set; }
        public int UserID { get; set; }
        public bool IsInUse { get; set; }
    }
}
