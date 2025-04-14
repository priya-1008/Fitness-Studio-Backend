using System.Linq;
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
    [ApiController]
    [Route("[controller]")]

    public class NotificationController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;

        public NotificationController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetAllNotificationDetails")]
        public async Task<ResponseModel> GetAllNotificationDetails(int UserID)
        {
            var res = new ResponseModel();
            try
            {
                var notification = await _context.NotificationMasters.ToListAsync();


                if (notification.Count() != 0)
                {
                    res.Status = true;
                    res.Message = "Notification Details Fetched Successfully";
                    res.Data = notification;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Notification Details Not Found!";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Notification Details";
            }
            return res;
        }

        [HttpGet]
        [Route("GetUserDetails")]
        public async Task<ResponseModel> GetUserDetails(UserType userType, int gymID)
        {
            var res = new ResponseModel();
            try
            {
                var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == gymID);

                if (gym)
                {
                    var gymStaff = await _context.StaffMasters.Where(x => x.GymID == gymID).Select(x => x.UserID).ToListAsync();
                    var gymMember = await _context.GymMembershipMappingMasters.Where(x => x.GymID == gymID).Select(x => x.UserID).ToListAsync();

                    if (gymStaff.Count != 0 && userType == UserType.GymStaff)
                    {
                        var staff = await _context.UserMasters.Where(x => gymStaff.Contains(x.UserID)).ToListAsync();
                        if (staff.Count() != 0)
                        {
                            res.Status = true;
                            res.Message = "Staff Details Fetched Successfully";
                            res.Data = staff;
                        }
                        else
                        {
                            res.Data = new object();
                            res.Message = "Staff Details Not Found!";
                            res.Status = false;
                        }
                    }
                    else if (gymMember.Count != 0 && userType == UserType.Member)
                    {
                        var member = await _context.UserMasters.Where(x => gymMember.Contains(x.UserID)).ToListAsync();
                        if (member.Count != 0)
                        {
                            res.Status = true;
                            res.Message = "Member Details Fetched Successfully";
                            res.Data = member;
                        }
                        else
                        {
                            res.Data = new object();
                            res.Message = "Member Details Not Found!";
                            res.Status = false;
                        }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "No User Found!";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "No Gym Found!";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching User Details";
            }
            return res;
        }

        [HttpPost]
        [Route("AddNotificationDetails")]
        public async Task<ResponseModel> AddNotificationDetails(AddNotificationInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == inputModel.UserID);
                    var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == inputModel.GymID);
                    if (!user && inputModel.UserID != 0)
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid UserId";

                        return res;
                    }
                    if (gym)
                    {
                        var newNotification = new NotificationMaster()
                        {
                            UserID = inputModel.UserID,
                            GymID = inputModel.GymID,
                            IsAll = inputModel.IsAll,
                            NotificationTitle = inputModel.NotificationTitle,
                            NotificationDescription = inputModel.NotificationDescription,
                            NotificationType = inputModel.NotificationType,
                            NotificationSendType = inputModel.NotificationSendType,
                            CreatedAt = DateTime.Now
                        };

                        await _context.NotificationMasters.AddAsync(newNotification);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "New Notification Details Added Successfully.";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid UserId or GymId";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Input!";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Adding Notification Detail.";
            }
            return res;
        }
    }
}
