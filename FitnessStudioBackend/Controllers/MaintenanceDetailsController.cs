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
    public class MaintenanceDetailsController : ControllerBase
    {
        private readonly FitnessStudioDBContext _context;

        public MaintenanceDetailsController(FitnessStudioDBContext context)
        {
            this._context = context;
        }
        [HttpGet]
        [Route("GetMaintenanceHistoryByEquipment")]

        public async Task<ResponseModel> GetMaintenanceHistoryByEquipment(int EquipmentId)
        {
            var res = new ResponseModel();
            try
            {
                var equipment1 = await _context.EquipmentDetailsMasters.AnyAsync(x => x.EquipmentID == EquipmentId);
                if (equipment1)
                {
                    var maintainHistory = await (from equipment in _context.EquipmentDetailsMasters
                                                 join maintenance in _context.MaintenanceMasters
                                                 on equipment.EquipmentID equals maintenance.EquipmentID into maintenacelist
                                                 where equipment.EquipmentID == EquipmentId
                                                 select new MaintenanceHistoryResponseModel
                                                 {
                                                     EquipmentID = equipment.EquipmentID,
                                                     EquipmentName = equipment.EquipmentName,
                                                     PurchaseDate = equipment.PurchaseDate,
                                                     EquipmentPrice = equipment.EquipmentPrice,
                                                     Maintenancedata = maintenacelist.ToList()
                                                 }).FirstOrDefaultAsync();


                    if (maintainHistory != null)
                    {
                        res.Status = true;
                        res.Message = "Maintenance Details Fetched Successfully";
                        res.Data = maintainHistory;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Maintenance Details Not Found!";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Equipment ID Not Fetch Successfully";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Maintenance History By Equipment Details";
            }
            return res;
        }
        [HttpGet]
        [Route("GetAllMaintenanceDetails")]
        public async Task<ResponseModel> GetAllMaintenanceDetails()
        {
            var res = new ResponseModel();
            try
            {
                var maintain = await _context.MaintenanceMasters.ToListAsync();
                if (maintain.Count != 0)
                {
                    res.Status = true;
                    res.Message = "Maintenance Details Fetched Successfully";
                    res.Data = maintain;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Maintenance Details Not Found!";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Maintenance Details";
            }
            return res;
        }

        [HttpPost]
        [Route("AddMaintenanceDetails")]
        public async Task<ResponseModel> AddMaintenanceDetails(AddMaintenanceDetailsInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (inputModel != null)
                {
                    var equipment = await _context.EquipmentDetailsMasters.AnyAsync(x => x.EquipmentID == inputModel.EquipmentID);
                    if (equipment)
                    {
                        var newMaintain = new EquipmentMaintenanceMaster()
                        {
                            Description = inputModel.Description,
                            PaidPrice = inputModel.PaidPrice,
                            EquipmentID = inputModel.EquipmentID,
                            
                        };

                        await _context.MaintenanceMasters.AddAsync(newMaintain);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "New Maintenance Details Added Successfully.";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid EquipmentID";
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
                res.Message = "An Error Occurred While Adding Maintenance Details";
            }
            return res;
        }
        [HttpPost]
        [Route("UpdateMaintenanceDetails")]
        public async Task<ResponseModel> UpdateMaintenanceDetails(UpdateMaintenanceDetailsInputModel inputModel)
        {
            var res = new ResponseModel();
            try
            {
                var equipment = await _context.EquipmentDetailsMasters.AnyAsync(x => x.EquipmentID == inputModel.EquipmentID);
                if (equipment)
                {
                    var maintain = await _context.MaintenanceMasters.FirstOrDefaultAsync(x => x.MaintenanceID == inputModel.MaintenanceID);
                    if (maintain != null)
                    {
                        maintain.Description = inputModel.Description;
                        maintain.PaidPrice = inputModel.PaidPrice;
                        maintain.EquipmentID = inputModel.EquipmentID;
                        

                        _context.MaintenanceMasters.Update(maintain);
                        _context.SaveChanges();

                        res.Data = new object();
                        res.Message = "Maintenance Details Updated Successfully";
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
                res.Message = "An Error Occurred While Updating Maintenance Details";
            }
            return res;
        }
        [HttpGet]
        [Route("DeleteMaintenanceDetails")]
        public async Task<ResponseModel> DeleteMaintenanceDetails(int maintenanceID)
        {
            var res = new ResponseModel();
            try
            {
                var maintain = await _context.MaintenanceMasters.FirstOrDefaultAsync(x => x.MaintenanceID == maintenanceID);
                if (maintain != null)
                {
                    // var deleteSubscription = await _context.Database.ExecuteSqlInterpolatedAsync($"EXEC DeleteSubscriptionFrom @SubscriptionID = {SubscriptionID}");
                    _context.MaintenanceMasters.Remove(maintain);
                    await _context.SaveChangesAsync();

                    res.Message = "Maintenance Details Deleted Successfully";
                    res.Status = true;
                    res.Data = maintain;
                }
                else
                {
                    res.Message = "Invalid Maintenance Selected";
                    res.Status = false;
                    res.Data = new object();
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Maintenance Details";
            }
            return res;
        }
    }
}
