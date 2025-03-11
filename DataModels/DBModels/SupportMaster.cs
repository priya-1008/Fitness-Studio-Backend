using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class SupportMaster : TableBase
    {
        [Key]
        public int SupportID { get; set; }
        public int SupportTypeID { get; set; }
        public int GymID { get; set; }  
        public int UserID {  get; set; }
        public string SupportTitle { get; set; } = string.Empty;
        public string SupportDescription { get; set; } = string.Empty;
        public string SupportAttachment {  get; set; } = string.Empty;
        public SupportStatus SupportStatus { get; set; }
        public SupportAttachmentType SupportAttachmentType { get; set; }
    }
}
