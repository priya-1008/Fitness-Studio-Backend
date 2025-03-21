using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using FitnessStudioBackend.CodeHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace FitnessStudioBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class GymStudioController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;

        public GymStudioController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpPost("AddNewMember")]
        public async Task<ResponseModel> AddNewMember(AddGymMemberInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                    if (user)
                    {
                        var phoneno = await _context.UserMasters.AnyAsync(x => x.PhoneNo.ToLower().Trim() == InputModel.PhoneNo.ToLower().Trim());
                        if (phoneno)
                        {
                            res.Status = false;
                            res.Message = "Already This Number Exists";
                            res.Data = new object();
                            return res;
                        }
                        var newMember = new UserMaster()
                        {
                            FirstName = InputModel.FirstName,
                            LastName = InputModel.LastName,
                            Password = CryptoHelper.EncyptData(InputModel.Password),
                            PhoneNo = InputModel.PhoneNo,
                            UserType = UserType.Member,
                            CreatedBy = InputModel.UserID,
                            CreatedAt = DateTime.Now

                        };

                        await _context.UserMasters.AddAsync(newMember);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "New Member Added Successfully";

                        if(newMember.UserID  != 0)
                        {
                            var memberMap = new GymMembershipMappingMaster()
                            {
                                UserID = newMember.UserID,
                                MembershipStartDate = InputModel.MembershipStartDate,
                                MembershipEndDate = InputModel.MembershipEndDate,
                                PricePaid = InputModel.PricePaid,
                                PricePaidDate = InputModel.PricePaidDate,
                                GymID = InputModel.GymID,
                                GymMembershipID = InputModel.GymMembershipID
                            };
                            await _context.GymMembershipMappingMasters.AddAsync(memberMap);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid UserID";
                        res.Status = false;
                    }
                }
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = "An Error Occured While Adding New Studio";
            }
            return res;
        }

        [HttpGet]
        [Route("GetAllGymDetails")]
        public async Task<ResponseModel> GetAllGymDetails()
        {
            var response = new ResponseModel();
            try
            {
                var gym = await _context.GymStudioMasters.ToListAsync();
                if (gym.Count() != 0)
                {
                    response.Status = true;
                    response.Message = "Gym Details Fetched Successfully";
                    response.Data = gym;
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
                response.Status = false;
                response.Message = "An Error Occur While Processing Request";
            }
            return response;
        }

        [HttpPost("AddGymDetails")]
        public async Task<ResponseModel> AddGymDetails(AddGymStudioInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                    if (user)
                    {
                        var newgym = new GymStudioMaster()
                        {
                            UserID = InputModel.UserID,
                            GymName = InputModel.GymName,
                            GymContactNo = InputModel.GymContactNo,
                            GymEmail = InputModel.GymEmail,
                            GymLogo = InputModel.GymLogo,
                            GymAddress = InputModel.GymAddress,
                            IsActive = InputModel.IsActive
                        };
                        await _context.GymStudioMasters.AddAsync(newgym);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "New Gym Added Successfully";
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
                    res.Message = "Invalid Input";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                res.Message= ex.Message;
                res.Status = false;
            }
            return res;
        }

        [HttpPost("UpdateGymDetails")]
        public async Task<ResponseModel> UpdateGymDetails(UpdateGymStudioInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var gym = await _context.GymStudioMasters.FirstOrDefaultAsync(x => x.GymID == InputModel.GymID);
                    if (gym != null)
                    {
                        gym.UserID = InputModel.UserID;
                        gym.GymName = InputModel.GymName;
                        gym.GymContactNo = InputModel.GymContactNo;
                        gym.GymEmail = InputModel.GymEmail;
                        gym.GymLogo = InputModel.GymLogo;
                        gym.GymAddress = InputModel.GymAddress;
                        gym.IsActive = InputModel.IsActive;

                        _context.GymStudioMasters.Update(gym);
                        _context.SaveChanges();

                        res.Status = true;
                        res.Data = gym;
                        res.Message = "Gym Updated Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "No Gym Found";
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
                res.Message = ex.Message;
                res.Status = false;
            }
            return res;
        }

        [HttpGet]
        [Route("DeleteGymDetails/{gymId}")]
        public async Task<ResponseModel> DeleteGymFromGymId(int gymId)
        {
            var res = new ResponseModel();
            try
            {
                var gym = await _context.GymStudioMasters.FirstOrDefaultAsync(x => x.GymID == gymId);
                if(gym != null)
                {
                    _context.GymStudioMasters.Remove(gym);
                    await _context.SaveChangesAsync();

                    res.Status = true;
                    res.Data = gym;
                    res.Message = "Gym Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No Gym Found";
                }
            }
            catch(Exception ex)
            {
                res.Message = ex.Message;
                res.Status = false;
            }
            return res;
        }
    }
}
