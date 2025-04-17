using DataModels.DBModels;
using System.Security.Principal;

namespace DataModels.IOModels
{
    public class SignupInputModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class SignupResponseModel : UserMaster
    {
        public string Token { get; set; } = string.Empty;
    }
    public class AdminLoginResponseModel : UserMaster
    {
        public string Token { get; set; } = string.Empty;
        public GymStudioMaster GymDetails { get; set; } = new GymStudioMaster();
    }
    public class StaffLoginResponseModel : UserMaster
    {
        public string Token { get; set; } = string.Empty;
        public GymStudioMaster GymDetails { get; set; } = new GymStudioMaster();
        public List<StaffRoleAccessMaster> Roles { get; set; } = new List<StaffRoleAccessMaster>();
    }
    public class LoginInputModel
    {
        public string PhoneNo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class SendOTPInputModel
    {
        public string PhoneNo { get; set; } = string.Empty;
    }
    public class VerifyOTPInputModel
    {
        public int AuthOTPID { get; set; }
        public string OTP { get; set; } = string.Empty;
        public string PhoneNo { get; set; } = string.Empty;
    }
    public class ChangePasswordInputModel
    {
        public string PhoneNo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class AddGymStudioInputModelForSuperAdmin
    {
        public int AdminID { get; set; }
        public string PhoneNo { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int SubscriptionID { get; set; }
        public double PaidPrice { get; set; }
        public string GymName { get; set; } = string.Empty;
        public string GymContactNo { get; set; } = string.Empty;
        public string GymEmail { get; set; } = string.Empty;
        public string GymLogo { get; set; } = string.Empty;
        public string GymAddress { get; set; } = string.Empty;
        public DateTime SubscriptionStartDate { get; set; }

    }
    public class SuperAdminInputModel
    {
        public int UserID { get; set; }
        public DashboardDataEnum DashboardDataEnum { get; set; }
    }
}