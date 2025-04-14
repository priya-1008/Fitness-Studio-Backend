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
    public class EquipmentController : ControllerBase
    {
        private readonly FitnessStudioDBContext _context;

        public EquipmentController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetAllEquipmentDetails")]
        public async Task<ResponseModel> GetAllEquipmentDetails(int GymID)
        {
            var res = new ResponseModel();
            try
            {
                var equipment = await _context.EquipmentDetailsMasters.Where(x => x.GymID == GymID).ToListAsync();
                if (equipment.Count != 0)
                {
                    res.Status = true;
                    res.Message = "Equipment Details Fetched Successfully";
                    res.Data = equipment;
                }
                else
                {
                    res.Data = new List<EquipmentDetailsMaster>();
                    res.Message = "Equipment Details Not Found!";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occur While Fetching Equipment Details";
            }
            return res;
        }

        [HttpPost]
        [Route("AddEquipmentDetails")]
        public async Task<ResponseModel> AddEquipmentDetails(AddEquipmentIOInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var euipmentImage = await Common.UploadMediaWithName(inputModel.EquipmentImage, FileType.EquipmentImage, inputModel.EquipmentName.Trim());

                    var gym = await _context.GymStudioMasters.FirstOrDefaultAsync(x => x.GymID == inputModel.GymID);
                    if (gym != null)
                    {
                        var image = "";
                        if (!string.IsNullOrEmpty(inputModel.EquipmentImage))
                        {
                            image = await Common.UploadMediaWithName(inputModel.EquipmentImage, FileType.EquipmentImage, gym.GymName.Trim());
                        }
                        var newEquipment = new EquipmentDetailsMaster()
                        {
                            GymID = inputModel.GymID,
                            EquipmentName = inputModel.EquipmentName,
                            EquipmentPrice = inputModel.EquipmentPrice,
                            EquipmentImage = image,
                            PurchaseDate = inputModel.PurchaseDate,
                            TotalWarranty = inputModel.TotalWarranty,
                            IsInUse = inputModel.IsInUse
                        };

                        await _context.EquipmentDetailsMasters.AddAsync(newEquipment);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "New Equipment Added Successfully.";
                    }

                    else
                    {
                        res.Status = false;
                        res.Data = new object();
                        res.Message = "Invalid GYM ID";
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
                res.Message = "An Error Occur While Adding New Equipment";
                res.Status = false;
            }
            return res;
        }

        [HttpPost]
        [Route("UpdateEquipmentDetails")]
        public async Task<ResponseModel> UpdateEquipmentDetails(UpdateEquipmentIOInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var equipment = await _context.EquipmentDetailsMasters.FirstOrDefaultAsync(x => x.EquipmentID == inputModel.EquipmentID);
                    if (equipment != null)
                    {
                        equipment.EquipmentName = inputModel.EquipmentName;
                        equipment.EquipmentPrice = inputModel.EquipmentPrice;
                        equipment.PurchaseDate = inputModel.PurchaseDate;
                        equipment.TotalWarranty = inputModel.TotalWarranty;
                        equipment.EquipmentImage = inputModel.EquipmentImage;
                        equipment.IsInUse = inputModel.IsInUse;

                        _context.EquipmentDetailsMasters.Update(equipment);
                        _context.SaveChanges();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "Equipment Details Updated Successfully.";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "No Equipment Details Found";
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
                res.Message = "An Error Occur While Updating Equipment Details";
                res.Status = false;
            }
            return res;
        }

        [HttpGet]
        [Route("DeleteEquipmentDetails/")]
        public async Task<ResponseModel> DeleteEquipmentDetails(int EquipmentId)
        {
            var res = new ResponseModel();
            try
            {
                var equipment = await _context.EquipmentDetailsMasters.FirstOrDefaultAsync(x => x.EquipmentID == EquipmentId);
                if (equipment != null)
                {
                    _context.EquipmentDetailsMasters.Remove(equipment);
                    _context.SaveChanges();

                    res.Status = true;
                    res.Data = equipment;
                    res.Message = "Equipment Details Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No Equipment Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An Error Occur While Deleting Equipment Details";
                res.Status = false;
            }
            return res;
        }

        [HttpPost("ChangeEquipmentStatus")]
        public async Task<ResponseModel> ChangeEquipmentStatus(ChangeEquipmentStatusInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                if (user)
                {
                    var equipment = await _context.EquipmentDetailsMasters.FirstOrDefaultAsync(x => x.EquipmentID == InputModel.EquipmentID);
                    if (equipment != null)
                    {
                        equipment.IsInUse = InputModel.IsInUse;
                        equipment.UpdatedAt = DateTime.Now;
                        equipment.UpdatedBy = InputModel.UserID;

                        _context.EquipmentDetailsMasters.Update(equipment);
                        await _context.SaveChangesAsync();

                        res.Data = new object();
                        res.Status = true;
                        res.Message = "Status Updated Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid Equipment Selected";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid UserID";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while changing equipment Status.";
                res.Status = false;
            }
            return res;
        }
    }
}
