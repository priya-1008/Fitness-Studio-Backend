using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class GymWorkoutDetailsMaster : TableBase
    {
        [Key]
        public int GymWorkoutDetailsID { get; set; }
        public int GymWorkoutID { get; set; }
        public string Weight { get; set; } = string.Empty;
        public string ExcerciseName { get; set; } = string.Empty;
        public string Reps { get; set; } = string.Empty;
        
    }
}