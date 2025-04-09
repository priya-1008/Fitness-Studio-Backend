using System.Net.WebSockets;
using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using FitnessStudioBackend.CodeHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace FitnessStudioBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class GymDietController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;
        public GymDietController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpPost("AddNewDiet")]
        public async Task<ResponseModel> AddNewDiet(AddNewDietInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (user)
                {
                    var gym = await _context.GymStudioMasters.FirstOrDefaultAsync(x => x.GymID == InputModel.GymID);
                    if (gym != null)
                    {
                        var date = DateTime.Now;
                        var image = await Common.UploadMediaWithName(InputModel.DietImage, FileType.DietThumbnail, gym.GymName.Trim());
                        var newdiet = new DietMaster()
                        {
                            DietImage = image,
                            Description = InputModel.Description,
                            DietName = InputModel.DietImage,
                            GymID = InputModel.GymID,
                            CreatedAt = date,
                            CreatedBy = InputModel.UserID
                        };

                        await _context.DietMasters.AddAsync(newdiet);
                        await _context.SaveChangesAsync();

                        var today = WorkoutDay.Sunday;

                        for (int i = 0; i < 7; i++)
                        {
                            var gymdays = new DietDayMaster()
                            {
                                DietID = newdiet.DietID,
                                DietDays = today,
                                CreatedAt = date,
                                CreatedBy = InputModel.UserID,
                            };

                            await _context.DietDayMasters.AddAsync(gymdays);
                            await _context.SaveChangesAsync();
                            today = (WorkoutDay)i + 1;
                        }

                        res.Data = new object();
                        res.Status = true;
                        res.Message = "Diet Added Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid Gym ID";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Admin ID";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Adding New Diet.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("GetAllDiets")]
        public async Task<ResponseModel> GetAllDiets(int GymID)
        {
            var res = new ResponseModel();
            try
            {
                var diets = await _context.DietMasters.Where(x => x.GymID == GymID).ToListAsync();
                if (diets.Count != 0)
                {
                    res.Data = diets;
                    res.Status = true;
                    res.Message = "Diets Fetched Successfully";
                }
                else
                {
                    res.Data = diets;
                    res.Status = false;
                    res.Message = "Diets not added";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while fetching all diet details.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("DeleteDiet")]
        public async Task<ResponseModel> DeleteDiet(int DietID)
        {
            var res = new ResponseModel();
            try
            {
                var diet = await _context.DietMasters.FirstOrDefaultAsync(x => x.DietID == DietID);
                if (diet != null)
                {
                    _context.DietMasters.Remove(diet);
                    await _context.SaveChangesAsync();

                    res.Data = new object();
                    res.Status = true;
                    res.Message = "Diet Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Diet Selected";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while deleting diet.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("UpdateDiet")]
        public async Task<ResponseModel> UpdateDiet(UpdateDietInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.DietMasters.AnyAsync(x => x.DietID == InputModel.DietID);
                if (user)
                {
                    var gym = await _context.GymStudioMasters.FirstOrDefaultAsync(x => x.GymID == InputModel.GymID);
                    if (gym != null)
                    {
                        var diet = await _context.DietMasters.FirstOrDefaultAsync(x => x.DietID == InputModel.DietID);
                        if (diet != null)
                        {
                            if (InputModel.DietImage != "" && !InputModel.DietImage.StartsWith("https://"))
                            {
                                diet.DietImage = await Common.UploadMediaWithName(InputModel.DietImage, FileType.DietThumbnail, gym.GymName.Trim());
                            }
                            diet.Description = InputModel.Description;
                            diet.DietName = InputModel.DietName;
                            diet.UpdatedAt = DateTime.Now;
                            diet.UpdatedBy = InputModel.UserID;

                            _context.DietMasters.Update(diet);
                            await _context.SaveChangesAsync();

                            res.Data = new object();
                            res.Status = true;
                            res.Message = "Diet Updated Successfully";
                        }
                        else
                        {
                            res.Data = new object();
                            res.Status = false;
                            res.Message = "Invalid Diet Selected";
                        }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid Gym ID";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Admin ID";
                }
            }
            catch (Exception ex)
            {
                _= ex;
                res.Message = "An error occurred while Updating Diet.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("GetAllDietDays")]
        public async Task<ResponseModel> GetAllDietDays(int DietID)
        {
            var res = new ResponseModel();
            try
            {
                var dietdays = await _context.DietDayMasters.Where(x => x.DietID == DietID).ToListAsync();
                if (dietdays.Count != 0)
                {
                    res.Data = dietdays;
                    res.Status = true;
                    res.Message = "Diet Days Fetched Successully";
                }
                else
                {
                    res.Data = dietdays;
                    res.Status = false;
                    res.Message = "Diet Days Not Found";
                }
            }
            catch (Exception ex)
            {
                _=ex;
                res.Message = "An error occurred while fetching all diet days.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("AddIntakesinDiet")]
        public async Task<ResponseModel> AddIntakesinDiet(AddDietIntakeInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (user)
                {
                    var dietdays = await _context.DietDayMasters.AnyAsync(x => x.DietDayID == InputModel.DietDayID);
                    if (dietdays)
                    {
                        var datetime = DateTime.Now;
                        foreach (var item in InputModel.Dietsintakes)
                        {
                            var intake = new DietDetailsMaster()
                            {
                                DietDayID = InputModel.DietDayID,
                                IntakeDetails = item.IntakeDetails,
                                IntakeType = item.IntakeType,
                                CreatedAt = datetime,
                                CreatedBy = InputModel.UserID
                            };

                            await _context.DietDetailsMasters.AddAsync(intake);
                            await _context.SaveChangesAsync();
                        }
                        res.Data = new object();
                        res.Status = true;
                        res.Message = "Diet Details Added Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Diet Day not Found";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid AdminID";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Add Intakes in diet.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("GetAllDietIntakes")]
        public async Task<ResponseModel> GetAllDietIntakes(int DietDayID)
        {
            var res = new ResponseModel();
            try
            {
                var dietintakes = await _context.DietDetailsMasters.Where(x => x.DietDayID == DietDayID).ToListAsync();
                if (dietintakes.Count != 0)
                {
                    res.Data = dietintakes;
                    res.Status = true;
                    res.Message = "Diet In Takes Fetched Successfully";
                }
                else
                {
                    res.Data = dietintakes;
                    res.Status = false;
                    res.Message = "Diets In takes not found in this day";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while fetching all diet intakes.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("UpdateDietIntakes")]
        public async Task<ResponseModel> UpdateDietIntakes(UpdateDietIntake InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (user)
                {
                    var dietintake = await _context.DietDetailsMasters.FirstOrDefaultAsync(x => x.DietDetailsID == InputModel.DietDetailsID);
                    if (dietintake != null)
                    {
                        dietintake.IntakeDetails = InputModel.IntakeDetails;
                        dietintake.UpdatedAt = DateTime.Now;
                        dietintake.UpdatedBy = InputModel.UserID;

                        _context.DietDetailsMasters.Update(dietintake);
                        await _context.SaveChangesAsync();

                        res.Data = new object();
                        res.Status = true;
                        res.Message = "Diet Details Updated Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid Diet Intake Selected";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Admin ID";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Updating all diet intakes.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("AssignDietToUser")]
        public async Task<ResponseModel> AssignDietToUser(AssignDietToUserInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (user)
                {
                    var admin = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.AdminID);
                    if (admin)
                    {
                        var diet = await _context.DietMasters.AnyAsync(x => x.DietID == InputModel.DietID);
                        if (diet)
                        {
                            var mapping = await _context.DietUserMappingMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                            if (!mapping)
                            {
                                var mapped = new DietUserMappingMaster()
                                {
                                    DietID = InputModel.DietID,
                                    UserID = InputModel.UserID,
                                    CreatedAt = DateTime.Now,
                                    CreatedBy = InputModel.AdminID
                                };

                                await _context.DietUserMappingMasters.AddAsync(mapped);
                                await _context.SaveChangesAsync();

                                res.Data = new object();
                                res.Status = true;
                                res.Message = "Diet Assigned to User Successfully";
                            }
                            else
                            {
                                res.Data = new object();
                                res.Status = false;
                                res.Message = "This User is Already Assigned with Diet";
                            }
                        }
                        else
                        {
                            res.Data = new object();
                            res.Status = false;
                            res.Message = "Invalid Diet Selected";
                        }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid Admin ID";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid User Selected";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Assign diet To user.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("DeleteAssignedDiet")]
        public async Task<ResponseModel> DeleteAssignedDiet(int DietUserMappingID)
        {
            var res = new ResponseModel();
            try
            {
                var diet = await _context.DietUserMappingMasters.FirstOrDefaultAsync(x => x.DietUserMappingID == DietUserMappingID);
                if (diet != null)
                {
                    _context.DietUserMappingMasters.Remove(diet);
                    await _context.SaveChangesAsync();

                    res.Data = new object();
                    res.Status = true;
                    res.Message = "Diet Removed From User";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Diet Not Found for this user";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while delete assigned diet.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("FetchUserDiet")]
        public async Task<ResponseModel> FetchUserDiet(int UserID)
        {
            var res = new ResponseModel();
            try
            {
                WorkoutDay today = new WorkoutDay();
                var todayday = DateTime.Now.DayOfWeek;

                switch (todayday)
                {
                    case DayOfWeek.Sunday:
                        today = WorkoutDay.Sunday;
                        break;
                    case DayOfWeek.Monday:
                        today = WorkoutDay.Monday;
                        break;
                    case DayOfWeek.Tuesday:
                        today = WorkoutDay.Tuesday;
                        break;
                    case DayOfWeek.Wednesday:
                        today = WorkoutDay.Wednesday;
                        break;
                    case DayOfWeek.Thursday:
                        today = WorkoutDay.Thursday;
                        break;
                    case DayOfWeek.Friday:
                        today = WorkoutDay.Friday;
                        break;
                    case DayOfWeek.Saturday:
                        today = WorkoutDay.Saturday;
                        break;
                    default:
                        break;
                }

                var diets = await (from diet in _context.DietMasters
                                   join dietday in _context.DietDayMasters
                                   on diet.DietID equals dietday.DietID
                                   join dietdetails in _context.DietDetailsMasters
                                   on dietday.DietDayID equals dietdetails.DietDayID into dietdetailslist
                                   join dietmapping in _context.DietUserMappingMasters
                                   on diet.DietID equals dietmapping.DietID
                                   where dietmapping.UserID == UserID &&
                                   dietday.DietDays == today
                                   select new UserAssignedDietResponseModel()
                                   {
                                       DietID = diet.DietID,
                                       Description = diet.Description,
                                       DietDayID = dietday.DietDayID,
                                       DietDays = dietday.DietDays,
                                       DietImage = diet.DietImage,
                                       DietName = diet.DietName,
                                       UserID = dietmapping.UserID,
                                       DietDetails = dietdetailslist.ToList()
                                   }).FirstOrDefaultAsync();
                if (diets != null)
                {
                    res.Data = diets;
                    res.Status = true;
                    res.Message = "Diet Fetched Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Diet not found for this user";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Fetching User Diet.";
                res.Status = false;
            }
            return res;
        }
    }
}