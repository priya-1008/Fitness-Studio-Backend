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
    public class StaffRoleAccessController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;

        public StaffRoleAccessController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetAllStaffRoleAccessDetails")]
        public async Task<ResponseModel> GetAllStaffRoleAccessDetails()
        {
            var res = new ResponseModel();
            try
            {
                var staffRole = await _context.StaffRoleAccessMasters.ToListAsync();
                if (staffRole.Count() != 0)
                {
                    res.Status = true;
                    res.Message = "StaffRoleAccess Details Fetched Successfully";
                    res.Data = staffRole;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "StaffRoleAccess Deatils Not Found!";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching StaffRoleAccess Details";
            }
            return res;
        }

        [HttpPost]
        [Route("AddStaffRoleAccessDetails")]
        public async Task<ResponseModel> AddStaffRoleAccessDetails(AddStaffRoleAccessInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == inputModel.UserID);
                    if (user)
                    {
                        var newStaffRole = new StaffRoleAccessMaster()
                        {
                            UserID = inputModel.UserID,
                            ModuleLists = inputModel.ModuleLists,
                            ModuleAccessView = inputModel.ModuleAccessView
                        };

                        await _context.StaffRoleAccessMasters.AddAsync(newStaffRole);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = newStaffRole;
                        res.Message = "New StaffRoleAccess Details Added Successfully.";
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
                res.Message = "An Error Occurred While Adding StaffRoleAccess Details";
            }
            return res;
        }

        [HttpPost]
        [Route("UpdateStaffRoleAccessDetails")]
        public async Task<ResponseModel> UpdateStaffRoleAccessDetails(UpdateStaffRoleAccessInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var staffRole = await _context.StaffRoleAccessMasters.FirstOrDefaultAsync(x => x.StaffRoleID == inputModel.StaffRoleID);
                    if (staffRole != null)
                    {
                        staffRole.UserID = inputModel.UserID;
                        staffRole.ModuleLists = inputModel.ModuleLists;
                        staffRole.ModuleAccessView = inputModel.ModuleAccessView;

                        _context.StaffRoleAccessMasters.Update(staffRole);
                        _context.SaveChanges();

                        res.Status = true;
                        res.Data = staffRole;
                        res.Message = "StaffRoleAccess Details Updated Successfully.";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "No StaffRoleAccess Details Found";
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
                res.Message = "An Error Occurred While Updating StaffRoleAccess Details";
            }
            return res;
        }

        [HttpGet]
        [Route("DeleteStaffRoleAccessDetails/")]
        public async Task<ResponseModel> DeleteSuportsDetails(int staffRoleId)
        {
            var res = new ResponseModel();
            try
            {
                var staffRole = await _context.StaffRoleAccessMasters.FirstOrDefaultAsync(x => x.StaffRoleID == staffRoleId);
                if (staffRole != null)
                {
                    _context.StaffRoleAccessMasters.Remove(staffRole);
                    _context.SaveChanges();

                    res.Status = true;
                    res.Data = staffRole;
                    res.Message = "StaffRoleAccess Details Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No StaffRoleAccess Details Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting StaffRoleAccess Details";
            }
            return res;
        }
    }
}
