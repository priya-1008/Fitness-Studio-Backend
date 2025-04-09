using DataModels.DBModels;
using DataModels.IOModels;
using DataModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FitnessStudioBackend.Controllers
{

    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class SupportTypeController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;
        public SupportTypeController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetAllSupportType")]
        public async Task<ResponseModel> GetAllSupportTypes()
        {
            var res = new ResponseModel();
            try
            {
                var types = await _context.SupportTypeMasters.ToListAsync();
                if (types.Count() != 0)
                {
                    res.Status = true;
                    res.Message = "Support Types Fetched Successfully";
                    res.Data = types;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Support Types Not Found!";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occur While Fetching Support Type Details";
            }
            return res;
        }

        [HttpPost]
        [Route("AddSupportTypes")]
        public async Task<ResponseModel> AddSupportTypes(AddSupportTypeInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var newType = new SupportTypeMaster()
                    {
                        SupportType = inputModel.SupportType
                    };
                    await _context.SupportTypeMasters.AddAsync(newType);
                    await _context.SaveChangesAsync();

                    res.Status = true;
                    res.Data = new object();
                    res.Message = "Support Type Added Successfully";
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
                res.Message = "An Error Occurred While Adding Support Type Detail";
                res.Status = false;
            }
            return res;
        }

        [HttpPost]
        [Route("UpdateSupportTypes")]
        public async Task<ResponseModel> UpdateSupportTypes(UpdateSupportTypeInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var type = await _context.SupportTypeMasters.FirstOrDefaultAsync(x => x.SupportTypeID == inputModel.SupportTypeID);
                    if (type != null)
                    {
                        type.SupportType = inputModel.SupportType;

                        _context.SupportTypeMasters.Update(type);
                        _context.SaveChanges();


                        res.Status = true;
                        res.Data = new object();
                        res.Message = "Support Type Updated Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "No Support Type Found";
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
                res.Message = "An Error Occurred While Updating Support Type Detail";
                res.Status = false;
            }
            return res;
        }

        [HttpGet]
        [Route("DeleteSupportType")]
        public async Task<ResponseModel> DeleteSupportType(int supportTypeId)
        {
            var res = new ResponseModel();
            try
            {
                var type = await _context.SupportTypeMasters.FirstOrDefaultAsync(x => x.SupportTypeID == supportTypeId);    
                if (type != null)
                {
                    _context.SupportTypeMasters.Remove(type);
                    _context.SaveChanges();

                    res.Status = true;
                    res.Data = new object(); 
                    res.Message = "Support Type Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status= false;
                    res.Message = "No Support Type Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Support Type Detail";
            }
            return res;
        }
    }

    
}
