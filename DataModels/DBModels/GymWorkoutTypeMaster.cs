using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class GymWorkoutTypeMaster : TableBase
    {
        [Key]
        public int GymWorkoutTypeID { get; set; }
        public int GymID { get; set; }
        public string GymWorkoutType { get; set; } = string.Empty;
    }
}