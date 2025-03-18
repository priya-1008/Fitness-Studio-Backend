using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq.Expressions;

namespace FitnessStudioBackend.Controllers
{
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly FitnessStudioDBContext _context;

        public AttendanceController(FitnessStudioDBContext context) 
        {
            this._context = context;
        }

        [HttpGet]
        [Route("GetAllAttendance")]
        public async Task<ResponseModel> GetAllAttendance()
        {
            var response = new ResponseModel();
            try
            {
                var attend = await _context.GymAttendanceMasters.ToListAsync();
                if (attend.Count() != 0)
                {
                    response.Status = true;
                    response.Message = "Attendance Fetched Successfully";
                    response.Data = attend;
                }
                else
                {
                    response.Status = false;
                    response.Data = new object();
                    response.Message = "No Attendance Found";
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "An Error Occur While Processing Request";
            }
            return response;
        }

        [HttpGet]
        [Route("GetAttendanceBySelectedDate/{SelectedDate}")]
        public async Task<ResponseModel> GetAttendanceBySelectedDate(DateTime SelectedDate)
        {
            var response = new ResponseModel();
            try
            {
                var attend = await _context.GymAttendanceMasters.AnyAsync(x => x.AttendanceDate.Date == SelectedDate.Date);
                if (attend)
                {
                    var data = await _context.GymAttendanceMasters.Where(x => x.AttendanceDate.Date == SelectedDate.Date).ToListAsync();
                    await _context.SaveChangesAsync();

                    response.Status = true;
                    response.Message = "Attendance Fetched Successfully";
                    response.Data = data;
                }
                else
                {
                    response.Status = false;
                    response.Data = new object();
                    response.Message = "No Attendance Found";
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = "An Error Occur While Processing Request";
            }
            return response;
        }
        [HttpPost]
        [Route("AddAttendance")]
        public async Task<ResponseModel> AddAttendanceDetails(AddAttendanceInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (InputModel != null)
                {
                    var gym = await _context.GymStudioMasters.AnyAsync(x => x.GymID == InputModel.GymID);
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);

                    if (gym && user)
                    {
                        var newAttendance = new GymAttendanceMaster()
                        {
                            GymID = InputModel.GymID,
                            UserID = InputModel.UserID,
                            AttendanceDate = InputModel.AttendanceDate,
                            IsPresent = InputModel.IsPresent,
                        };
                        await _context.GymAttendanceMasters.AddAsync(newAttendance);
                        await _context.SaveChangesAsync();

                        res.Status = true;
                        res.Data = newAttendance;
                        res.Message = "Attendance Added Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid GymID Or UserID";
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

    }
}
