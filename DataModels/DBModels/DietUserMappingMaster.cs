using System.ComponentModel.DataAnnotations;

namespace DataModels.DBModels
{
    public class DietUserMappingMaster : TableBase
    {
        [Key]
        public int DietUserMappingID { get; set; }
        public int UserID { get; set; }
        public int DietID { get; set; }
    }
}