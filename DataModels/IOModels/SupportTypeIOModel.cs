using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddSupportTypeInputModel
    {
        public string SupportType { get; set; } = string.Empty;
    }

    public class UpdateSupportTypeInputModel
    {
        public int SupportTypeID { get; set; }
        public string SupportType { get; set; } = string.Empty;
    }

}
