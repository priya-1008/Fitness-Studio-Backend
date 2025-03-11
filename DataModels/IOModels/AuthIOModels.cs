using DataModels.DBModels;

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
}