using System.Security.Cryptography;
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
    [ApiController]
    [Route("[controller]")]

    public class StaffController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;

        public StaffController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        //[HttpGet]
        //[Route("GetAllStaffDetails")]
        //public async Task<ResponseModel> GetAllStaffDetails()
        //{
        //    var res = new ResponseModel();
        //    try
        //    {
        //        var staff = await _context.StaffMasters.ToListAsync();
        //        if (staff.Count() != 0)
        //        {
        //            res.Status = true;
        //            res.Message = "Staff Details Fetched Successfully";
        //            res.Data = staff;
        //        }
        //        else
        //        {
        //            res.Data = new object();
        //            res.Message = "Staff Details Not Found!";
        //            res.Status = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Status = false;
        //        res.Message = ex.Message;
        //    }
        //    return res;
        //}

        [HttpGet]
        [Route("GetStaffDetails")]
        public async Task<ResponseModel> GetStaffDetails()
        {
            var res = new ResponseModel();
            try
            {
                //var staff = await _context.UserMasters.Where(x => x.UserType == UserType.GymStaff).ToListAsync();
                var staff = await (from gymStaff in _context.UserMasters
                                   join staffs in _context.StaffMasters
                                   on gymStaff.UserID equals staffs.UserID
                                   join gymData in _context.GymStudioMasters
                                   on staffs.GymID equals gymData.GymID
                                   select new FetchStaffResponseModel()
                                   {
                                       UserID = gymStaff.UserID,
                                       StaffID = staffs.StaffID,
                                       GymID = gymData.GymID,
                                       FirstName = gymStaff.FirstName,
                                       LastName = gymStaff.LastName,
                                       PhoneNo = gymStaff.PhoneNo,
                                       Email = gymStaff.Email,
                                       StaffType = staffs.StaffType,
                                       Password = CryptoHelper.DecryptData(gymStaff.Password)
                                   }).ToListAsync();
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
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Staff Details";
            }
            return res;
        }

        //[HttpPost]
        //[Route("AddStaffDetails")]
        //public async Task<ResponseModel> AddStaffDetails(AddStaffInputModel inputModel)
        //{
        //    var res = new ResponseModel();
        //    try
        //    {
        //        if(inputModel != null)
        //        {
        //            var user = await _context.UserMasters.AnyAsync(x => x.UserID == inputModel.UserID);
        //            var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == inputModel.GymID);
        //            if(user && gym)
        //            {
        //                var newStaff = new StaffMaster()
        //                {
        //                    UserID = inputModel.UserID,
        //                    GymID = inputModel.GymID,
        //                    StaffType = inputModel.StaffType
        //                };

        //                await _context.StaffMasters.AddAsync(newStaff);
        //                await _context.SaveChangesAsync();

        //                res.Status = true;
        //                res.Data = newStaff;
        //                res.Message = "New Staff Details Added Successfully.";
        //            }
        //            else
        //            {
        //                res.Data = new object();
        //                res.Status = false;
        //                res.Message = "Invalid UserId or GymId";
        //            }
        //        }
        //        else
        //        {
        //            res.Data = new object();
        //            res.Status = false;
        //            res.Message = "Invalid Input!";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Message = ex.Message;
        //        res.Status = false;
        //    }
        //    return res;
        //}

        [HttpPost]
        [Route("UpdateStaffDetails")]
        public async Task<ResponseModel> UpdateStaffDetails(UpdateStaffInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var staff = await _context.StaffMasters.FirstOrDefaultAsync(x => x.StaffID == inputModel.StaffID);
                    if (staff != null)
                    {
                        staff.UserID = inputModel.UserID;
                        staff.GymID = inputModel.GymID;
                        staff.StaffType = inputModel.StaffType;

                        _context.StaffMasters.Update(staff);
                        _context.SaveChanges();

                        res.Status = true;
                        res.Data = staff;
                        res.Message = "Staff Details Updated Successfully.";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "No Staff Details Found";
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
                res.Message = "An Error Occurred While Updating Staff Details";
            }
            return res;
        }

        [HttpGet]
        [Route("DeleteStaffDetails/")]
        public async Task<ResponseModel> DeleteStaffDetails(int staffId)
        {
            var res = new ResponseModel();
            try
            {
                var staff = await _context.StaffMasters.FirstOrDefaultAsync(x => x.StaffID == staffId);
                if (staff != null)
                {
                    _context.StaffMasters.Remove(staff);
                    _context.SaveChanges();

                    res.Status = true;
                    res.Data = new object();
                    res.Message = "Staff Details Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No Staff Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Staff Details";
            }
            return res;
        }
    }
}