using System.CodeDom.Compiler;
using Amazon.Runtime.Internal.Auth;
using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessStudioBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class SubscriptionController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;
        public SubscriptionController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpPost("AddSubscription")]
        public async Task<ResponseModel> AddSubscription(AddSubscriptionInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                    if (user)
                    {
                        //var newsub = await _context.SubscriptionMasters.FromSqlInterpolated($@"
                        //EXEC AddSubscriptionSP @UserID = {InputModel.UserID}, 
                        //@SubscriptionTitle = {InputModel.SubscriptionTitle}, 
                        //@SubscriptionDescription = {InputModel.SubscriptionDescription}, 
                        //@Duration = {InputModel.Duration}, 
                        //@MaximumStaffLimit = {InputModel.MaximumStaffLimit}, 
                        //@SubscriptionPrice = {InputModel.SubscriptionPrice}, 
                        //@CreatedAt = {DateTime.Now}").ToListAsync();

                        var newsub = new SubscriptionMaster()
                        {
                            SubscriptionTitle = InputModel.SubscriptionTitle,
                            SubscriptionDescription = InputModel.SubscriptionDescription,
                            SubscriptionPrice = InputModel.SubscriptionPrice,
                            Duration = InputModel.Duration,
                            MaximumStaffLimit = InputModel.MaximumStaffLimit,
                            CreatedAt = DateTime.Now,
                            CreatedBy = InputModel.UserID
                        };

                        await _context.SubscriptionMasters.AddAsync(newsub);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "Subscription Added Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid UserID";
                        res.Status = false;

                    }
                }

                else
                {
                    res.Data = new object();
                    res.Message = "Unable to Add Subscription";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Adding Subscription Details";
            }
            return res;
        }

        [HttpGet("GetAllSubscriptions")]
        public async Task<ResponseModel> GetAllSubscriptions()
        {
            var res = new ResponseModel();
            try
            {
                var subscriptions = await _context.SubscriptionMasters.ToListAsync();
                if (subscriptions.Count() != 0)
                {
                    res.Data = subscriptions;
                    res.Message = "Subscriptions Fetched Successfully";
                    res.Status = true;
                }
                else
                {
                    res.Data = new List<SubscriptionMaster>();
                    res.Message = "No Subscriptions Added Yet";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Subscription Details"; 
            }
            return res;
        }

        [HttpGet("DeleteSubscriptionFrom")]
        public async Task<ResponseModel> DeleteSubscriptionFrom(int SubscriptionID)
        {
            var res = new ResponseModel();
            try
            {
                var Subscription = await _context.SubscriptionMasters.FirstOrDefaultAsync(x => x.SubscriptionID == SubscriptionID);
                if (Subscription != null)
                {
                    // var deleteSubscription = await _context.Database.ExecuteSqlInterpolatedAsync($"EXEC DeleteSubscriptionFrom @SubscriptionID = {SubscriptionID}");
                    _context.SubscriptionMasters.Remove(Subscription);
                    await _context.SaveChangesAsync();

                    res.Message = "Subscription Deleted Successfully";
                    res.Status = true;
                    res.Data = new object();
                }
                else
                {
                    res.Message = "Invalid Subscription Selected";
                    res.Status = false;
                    res.Data = new object();
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Subscription Detail.";
            }
            return res;
        }

        [HttpPost("UpdateSubscriptionDetails")]
        public async Task<ResponseModel> UpdateSubscriptionDetails(UpdateSubscriptionInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (user)
                {
                    var subscription = await _context.SubscriptionMasters.FirstOrDefaultAsync(x => x.SubscriptionID == InputModel.SubscriptionID);
                    if (subscription != null)
                    {
                        //var updatesubs = await _context.SubscriptionMasters.FromSqlInterpolated($@"EXEC UpdateSubscriptionDetails 
                        //@UserID = {InputModel.UserID}, 
                        //@SubscriptionID = {InputModel.SubscriptionID}, 
                        //@SubscriptionTitle = {InputModel.SubscriptionTitle}, 
                        //@SubscriptionDescription = {InputModel.SubscriptionDescription}, 
                        //@Duration = {InputModel.Duration}, 
                        //@MaximumStaffLimit = {InputModel.MaximumStaffLimit}, 
                        //@SubscriptionPrice = {InputModel.SubscriptionPrice}, 
                        //@UpdatedAt = {DateTime.Now}").ToListAsync(); 
                        subscription.SubscriptionTitle = InputModel.SubscriptionTitle;
                        subscription.SubscriptionDescription = InputModel.SubscriptionDescription;
                        subscription.SubscriptionPrice = InputModel.SubscriptionPrice;
                        subscription.Duration = InputModel.Duration;
                        subscription.MaximumStaffLimit = InputModel.MaximumStaffLimit;
                        subscription.UpdatedAt = DateTime.Now;
                        subscription.UpdatedBy = InputModel.UserID;

                        _context.SubscriptionMasters.Update(subscription);
                        await _context.SaveChangesAsync();

                        res.Data = new object();
                        res.Message = "Subscription Updated Successfully";
                        res.Status = true;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid Subscription Selected";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid UserID";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Updating Subscription Details";
            }
            return res;
        }
    }
}