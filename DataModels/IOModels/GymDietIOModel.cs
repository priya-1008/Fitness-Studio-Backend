using System.Diagnostics;
using DataModels.DBModels;

namespace DataModels.IOModels
{
    public class AddNewDietInputModel
    {
        public int UserID { get; set; }
        public int GymID { get; set; }
        public string DietName { get; set; } = string.Empty;
        public string DietImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
    public class UpdateDietInputModel
    {
        public int UserID { get; set; }
        public int DietID { get; set; }
        public int GymID { get; set; }
        public string DietName { get; set; } = string.Empty;
        public string DietImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
    public class AddDietIntakeInputModel
    {
        public int DietDayID { get; set; }
        public int UserID { get; set; }
        public List<Dietsintake> Dietsintakes { get; set; } = new List<Dietsintake>();
    }
    public class Dietsintake
    {
        public IntakeType IntakeType { get; set; }
        public string IntakeDetails { get; set; } = string.Empty;
    }
    public class UpdateDietIntake
    {
        public int UserID { get; set; }
        public int DietDetailsID { get; set; }
        public string IntakeDetails { get; set; } = string.Empty;
    }
    public class AssignDietToUserInputModel
    {
        public int UserID { get; set; }
        public int AdminID { get; set; }
        public int DietID { get; set; }
    }
    public class UserAssignedDietResponseModel
    {
        public int UserID { get; set; }
        public int DietID { get; set; }
        public string DietName { get; set; } = string.Empty;
        public string DietImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DietDayID { get; set; }
        public WorkoutDay DietDays { get; set; }
        public List<DietDetailsMaster> DietDetails { get; set; } = new List<DietDetailsMaster>();
    }
}