using System.IO.Pipelines;
using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FitnessStudioBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class GymWorkoutController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;
        public GymWorkoutController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpPost("AddNewWorkoutType")]
        public async Task<ResponseModel> AddNewWorkoutType(AddGymWorkoutTypeInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (user)
                {
                    var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == InputModel.GymID);
                    if (gym)
                    {
                        var workoutype = new GymWorkoutTypeMaster()
                        {
                            GymID = InputModel.GymID,
                            GymWorkoutType = InputModel.GymWorkoutType,
                            CreatedAt = DateTime.Now,
                            CreatedBy = InputModel.UserID
                        };

                        await _context.GymWorkoutTypeMasters.AddAsync(workoutype);
                        await _context.SaveChangesAsync();

                        res.Data = new object();
                        res.Message = "Workout Type Added Successfully";
                        res.Status = true;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Gym not found";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Admin App";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Adding New Workout Type.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("GetAllWorkoutTypes")]
        public async Task<ResponseModel> GetAllWorkoutTypes(int GymID)
        {
            var res = new ResponseModel();
            try
            {
                var workouttypes = await _context.GymWorkoutTypeMasters.Where(x => x.GymID == GymID).ToListAsync();
                if (workouttypes.Count != 0)
                {
                    res.Data = workouttypes;
                    res.Status = true;
                    res.Message = "Workout Types Fetched Successfully";
                }
                else
                {
                    res.Data = workouttypes;
                    res.Status = false;
                    res.Message = "Workout Type not found in this Gym yet";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Get All workout Types.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("DeleteWorkoutType")]
        public async Task<ResponseModel> DeleteWorkoutType(int GymWorkoutTypeID)
        {
            var res = new ResponseModel();
            try
            {
                var workouttype = await _context.GymWorkoutTypeMasters.FirstOrDefaultAsync(x => x.GymWorkoutTypeID == GymWorkoutTypeID);
                if (workouttype != null)
                {
                    _context.GymWorkoutTypeMasters.Remove(workouttype);
                    await _context.SaveChangesAsync();

                    res.Data = new object();
                    res.Status = true;
                    res.Message = "Workout Type Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Workout Type Selected";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Deleting Workout Type.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("UpdateWorkoutType")]
        public async Task<ResponseModel> UpdateWorkoutType(UpdateGymWorkoutTypeInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (user)
                {
                    var workouttype = await _context.GymWorkoutTypeMasters.FirstOrDefaultAsync(x => x.GymWorkoutTypeID == InputModel.GymWorkoutTypeID);
                    if (workouttype != null)
                    {
                        workouttype.GymWorkoutType = InputModel.GymWorkoutType;
                        workouttype.UpdatedAt = DateTime.Now;
                        workouttype.UpdatedBy = InputModel.UserID;

                        _context.GymWorkoutTypeMasters.Update(workouttype);
                        await _context.SaveChangesAsync();

                        res.Data = new object();
                        res.Status = true;
                        res.Message = "Workout Type Updated Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Workout not found";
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
                res.Message = "An error occurred while processing your request.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("AddGymWorkout")]
        public async Task<ResponseModel> AddGymWorkout(AddNewGymWorkoutInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var admin = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.AdminID);
                if (admin)
                {
                    var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == InputModel.GymID);
                    if (gym)
                    {
                        var workout = new GymWorkoutMaster()
                        {
                            GymID = InputModel.GymID,
                            CreatedAt = DateTime.Now,
                            CreatedBy = InputModel.AdminID,
                            WorkoutDay = InputModel.WorkoutDay,
                            GymWorkoutTypeID = InputModel.GymWorkoutTypeID
                        };

                        await _context.GymWorkoutMasters.AddAsync(workout);
                        await _context.SaveChangesAsync();

                        res.Data = new object();
                        res.Message = "Workout Created Successfully";
                        res.Status = true;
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
                res.Message = "An error occurred while Adding Gym Workout.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("GetAllWorkoutsFrom")]
        public async Task<ResponseModel> GetAllWorkoutsFrom(int GymID)
        {
            var res = new ResponseModel();
            try
            {
                var workouts = await _context.GymWorkoutMasters.Where(x => x.GymID == GymID).ToListAsync();
                if (workouts.Count != 0)
                {
                    res.Data = workouts;
                    res.Status = true;
                    res.Message = "Workouts Fetched Successfully";
                }
                else
                {
                    res.Data = workouts;
                    res.Status = false;
                    res.Message = "Workouts in this gym not found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Get All Workout.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("DeleteWorkout")]
        public async Task<ResponseModel> DeleteWorkout(int GymWorkoutID)
        {
            var res = new ResponseModel();
            try
            {
                var gymworkout = await _context.GymWorkoutMasters.FirstOrDefaultAsync(x => x.GymWorkoutID == GymWorkoutID);
                if (gymworkout != null)
                {
                    _context.GymWorkoutMasters.Remove(gymworkout);
                    await _context.SaveChangesAsync();

                    res.Data = new object();
                    res.Status = true;
                    res.Message = "Gym Workout Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Gym Workout not found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while deleting workout.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("UpdateWorkoutPlan")]
        public async Task<ResponseModel> UpdateWorkoutPlan(UpdateGymWorkoutInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var admin = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.AdminID);
                if (admin)
                {
                    var gym = await _context.GymWorkoutMasters.AnyAsync(x => x.GymID == InputModel.GymID);
                    if (gym)
                    {
                        var workout = await _context.GymWorkoutMasters.FirstOrDefaultAsync(x => x.GymWorkoutID == InputModel.GymWorkoutID);
                        if (workout != null)
                        {
                            workout.GymWorkoutTypeID = InputModel.GymWorkoutTypeID;
                            workout.WorkoutDay = InputModel.WorkoutDay;
                            workout.UpdatedAt = DateTime.Now;
                            workout.UpdatedBy = InputModel.AdminID;

                            _context.GymWorkoutMasters.Update(workout);
                            await _context.SaveChangesAsync();

                            res.Data = new object();
                            res.Message = "Workout Updated Successfully";
                            res.Status = true;
                        }
                        else
                        {
                            res.Data = new object();
                            res.Status = false;
                            res.Message = "Invalid Workout Selected";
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
                _ = ex;
                res.Message = "An error occurred while Updating workout plan.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("AddWorkoutDetailsInWorkout")]
        public async Task<ResponseModel> AddWorkoutDetailsInWorkout(AddWorkoutDetailsInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var admin = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (admin)
                {
                    var workout = await _context.GymWorkoutMasters.AnyAsync(x => x.GymWorkoutID == InputModel.GymWorkoutID);
                    if (workout)
                    {
                        var workoutdetail = new GymWorkoutDetailsMaster()
                        {
                            ExcerciseName = InputModel.ExcerciseName,
                            GymWorkoutID = InputModel.GymWorkoutID,
                            Reps = InputModel.Reps,
                            CreatedAt = DateTime.Now,
                            CreatedBy = InputModel.UserID,
                            Weight = InputModel.Weight
                        };
                        await _context.GymWorkoutDetailsMasters.AddAsync(workoutdetail);
                        await _context.SaveChangesAsync();

                        res.Data = new object();
                        res.Message = "Workout Updated Successfully";
                        res.Status = true;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid Workout Selected";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Gym ID";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while adding workout details in workout.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("FetchAllWorkoutDetailsFrom")]
        public async Task<ResponseModel> FetchAllWorkoutDetailsFrom(int GymWorkoutID)
        {
            var res = new ResponseModel();
            try
            {
                var workoutdetails = await _context.GymWorkoutDetailsMasters.Where(x => x.GymWorkoutID == GymWorkoutID).ToListAsync();
                if (workoutdetails.Count != 0)
                {
                    res.Data = workoutdetails;
                    res.Status = true;
                    res.Message = "Work out details";
                }
                else
                {
                    res.Data = workoutdetails;
                    res.Message = "Work details not found";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while fetch all workout details.";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("DeleteWorkoutDetails")]
        public async Task<ResponseModel> DeleteWorkoutDetails(int GymWorkoutDetailsID)
        {
            var res = new ResponseModel();
            try
            {
                var gymworkoutdetails = await _context.GymWorkoutDetailsMasters.FirstOrDefaultAsync(x => x.GymWorkoutDetailsID == GymWorkoutDetailsID);
                if (gymworkoutdetails != null)
                {
                    _context.GymWorkoutDetailsMasters.Remove(gymworkoutdetails);
                    await _context.SaveChangesAsync();

                    res.Data = new object();
                    res.Status = true;
                    res.Message = "Gym Workout Details Deleted";
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while deleting workout details.";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("AssignWorkoutToUser")]
        public async Task<ResponseModel> AssignWorkoutToUser(AssignWorkoutToUserInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var admin = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.AdminID);
                if (admin)
                {
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                    if (user)
                    {
                        foreach (var item in InputModel.GymWorkoutIDs)
                        {
                            var mapping = new GymWorkoutMappingMaster()
                            {
                                GymWorkoutID = item,
                                UserID = InputModel.UserID,
                                CreatedAt = DateTime.Now,
                                CreatedBy = InputModel.AdminID
                            };

                            await _context.GymWorkoutMappingMasters.AddAsync(mapping);
                            await _context.SaveChangesAsync();

                        }
                        res.Data = new object();
                        res.Status = true;
                        res.Message = "Gym Workout Mapped Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid User Selected";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Admin ID";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Assign workout to user.";
                res.Status = false; 
            }
            return res;
        }

        [HttpGet("GetUserAssignedWorkout")]
        public async Task<ResponseModel> GetUserAssignedWorkout(int UserID)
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

                var workout = await (from workot in _context.GymWorkoutMasters
                                     join workoutdetails in _context.GymWorkoutDetailsMasters
                                     on workot.GymWorkoutID equals workoutdetails.GymWorkoutID into detailslist
                                     join mapping in _context.GymWorkoutMappingMasters
                                     on workot.GymWorkoutID equals mapping.GymWorkoutID
                                     join workouttype in _context.GymWorkoutTypeMasters
                                     on workot.GymWorkoutTypeID equals workouttype.GymWorkoutTypeID
                                     where workot.GymWorkoutID == mapping.GymWorkoutID
                                     && today == workot.WorkoutDay
                                     && mapping.UserID == UserID
                                     select new
                                     {
                                         workot.GymWorkoutID,
                                         workot.WorkoutDay,
                                         workot.GymWorkoutTypeID,
                                         workouttype.GymWorkoutType,
                                         detailslist
                                     }).FirstOrDefaultAsync();

                if (workout != null)
                {
                    res.Data = workout;
                    res.Status = true;
                    res.Message = "Workout Data Fetched Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Workout not found for today";
                }
            }
            catch (Exception ex)
            {
                res.Message = "An error occurred while get user assigned workout.";
                res.Status = false;
            }
            return res;
        }
    }
}