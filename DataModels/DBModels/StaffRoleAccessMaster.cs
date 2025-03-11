using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.DBModels
{
    public class StaffRoleAccessMaster : TableBase
    {
        [Key]
        public int StaffRoleID { get; set; }
        public int UserID { get; set; }
        public ModuleLists ModuleLists { get; set; }
        public ModuleAccesssView ModuleAccesssView { get; set; }
    }
}
