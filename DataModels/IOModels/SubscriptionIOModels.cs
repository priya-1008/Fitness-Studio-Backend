namespace DataModels.IOModels
{
    public class AddSubscriptionInputModel
    {
        public int UserID { get; set; }
        public string SubscriptionTitle { get; set; } = string.Empty;
        public string SubscriptionDescription { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int MaximumStaffLimit { get; set; }
        public double SubscriptionPrice { get; set; }
    }
    public class UpdateSubscriptionInputModel
    {
        public int UserID { get; set; }
        public int SubscriptionID { get; set; }
        public string SubscriptionTitle { get; set; } = string.Empty;
        public string SubscriptionDescription { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int MaximumStaffLimit { get; set; }
        public double SubscriptionPrice { get; set; }
    }
    public class FetchGymDataResponseModel
    {
        public int MemberCount { get; set; }
        public int StaffCount { get; set; }
        public double TotalRevenue { get; set; }
        public List<FetchDataList> FetchData { get; set; } = new List<FetchDataList>();
    }
    public class FetchDataList
    {
        public int UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserPhoneNo { get; set; } = string.Empty;
    }
}