using DataModels.DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.IOModels
{
    public class AddGymStudioInputModel
    {
        public string GymName { get; set; } = string.Empty;
        public string GymContactNo { get; set; } = string.Empty;
        public string GymEmail { get; set; } = string.Empty;
        public string GymLogo { get; set; } = string.Empty;
        public string GymAddress { get; set; } = string.Empty;
        public int UserID { get; set; }
        public bool IsActive { get; set; }
    }
    public class UpdateGymStudioInputModel
    {
        public int GymID { get; set; }
        public string GymName { get; set; } = string.Empty;
        public string GymContactNo { get; set; } = string.Empty;
        public string GymEmail { get; set; } = string.Empty;
        public string GymLogo { get; set; } = string.Empty;
        public string GymAddress { get; set; } = string.Empty;
        public int UserID { get; set; }
        public bool IsActive { get; set; }
    }
    public class AddGymMemberInputModel
    {
        public int GymID { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserType UserType { get; set; }
        public int GymMembershipID { get; set; }
        public double PricePaid { get; set; }
        public DateTime MembershipStartDate { get; set; }
        public DateTime PricePaidDate { get; set; }
    }
    public class AddStaffMemberInputModel
    {
        public int AdminID { get; set; }
        public int GymID { get; set; }
        public string StaffFirstName { get; set; } = string.Empty;
        public string StaffLastName { get; set; } = string.Empty;
        public string StaffPhoneNumber { get; set; } = string.Empty;
        public string StaffEmail { get; set; } = string.Empty;
        public StaffType StaffType { get; set; }
        public string StaffPassword { get; set; } = string.Empty;
    }
    public class AddOrUpdateRolesInputModel
    {
        public int UserID { get; set; }
        public List<RolesInputModel> RolesInputModels { get; set; } = new List<RolesInputModel>();
    }
    public class RolesInputModel
    {
        public int StaffRoleID { get; set; }
        public ModuleLists ModuleList { get; set; }
        public ModuleAccessView ModuleAccesssView { get; set; }
    }
    public class UpdateStaffDetailsInputModel
    {
        public int AdminID { get; set; }
        public int StaffID { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public StaffType StaffType { get; set; }
    }
    public class FetchGymStudioListResponseModel
    {
        public int UserID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string GymName { get; set; } = string.Empty;
        public string GymContactNo { get; set; } = string.Empty;
        public string GymEmail { get; set; } = string.Empty;
        public string GymLogo { get; set; } = string.Empty;
        public string GymAddress { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int GymID { get; set; }
        public int SubscriptionID { get; set; }
        public double PricePaid { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime SubscriptionEndDate { get; set; }
        public string SubscriptionTitle { get; set; } = string.Empty;
    }
    public class FetchGymStudioDashboardInputModel
    {
        public int UserID { get; set; }
        public int GymID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DashboardDataEnum DashboardDataEnum { get; set; }
    }
    public class DashboardResponse
    {
        public List<MembershipSoldData> MembershipSold { get; set; } = new();
        public List<RevenueData> Revenue { get; set; } = new();
    }

    public class MembershipSoldData
    {
        public string MembershipType { get; set; } = string.Empty;
        public string Month { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class RevenueData
    {
        public string Label { get; set; } = string.Empty;
        public double Revenue { get; set; }
    }
}
