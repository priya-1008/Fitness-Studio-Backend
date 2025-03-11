namespace DataModels.DBModels
{
    public enum FileType
    {
        SupportAttachment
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
        Dashboard, Membership, Member, Staff, Attendance,
    }
    public enum ModuleAccesssView
    {
        View, ViewAndAdd, ViewAddUpdate, ViewAddUpdateDelete
    }
    public enum TranscationType
    {
        Cheaque, UPI, Cash
    }
}
