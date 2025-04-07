using DataModels.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddNotificationInputModel
    {
        public int GymID { get; set; }
        public int UserID { get; set; }
        public bool IsAll { get; set; }
        public string NotificationTitle { get; set; } = string.Empty;
        public string NotificationDescription { get; set; } = string.Empty;
        public NotificationType NotificationType { get; set; }
        public NotificationSendType NotificationSendType { get; set; }
    }
    public class FetchNotificationResponseModel
    {
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public int GymID { get; set; }
        public UserType userType { get; set; }
    }
}
