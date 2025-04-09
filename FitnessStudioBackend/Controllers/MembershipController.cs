using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using FitnessStudioBackend.CodeHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessStudioBackend.Controllers
{
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class MembershipController : ControllerBase
    {
        private readonly FitnessStudioDBContext _context;

        public MembershipController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetAllMembershipDetails")]
        public async Task<ResponseModel> GetAllMembershipDetails()
        {
            var response = new ResponseModel();
            try
            {
                var membership = await _context.GymMemberShipMasters.ToListAsync();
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
                response.Message = "An Error Occur While Fetching Membership Details";
            }
            return response;
        }
        [HttpPost("AddMembershipDetails")]
        public async Task<ResponseModel> AddMembershipDetails(AddMembershipInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == InputModel.GymID);
                    if (gym)
                    {
                        var newmembership = new GymMemberShipMaster()
                        {
                            GymID = InputModel.GymID,
                            MembershipTitle = InputModel.MembershipTitle,
                            MembershipDescription = InputModel.MembershipDescription,
                            Duration = InputModel.Duration,
                            Price = InputModel.Price
                        };
                        await _context.GymMemberShipMasters.AddAsync(newmembership);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "New Membership Added Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid GymID";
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
                res.Message = "An Error Occurred While Adding Membership Details";
            }
            return res;
        }

        [HttpPost("UpdateMembershipDetails")]
        public async Task<ResponseModel> UpdateMembershipDetails(UpdateMembershipInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == InputModel.GymID);
                    if (gym)
                    {
                        var membership = await _context.GymMemberShipMasters.FirstOrDefaultAsync(x => x.GymMembershipID == InputModel.GymMembershipID);
                        if (membership != null)
                        {
                            membership.GymID = InputModel.GymID;
                            membership.MembershipTitle = InputModel.MembershipTitle;
                            membership.MembershipDescription = InputModel.MembershipDescription;
                            membership.Price = InputModel.Price;
                            membership.Duration = InputModel.Duration;

                            _context.GymMemberShipMasters.Update(membership);
                            _context.SaveChanges();

                            res.Status = true;
                            res.Data = new object();
                            res.Message = "Membership Updated Successfully";
                        }
                        else
                        {
                            res.Data = new object();
                            res.Message = "No Membership Found";
                            res.Status = false;
                        }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid Gym ID";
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
                res.Message = "An Error Occurred While Updating Membership Details";
            }
            return res;
        }

        [HttpGet]
        [Route("DeleteMembershipDetails/")]
        public async Task<ResponseModel> DeleteGymMembershipFrom(int membershipId)
        {
            var res = new ResponseModel();
            try
            {
                var membership = await _context.GymMemberShipMasters.FirstOrDefaultAsync(x => x.GymMembershipID == membershipId);
                if (membership != null)
                {
                    _context.GymMemberShipMasters.Remove(membership);
                    await _context.SaveChangesAsync();

                    res.Status = true;
                    res.Data = new object();
                    res.Message = "Gym Membership Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No Gym Membership ID Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Membership Details";
            }
            return res;
        }
        [HttpGet]
        [Route("GetMemberDetails/")]
        public async Task<ResponseModel> GetMemberDetails(int GymId)
        {
            var response = new ResponseModel();
            try
            {
                var member = await (from user in _context.UserMasters
                                    join members in _context.GymMembershipMappingMasters
                                    on user.UserID equals members.UserID
                                    where members.GymID == GymId 
                                    group members by new
                                    {
                                        user.UserID,
                                        user.FirstName,
                                        user.LastName,
                                        user.PhoneNo,
                                        user.Email,
                                    } into memberdata
                                    select new FetchMemberDetailsResponseModel()
                                    {
                                        GymID = GymId,
                                        UserID = memberdata.Key.UserID,
                                        FirstName = memberdata.Key.FirstName,
                                        LastName = memberdata.Key.LastName,
                                        PhoneNo = memberdata.Key.PhoneNo,
                                        Email = memberdata.Key.Email,
                                        Price = memberdata.Sum(m => m.PricePaid),
                                    }).ToListAsync();
                if (member.Count() != 0)
                {
                    response.Status = true;
                    response.Message = "Membership Details Fetched Successfully";
                    response.Data = member;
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
                response.Message = "An Error Occurred While Fetching Member Details";
            }
            return response;
        }

        [HttpGet]
        [Route("GetPreviousMembershipByUser")]
        public async Task<ResponseModel> GetPreviousMembershipByUser(int UserID)
        {
            var res = new ResponseModel();
            try
            {
                var users = await _context.UserMasters.AnyAsync(x => x.UserID == UserID);
                if (users)
                {
                    var perviousMembership = await (from user in _context.UserMasters
                                                    join membershipmap in _context.GymMembershipMappingMasters
                                                    on user.UserID equals membershipmap.UserID
                                                    join membership in _context.GymMemberShipMasters
                                                    on membershipmap.GymMembershipID equals membership.GymMembershipID
                                                    where user.UserID == UserID
                                                    select new PreviousMembershipResponseModel
                                                    {
                                                        FirstName = user.FirstName,
                                                        LastName = user.LastName,
                                                        Email = user.Email,
                                                        PhoneNo = user.PhoneNo,
                                                        MembershipStartDate = membershipmap.MembershipStartDate,
                                                        MembershipEndDate = membershipmap.MembershipEndDate,
                                                        Duration = membership.Duration,
                                                        Price = membership.Price
                                                    }).ToListAsync();


                    if (perviousMembership != null)
                    {
                        res.Status = true;
                        res.Message = "Previous Membership Details Fetched Successfully";
                        res.Data = perviousMembership;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Membership Details Not Found!";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "User ID Not Fetch Successfully";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Previous Membership Details";
            }
            return res;
        }
    }
}
