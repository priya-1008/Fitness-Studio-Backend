using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using FitnessStudioBackend.CodeHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessStudioBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class SupportController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;

        public SupportController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetAllSupports")]
        public async Task<ResponseModel> GetAllSupports()
        {
            var res = new ResponseModel();
            try
            {
                //var supports = await _context.SupportMasters.ToListAsync();

                var supports = await (from sup in _context.SupportMasters
                                      join users in _context.UserMasters
                                      on sup.UserID equals users.UserID
                                      join supType in _context.SupportTypeMasters
                                      on sup.SupportTypeID equals supType.SupportTypeID
                                      select new FetchSupportResponseModel()
                                      {
                                          UserID = users.UserID,
                                          FirstName = users.FirstName,
                                          GymID = sup.GymID,
                                          LastName = users.LastName,
                                          SupportTypeID = supType.SupportTypeID,
                                          SupportType = supType.SupportType,
                                          SupportID = sup.SupportID,
                                          SupportStatus = sup.SupportStatus,
                                          SupportTitle = sup.SupportTitle,
                                          SupportDescription = sup.SupportDescription,
                                          SupportAttachment = sup.SupportAttachment,
                                          SupportAttachmentType = sup.SupportAttachmentType,
                                          SupportDate = sup.CreatedAt
                                      }).ToListAsync();

                if (supports.Count != 0)
                {
                    res.Status = true;
                    res.Message = "Support Fetched Successfully";
                    res.Data = supports;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Supports Not Found!";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Support Details";
            }
            return res;
        }

        [HttpPost]
        [Route("AddSupportsDetails")]
        public async Task<ResponseModel> AddSupports(AddSupportInputModel inputModel)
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
                        var supportAttachment = await Common.UploadMediaWithName(inputModel.SupportAttachment, FileType.SupportAttachment, inputModel.SupportTitle.Trim());

                        var newSupport = new SupportMaster()
                        {
                            SupportTypeID = inputModel.SupportTypeID,
                            GymID = inputModel.GymID,
                            UserID = inputModel.UserID,
                            SupportTitle = inputModel.SupportTitle,
                            SupportDescription = inputModel.SupportDescription,
                            SupportAttachment = supportAttachment,
                            SupportStatus = inputModel.SupportStatus,
                            SupportAttachmentType = inputModel.SupportAttachmentType,
                            CreatedAt = DateTime.Now
                        };

                        await _context.SupportMasters.AddAsync(newSupport);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "New Support Added Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid UserID or GymID";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Input";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Adding Support Detail";
            }
            return res;
        }

        [HttpPost]
        [Route("UpdateSupportDetails")]
        public async Task<ResponseModel> UpdateSupportDetails(UpdateSupportInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var support = await _context.SupportMasters.FirstOrDefaultAsync(x => x.SupportID == inputModel.SupportID);
                    if (support != null)
                    {
                        support.GymID = inputModel.SupportID;
                        support.UserID = inputModel.UserID;
                        support.SupportTitle = inputModel.SupportTitle;
                        support.SupportDescription = inputModel.SupportDescription;
                        support.SupportAttachment = inputModel.SupportAttachment;
                        support.SupportStatus = inputModel.SupportStatus;
                        support.SupportAttachmentType = inputModel.SupportAttachmentType;

                        _context.SupportMasters.Update(support);
                        _context.SaveChanges();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "Support Details Updated Successfully.";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "No Supports Found";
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
                res.Message = "An Error Occurred While Updating Support Detail.";
            }
            return res;
        }

        [HttpGet]
        [Route("DeleteSupportsDetails/")]
        public async Task<ResponseModel> DeleteSupportsDetails(int supportId)
        {
            var res = new ResponseModel();
            try
            {
                var support = await _context.SupportMasters.FirstOrDefaultAsync(x => x.SupportID == supportId);
                if (support != null)
                {
                    _context.SupportMasters.Remove(support);
                    _context.SaveChanges();

                    res.Status = true;
                    res.Data = new object();
                    res.Message = "Supports Details Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No Supports Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Support Detail.";
            }
            return res;
        }
    }
}
