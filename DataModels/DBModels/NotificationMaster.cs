using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class NotificationMaster : TableBase
    {
        [Key]
        public int NotificationID { get; set; }
        public int GymID { get; set; }
        public int UserID { get; set; }
        public bool IsAll { get; set; }
        public string NotificationTitle { get; set; } = string.Empty;
        public string NotificationDescription { get; set; } = string.Empty;
        public NotificationType NotificationType { get; set; }
        public NotificationSendType NotificationSendType { get; set; }
    }
}
