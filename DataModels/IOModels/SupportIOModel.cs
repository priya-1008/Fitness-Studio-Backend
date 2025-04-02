using DataModels.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddSupportInputModel
    {
        public int SupportTypeID { get; set; }
        public int GymID { get; set; }
        public int UserID { get; set; }
        public string SupportTitle { get; set; } = string.Empty;
        public string SupportDescription { get; set; } = string.Empty;
        public string SupportAttachment { get; set; } = string.Empty;
        public SupportStatus SupportStatus { get; set; }
        public SupportAttachmentType SupportAttachmentType { get; set; }
    }
    public class UpdateSupportInputModel
    {
        public int SupportID { get; set; }
        public int SupportTypeID { get; set; }
        public int GymID { get; set; }
        public int UserID { get; set; }
        public string SupportTitle { get; set; } = string.Empty;
        public string SupportDescription { get; set; } = string.Empty;
        public string SupportAttachment { get; set; } = string.Empty;
        public SupportStatus SupportStatus { get; set; }
        public SupportAttachmentType SupportAttachmentType { get; set; }
    }
    public class FetchSupportResponseModel
    {
        public int SupportID { get; set; }
        public int SupportTypeID { get; set; }
        public string SupportType { get; set; } = string.Empty;
        public int UserID { get; set; }
        public int GymID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string SupportTitle { get; set; } = string.Empty;
        public string SupportDescription { get; set; } = string.Empty;
        public string SupportAttachment { get; set; } = string.Empty;
        public SupportAttachmentType SupportAttachmentType { get; set; }
        public SupportStatus SupportStatus { get; set; }
        public DateTime SupportDate { get; set; }
    }
}
