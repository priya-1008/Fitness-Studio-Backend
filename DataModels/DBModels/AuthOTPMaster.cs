using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class AuthOTPMaster : TableBase
    {
        [Key]
        public int AuthOTPID { get; set; }
        public string PhoneNo { get; set; } = string.Empty;
        public string OTP { get; set; } = string.Empty;
        public bool IsUsed { get; set; }
        public DateTime IsValidTill { get; set; }
    }
}