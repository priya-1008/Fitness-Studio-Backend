using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class GymSubscriptionMaster : TableBase
    {
        [Key]
        public int GymSubscriptionID {  get; set; }
        public int GymID { get; set; }
        public int SubscriptionID {  get; set; }
        public double PricePaid {  get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime SubscriptionEndDate { get; set; }
    }
}
