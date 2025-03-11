using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class SupportTypeMaster : TableBase
    {
        [Key]
        public int SupportTypeID { get; set; }
        public string SupportType { get; set; } = string.Empty;
    }
}
