using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class EquipmentDetailsMaster : TableBase
    {
        [Key]
        public int EquipmentID { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public string EquipmentImage { get; set; } = string.Empty;
        public double EquipmentPrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string TotalWarranty { get; set; } = string.Empty;
        public int GymID { get; set; }
        public bool IsInUse { get; set; }
    }
}
