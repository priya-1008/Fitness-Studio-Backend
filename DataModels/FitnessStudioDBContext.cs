using DataModels.DBModels;
using Microsoft.EntityFrameworkCore;

namespace DataModels
{
    public class FitnessStudioDBContext(DbContextOptions<FitnessStudioDBContext> options) : DbContext(options)
    {
        public DbSet<AuthOTPMaster> AuthOTPMasters { get; set; }
        public DbSet<DietDayMaster> DietDayMasters { get; set; }
        public DbSet<DietDetailsMaster> DietDetailsMasters { get; set; }
        public DbSet<DietMaster> DietMasters { get; set; }
        public DbSet<DietUserMappingMaster> DietUserMappingMasters { get; set; }
        public DbSet<GymAccessMaster> GymAccessMasters { get; set; }
        public DbSet<GymAttendanceMaster> GymAttendanceMasters { get; set; }
        public DbSet<GymMembershipMappingMaster> GymMembershipMappingMasters { get; set; }
        public DbSet<GymMemberShipMaster> GymMemberShipMasters { get; set; }
        public DbSet<GymStudioMaster> GymStudioMasters { get; set; }
        public DbSet<GymSubscriptionMaster> GymSubscriptionMasters { get; set; }
        public DbSet<GymWorkoutDetailsMaster> GymWorkoutDetailsMasters { get; set; }
        public DbSet<GymWorkoutMappingMaster> GymWorkoutMappingMasters { get; set; }
        public DbSet<GymWorkoutMaster> GymWorkoutMasters { get; set; }
        public DbSet<GymWorkoutTypeMaster> GymWorkoutTypeMasters { get; set; }
        public DbSet<NotificationMaster> NotificationMasters { get; set; }
        public DbSet<StaffMaster> StaffMasters { get; set; }
        public DbSet<StaffRoleAccessMaster> StaffRoleAccessMasters { get; set; }
        public DbSet<SubscriptionMaster> SubscriptionMasters { get; set; }
        public DbSet<SupportMaster> SupportMasters { get; set; }
        public DbSet<SupportTypeMaster> SupportTypeMasters { get; set; }
        public DbSet<UserMaster> UserMasters { get; set; }
        public DbSet<EquipmentDetailsMaster> EquipmentDetailsMasters { get; set; }
        public DbSet<EquipmentMaintenanceMaster> MaintenanceMasters { get; set; }
    }
}
