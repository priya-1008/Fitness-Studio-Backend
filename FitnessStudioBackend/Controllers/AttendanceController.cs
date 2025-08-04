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
                _ = ex;
                response.Status = false;
                response.Message = "An Error Occur While Fetching All Attendance";
            }
            return response;
        }

        [HttpGet]
        [Route("GetAttendanceBySelectedDate")]
        public async Task<ResponseModel> GetAttendanceBySelectedDate(DateTime SelectedDate)
        {
            var response = new ResponseModel();
            try
            {
                var attend = await _context.GymAttendanceMasters.AnyAsync(x => x.AttendanceDate.Date == SelectedDate.Date);
                if (attend)
                {
                    var attendancedata = await (from gymattendce in _context.GymAttendanceMasters
                                                join userdata in _context.UserMasters
                                                on gymattendce.UserID equals userdata.UserID
                                                where gymattendce.AttendanceDate.Date == SelectedDate.Date
                                                select new AttendanceByDateResponseModel()
                                                {
                                                    AttendanceDate = gymattendce.AttendanceDate,
                                                    CreatedAt = gymattendce.CreatedAt,
                                                    CreatedBy = gymattendce.CreatedBy,
                                                    FirstName = userdata.FirstName,
                                                    GymAttendanceID = gymattendce.GymAttendanceID,
                                                    GymID = gymattendce.GymID,
                                                    IsPresent = gymattendce.IsPresent,
                                                    LastName = userdata.LastName,
                                                    UserID = gymattendce.UserID,
                                                    UpdatedAt = gymattendce.UpdatedAt,
                                                    UpdatedBy = gymattendce.UpdatedBy
                                                }).ToListAsync();

                    response.Status = true;
                    response.Message = "Attendance Fetched Successfully";
                    response.Data = attendancedata;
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
                _ = ex;
                response.Status = false;
                response.Message = "An Error Occur While Fetching AttendanceBy Selected Date";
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
                    var date = await _context.GymAttendanceMasters.AnyAsync(x => x.UserID == InputModel.UserID && x.AttendanceDate == InputModel.AttendanceDate);
                    if (gym && user)
                    {
                        if (InputModel.GymAttendanceID == 0)
                        {
                            if (!date)
                            {
                                var newAttendance = new GymAttendanceMaster()
                                {
                                    GymID = InputModel.GymID,
                                    UserID = InputModel.UserID,
                                    AttendanceDate = InputModel.AttendanceDate,
                                    IsPresent = InputModel.IsPresent,
                                    CreatedAt = DateTime.Now,
                                    CreatedBy = InputModel.AdminID
                                };
                                await _context.GymAttendanceMasters.AddAsync(newAttendance);
                                await _context.SaveChangesAsync();

                                res.Status = true;
                                res.Data = new object();
                                res.Message = "Attendance Added Successfully";
                            }
                            else
                            {
                                res.Data = new object();
                                res.Message = "Today Attendance Already Added";
                                res.Status = false;
                            }
                        }
                        else
                        {
                            var attendance = await _context.GymAttendanceMasters.FirstOrDefaultAsync(x => x.GymAttendanceID == InputModel.GymAttendanceID);
                            if (attendance != null)
                            {
                                attendance.IsPresent = InputModel.IsPresent;
                                attendance.UpdatedAt = DateTime.Now;
                                attendance.UpdatedBy = InputModel.AdminID;

                                _context.GymAttendanceMasters.Update(attendance);
                                await _context.SaveChangesAsync();

                                res.Data = new object();
                                res.Status = true;
                                res.Message = "Attendance Updated Successfully";
                            }
                            else
                            {
                                res.Data = new object();
                                res.Status = false;
                                res.Message = "Attendance not found";
                            }
                        }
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
                _ = ex;
                res.Message = "An Error Occur While Add Attendance";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("GetAllUserAttendance")]
        public async Task<ResponseModel> GetAllUserAttendance(int UserID, DateTime Month)
        {
            var res = new ResponseModel();
            try
            {
                var attendance = await _context.GymAttendanceMasters.Where(x => x.UserID == UserID && x.CreatedAt.Month == Month.Month).ToListAsync();
                if (attendance.Count != 0)
                {
                    res.Data = attendance;
                    res.Status = true;
                    res.Message = "Attendance Fetched Successfully";
                }
                else
                {
                    res.Data = attendance;
                    res.Status = false;
                    res.Message = "Attedance not found for this month";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while fetching attendance.";
                res.Status = false;
            }
            return res;
        }
    }
}
