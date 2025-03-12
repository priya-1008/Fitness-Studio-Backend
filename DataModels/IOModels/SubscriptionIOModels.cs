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
}