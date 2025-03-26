using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class DietMaster : TableBase
    {
        [Key]
        public int DietID { get; set; }
        public int GymID { get; set; }
        public string DietName { get; set; } = string.Empty;
        public string DietImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}