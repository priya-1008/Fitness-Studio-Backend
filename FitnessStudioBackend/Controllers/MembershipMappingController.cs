using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessStudioBackend.Controllers
{
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class MembershipMappingController : ControllerBase
    {
        private readonly FitnessStudioDBContext _context;

        public MembershipMappingController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpGet("FetchMemberDashboard")]
        public async Task<ResponseModel> FetchMemberDashboard(int UserID)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.FirstOrDefaultAsync(x => x.UserID == UserID);
                if (user != null && user.UserType == UserType.Member)
                {
                    var today = DateTime.Now.DayOfWeek.ToString();

                    var dashboard = new MemberDashboardResponse();

                    var dietMapping = await _context.DietUserMappingMasters
                        .FirstOrDefaultAsync(x => x.UserID == UserID);

                    if (dietMapping != null)
                    {
                        var dietDay = await _context.DietDayMasters
                            .Where(x => x.DietID == dietMapping.DietID && x.DietDays.ToString() == today)
                            .Select(x => new
                            {
                                x.DietDayID,
                                x.DietDays,
                                DietDetails = _context.DietDetailsMasters
                                    .Where(d => d.DietDayID == x.DietDayID)
                                    .Select(d => new DietDetailResponse
                                    {
                                        IntakeType = d.IntakeType,
                                        IntakeDetails = d.IntakeDetails
                                    }).ToList()
                            }).FirstOrDefaultAsync();

                        if (dietDay != null)
                        {
                            dashboard.DietOfTheDay = new DietOfTheDayResponse
                            {
                                Day = dietDay.DietDays.ToString(),
                                IntakeDetails = dietDay.DietDetails
                            };
                        }
                    }
                    else
                    {
                        dashboard.DietOfTheDay = new DietOfTheDayResponse();
                    }

                    var workoutMapping = await _context.GymWorkoutMappingMasters
                        .FirstOrDefaultAsync(x => x.UserID == UserID);

                    if (workoutMapping != null)
                    {
                        var workoutDay = await _context.GymWorkoutMasters
                            .Where(x => x.GymWorkoutID == workoutMapping.GymWorkoutID && x.WorkoutDay.ToString() == today)
                            .Select(x => new
                            {
                                x.GymID,
                                x.WorkoutDay,
                                WorkoutDetails = _context.GymWorkoutDetailsMasters
                                    .Where(d => d.GymWorkoutID == x.GymWorkoutID)
                                    .Select(d => new WorkoutDetailResponse
                                    {
                                        ExerciseName = d.ExcerciseName,
                                        Reps = d.Reps,
                                    }).ToList()
                            }).FirstOrDefaultAsync();

                        if (workoutDay != null)
                        {
                            dashboard.WorkoutOfTheDay = new WorkoutOfTheDayResponse
                            {
                                Day = workoutDay.WorkoutDay.ToString(),
                                Exercises = workoutDay.WorkoutDetails
                            };
                        }
                        else
                        {
                            dashboard.WorkoutOfTheDay = new WorkoutOfTheDayResponse();
                        }
                    }

                    var latestMembership = await _context.GymMembershipMappingMasters
         .Where(x => x.UserID == UserID)
         .OrderByDescending(x => x.CreatedAt)
         .Select(x => new
         {
             x.PricePaid,
             x.MembershipStartDate,
             x.MembershipEndDate,
             Membership = _context.GymMemberShipMasters
                 .Where(m => m.GymMembershipID == x.GymMembershipID)
                 .Select(m => new LatestMembershipResponse
                 {
                     MembershipName = m.MembershipTitle,
                     PricePaid = x.PricePaid,
                     StartDate = x.MembershipStartDate,
                     EndDate = x.MembershipEndDate
                 }).FirstOrDefault()
         })
         .FirstOrDefaultAsync();

                    if (latestMembership?.Membership != null)
                    {
                        dashboard.LatestMembership = latestMembership.Membership;
                    }

                    res.Data = dashboard;
                    res.Status = true;
                    res.Message = "Dashboard fetched successfully.";
                }
                else
                {
                    res.Status = false;
                    res.Message = "User not found.";
                    return res;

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

        [HttpGet]
        [Route("GetAllMembershipMappingDetails")]
        public async Task<ResponseModel> GetAllMembershipMappingDetails()
        {
            var response = new ResponseModel();
            try
            {
                //var membership = await _context.GymMembershipMappingMasters.ToListAsync();
                var membership = await (from user in _context.UserMasters
                                        join membershipmapping in _context.GymMembershipMappingMasters
                                        on user.UserID equals membershipmapping.UserID
                                        join membershipd in _context.GymMemberShipMasters
                                        on membershipmapping.GymMembershipID equals membershipd.GymMembershipID
                                        select new MembershipMappingResponseModel
                                        {
                                            MemberShipType = membershipd.MembershipTitle,
                                            FirstName = user.FirstName,
                                            LastName = user.LastName,
                                            Email = user.Email,
                                            PhoneNo = user.PhoneNo,
                                            PaidPrice = membershipmapping.PricePaid,
                                            UserID = user.UserID,
                                            MembershipStartDate = membershipmapping.MembershipStartDate,
                                            MembershipEndDate = membershipmapping.MembershipEndDate
                                        }).ToListAsync();
                if (membership.Count() != 0)
                {
                    response.Status = true;
                    response.Message = "Membership Details Fetched Successfully";
                    response.Data = membership;
                }
                else
                {
                    response.Status = false;
                    response.Data = new object();
                    response.Message = "No Gyms Data Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                response.Status = false;
                response.Message = "An Error Occur While Fetching Membership Mapping Details";
            }
            return response;
        }

        [HttpPost("AddMembershipMappingDetails")]
        public async Task<ResponseModel> AddMembershipMappingDetails(AddMembershipMappingIOModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == InputModel.GymID);
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                    var membership = await _context.GymMemberShipMasters.FirstOrDefaultAsync(x => x.GymMembershipID == InputModel.GymMembershipID);

                    if (gym && user && membership != null)
                    {

                        var newMembership = new GymMembershipMappingMaster()
                        {
                            GymID = InputModel.GymID,
                            UserID = InputModel.UserID,
                            GymMembershipID = InputModel.GymMembershipID,
                            PricePaid = InputModel.PricePaid,
                            MembershipStartDate = InputModel.MembershipStartDate,
                            MembershipEndDate = InputModel.MembershipStartDate.AddMonths(membership.Duration),
                            PricePaidDate = InputModel.PricePaidDate,
                            CreatedAt = DateTime.Now,
                            CreatedBy = InputModel.AdminID
                        };
                        await _context.GymMembershipMappingMasters.AddAsync(newMembership);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "New Membership Mapping Added Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid GymID Or UserID Or MembershipID";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Input";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Adding Membership Mapping Details";
            }
            return res;
        }

        [HttpPost("UpdateMembershipMappingDetails")]
        public async Task<ResponseModel> UpdateMembershipMappingDetails(UpdateMembershipMappingIOModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == InputModel.GymID);
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                    var membership = await _context.GymMemberShipMasters.FirstOrDefaultAsync(x => x.GymMembershipID == InputModel.GymMembershipID);
                    if (gym && user & membership != null)
                    {
                        var membershipMap = await _context.GymMembershipMappingMasters.FirstOrDefaultAsync(x => x.GymMembershipMappingID == InputModel.GymMembershipMappingID);
                        if (membershipMap != null)
                        {
                            membershipMap.GymID = InputModel.GymID;
                            membershipMap.UserID = InputModel.UserID;
                            membershipMap.GymMembershipID = InputModel.GymMembershipID;
                            membershipMap.MembershipStartDate = InputModel.MembershipStartDate;
                            membershipMap.MembershipEndDate = InputModel.MembershipStartDate.AddMonths(membership!.Duration);
                            membershipMap.PricePaidDate = InputModel.PricePaidDate;
                            membershipMap.PricePaid = InputModel.PricePaid;

                            _context.GymMembershipMappingMasters.Update(membershipMap);
                            _context.SaveChanges();

                            res.Status = true;
                            res.Data = new object();
                            res.Message = "Membership Mapping Updated Successfully";
                        }
                        else
                        {
                            res.Data = new object();
                            res.Message = "No Data Found";
                            res.Status = false;
                        }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid GymID Or MembershipID Or UserID";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Input";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Updating Membership Mapping Details";
            }
            return res;
        }

        [HttpGet]
        [Route("DeleteMembershipMappingDetails/")]
        public async Task<ResponseModel> DeleteGymMembershipMappingFrom(int membershipMapId)
        {
            var res = new ResponseModel();
            try
            {
                var membership = await _context.GymMembershipMappingMasters.FirstOrDefaultAsync(x => x.GymMembershipMappingID == membershipMapId);
                if (membership != null)
                {
                    _context.GymMembershipMappingMasters.Remove(membership);
                    await _context.SaveChangesAsync();

                    res.Status = true;
                    res.Data = new object();
                    res.Message = "Gym Membership Mapping Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No Gym Membership Mapping ID Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Membership Mapping Details";
            }
            return res;
        }

        [HttpGet("GetMembersListWithCurrentPlan")]
        public async Task<ResponseModel> GetMembersListWithCurrentPlan(int GymID)
        {
            var res = new ResponseModel();
            try
            {
                var latestMembershipsQuery = from member in _context.GymMembershipMappingMasters
                                             where member.GymID == GymID
                                             group member by member.UserID into g
                                             select new
                                             {
                                                 UserID = g.Key,
                                                 LatestMembershipID = g.OrderByDescending(x => x.CreatedAt)
                                                                       .Select(x => x.GymMembershipMappingID)
                                                                       .FirstOrDefault()
                                             };

                var latestMemberships = await (from latest in latestMembershipsQuery
                                               join member in _context.GymMembershipMappingMasters
                                               on latest.LatestMembershipID equals member.GymMembershipMappingID
                                               join userdata in _context.UserMasters
                                               on member.UserID equals userdata.UserID
                                               select new
                                               {
                                                   member.MembershipStartDate,
                                                   member.MembershipEndDate,
                                                   member.GymMembershipMappingID,
                                                   member.GymMembershipID,
                                                   member.GymID,
                                                   userdata.FirstName,
                                                   userdata.LastName,
                                                   userdata.UserID,
                                                   userdata.PhoneNo,
                                                   userdata.Email
                                               }).ToListAsync();

                if (latestMemberships.Count != 0)
                {
                    res.Data = latestMemberships;
                    res.Status = true;
                    res.Message = "Data Fetched Successfully";
                }
                else
                {
                    res.Data = new List<object>();
                    res.Status = false;
                    res.Message = "Data not found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while fetching members list.";
                res.Status = false;
            }
            return res;
        }
    }
}
