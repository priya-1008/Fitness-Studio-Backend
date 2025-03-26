using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class DietDetailsMaster : TableBase
    {
        [Key]
        public int DietDetailsID { get; set; }
        public int DietDayID { get; set; }
        public IntakeType IntakeType { get; set; }
        public string IntakeDetails { get; set; } = string.Empty;
    }
}