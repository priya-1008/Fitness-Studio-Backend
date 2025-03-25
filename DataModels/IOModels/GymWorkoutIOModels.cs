using DataModels.DBModels;

namespace DataModels.IOModels
{
    public class AddGymWorkoutTypeInputModel
    {
        public int UserID { get; set; }
        public int GymID { get; set; }
        public string GymWorkoutType { get; set; } = string.Empty;
    }
    public class UpdateGymWorkoutTypeInputModel
    {
        public int UserID { get; set; }
        public int GymWorkoutTypeID { get; set; }
        public string GymWorkoutType { get; set; } = string.Empty;
    }
    public class AddNewGymWorkoutInputModel
    {
        public int AdminID { get; set; }
        public int GymID { get; set; }
        public int GymWorkoutTypeID { get; set; }
        public WorkoutDay WorkoutDay { get; set; }
    }
    public class UpdateGymWorkoutInputModel
    {
        public int GymWorkoutID { get; set; }
        public int AdminID { get; set; }
        public int GymID { get; set; }
        public int GymWorkoutTypeID { get; set; }
        public WorkoutDay WorkoutDay { get; set; }
    }
    public class AddWorkoutDetailsInputModel
    {
        public int UserID { get; set; }
        public int GymWorkoutID { get; set; }
        public string Weight { get; set; } = string.Empty;
        public string ExcerciseName { get; set; } = string.Empty;
        public string Reps { get; set; } = string.Empty;
    }
    public class UpdateWorkoutDetailsInputModel
    {
        public int UserID { get; set; }
        public int GymWorkoutDetailsID { get; set; }
        public int GymWorkoutID { get; set; }
        public string Weight { get; set; } = string.Empty;
        public string ExcerciseName { get; set; } = string.Empty;
        public string Reps { get; set; } = string.Empty;
    }
    public class AssignWorkoutToUserInputModel
    {
        public int UserID { get; set; }
        public int AdminID { get; set; }
        public List<int> GymWorkoutIDs { get; set; } = new List<int>();
    }

}