using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class GymWorkoutMaster : TableBase
    {
        [Key]
        public int GymWorkoutID { get; set; }
        public int GymID { get; set; }
        public int GymWorkoutTypeID { get; set; }
        public WorkoutDay WorkoutDay { get; set; }
    }
}