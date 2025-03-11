using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
public class SubscriptionMaster : TableBase
    {
        [Key]
        public int SubscriptionID {  get; set; }
        public string SubscriptionTitle { get; set; } = string.Empty;
        public string SubscriptionDescription { get; set; } = string.Empty;
        public int Duration {  get; set; }
        public int MaximumStaffLimit {  get; set; }
        public double SubscriptionPrice {  get; set; }
    }
}
