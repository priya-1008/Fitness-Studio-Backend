using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class DietDayMaster : TableBase
    {
        [Key]
        public int DietDayID { get; set; }
        public int DietID { get; set; }
        public WorkoutDay DietDays { get; set; }
    }
}