namespace DataModels.DBModels
{
    public enum FileType
    {
        GymLogo, EquipmentImage, DietThumbnail, SupportAttachment
    }
    public enum UserType
    {
        SuperAdmin, GymAdmin, GymStaff, Member
    }
    public enum SupportStatus
    {
        Pending, Inprogress, Resolved
    }
        public enum SupportAttachmentType
        {
            Image, Video
        }
    public enum NotificationType
    {
        Staff, Member
    }
    public enum NotificationSendType
    {
        InApp, Whatsapp
    }
    public enum ModuleLists
    {
        Dashboard, Membership, Member, Staff, Attendance
    }
    public enum ModuleAccessView
    {
        View, ViewAndAdd, ViewAddUpdate, ViewAddUpdateDelete
    }
    public enum TransactionType
    {
        Cheque, UPI, Cash
    }
    public enum StaffType
    {
        Trainer, Receptionist, Cleaner
    }
    public enum WorkoutDay
    {
        Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday
    }
    public enum IntakeType
    {
        Breakfast, Lunch, Snacks, Dinner
    }
}
