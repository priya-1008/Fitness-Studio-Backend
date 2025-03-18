using DataModels.DBModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels
{
    public class FitnessStudioDBContext : DbContext
    {
        public FitnessStudioDBContext(DbContextOptions<FitnessStudioDBContext> options) : base(options) { }
        public DbSet<AuthOTPMaster> AuthOTPMasters { get; set; }
        public DbSet<GymAccessMaster> GymAccessMasters { get; set; }
        public DbSet<GymAttendanceMaster> GymAttendanceMasters { get; set; }
        public DbSet<GymMembershipMappingMaster> GymMembershipMappingMasters { get; set; }
        public DbSet<GymMemberShipMaster> GymMemberShipMasters { get; set; }
        public DbSet<GymStudioMaster> GymStudioMasters { get; set; }
        public DbSet<GymSubscriptionMaster> GymSubscriptionMasters { get; set; }
        public DbSet<NotificationMaster> NotificationMasters { get; set; }
        public DbSet<StaffMaster> StaffMasters { get; set; }
        public DbSet<StaffRoleAccessMaster> StaffRoleAccessMasters { get; set; }
        public DbSet<SubscriptionMaster> SubscriptionMasters { get; set; }
        public DbSet<SupportMaster> SupportMasters { get; set; }
        public DbSet<SupportTypeMaster> SupportTypeMasters { get; set; }
        public DbSet<UserMaster> UserMasters { get; set; }
        public DbSet<EquipmentDetailsMaster> equipmentDetailsMasters { get; set; }
        public DbSet<Maintenance> maintenances { get; set; }
    }
}
