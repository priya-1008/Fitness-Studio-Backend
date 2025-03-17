using DataModels.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddStaffRoleAccessInputModel
    {
        public int UserID { get; set; }
        public ModuleLists ModuleLists { get; set; }
        public ModuleAccesssView ModuleAccesssView { get; set; }
    }
    public class UpdateStaffRoleAccessInputModel
    {
        public int StaffRoleID { get; set; }
        public int UserID { get; set; }
        public ModuleLists ModuleLists { get; set; }
        public ModuleAccesssView ModuleAccesssView { get; set; }
    }
}
