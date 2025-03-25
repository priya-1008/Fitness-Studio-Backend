using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class GymWorkoutMappingMaster : TableBase
    {
        [Key]
        public int GymWorkoutMappingID { get; set; }
        public int GymWorkoutID { get; set; }
        public int UserID { get; set; }
    }
}