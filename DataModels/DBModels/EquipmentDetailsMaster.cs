using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class EquipmentDetailsMaster
    {
        [Key]
        public int EquipmentID { get; set; }
        public string EquipmentName { get; set; }
        public string Image { get; set; }
        public double EquipmentPrice { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string TotalWarrenty { get; set; }
    }
}
