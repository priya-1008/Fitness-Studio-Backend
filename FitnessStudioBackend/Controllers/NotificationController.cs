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
        public async Task<ResponseModel> GetAllNotificationDetails()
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
                res.Status = false;
                res.Message = ex.Message;
            }
            return res;
        }

        [HttpGet]
        [Route("GetUserDetails")]
        public async Task<ResponseModel> GetUserDetails(UserType userType)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.Where(x => x.UserType == userType).ToListAsync();

                if (user.Count() != 0)
                {
                    res.Status = true;
                    res.Message = "User Details Fetched Successfully";
                    res.Data = user;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Details Not Found!";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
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
                    if (user && gym)
                    {
                        var newNotification = new NotificationMaster()
                        {
                            UserID = inputModel.UserID,
                            GymID = inputModel.GymID,
                            IsAll = inputModel.IsAll,
                            NotificationTitle = inputModel.NotificationTitle,
                            NotificationDescription = inputModel.NotificationDescription,
                            NotificationType = inputModel.NotificationType,
                            NotificationSendType = inputModel.NotificationSendType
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
                res.Message = ex.Message;
                res.Status = false;
            }
            return res;
        }
    }
}
