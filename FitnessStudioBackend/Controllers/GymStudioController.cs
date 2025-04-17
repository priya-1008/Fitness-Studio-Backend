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

        [HttpPost("GymAdminDashboard")]
        public async Task<ResponseModel> GymAdminDashboard(FetchGymStudioDashboardInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters
                    .FirstOrDefaultAsync(x => x.UserID == InputModel.UserID && x.UserType == UserType.GymAdmin);

                if (user != null)
                {
                    var totalMember = await _context.GymMembershipMappingMasters
                        .Where(x => x.GymID == InputModel.GymID)
                        .ToListAsync();
                    var totalMembers = totalMember.DistinctBy(x => x.UserID).Count();
                    var totalStaff = await _context.StaffMasters
                        .Where(x => x.GymID == InputModel.GymID)
                        .ToListAsync();

                    var pastYear = DateTime.Now.AddYears(-1);
                    var totalMemberships = await _context.GymMemberShipMasters
                        .Where(x => x.CreatedAt >= pastYear && x.GymID == InputModel.GymID)
                        .CountAsync();

                    var attendance = await _context.GymAttendanceMasters
                        .Where(x => x.GymID == InputModel.GymID && x.AttendanceDate.Date == InputModel.AttendanceDate.Date)
                        .ToListAsync();

                    var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    var sixMonths = Enumerable.Range(0, 6)
                        .Select(offset => currentMonth.AddMonths(offset))
                        .ToList();

                    var membershipSold = await (from mapping in _context.GymMembershipMappingMasters
                                                join membership in _context.GymMemberShipMasters
                                                    on mapping.GymMembershipID equals membership.GymMembershipID
                                                where mapping.CreatedAt.Year == currentMonth.Year &&
                                                      mapping.CreatedAt.Month == currentMonth.Month
                                                group mapping by membership.MembershipTitle into g
                                                select new
                                                {
                                                    MembershipType = g.Key,
                                                    Sold = g.Count()
                                                }).ToListAsync();

                    var finalResult = membershipSold
                        .GroupBy(m => m.MembershipType)
                        .Select(g => new
                        {
                            membershipType = g.Key,
                            months = g.Select(x => new
                            {
                                sold = x.Sold
                            }).FirstOrDefault()
                        }).ToList();

                    var today = DateTime.Now.Date;
                    var response = new DashboardResponse();

                    if (InputModel.DashboardDataEnum == DashboardDataEnum.Weekly)
                    {
                        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                        var weekRanges = Enumerable.Range(0, 4).Select(i => new
                        {
                            Start = startOfWeek.AddDays(-7 * i),
                            End = startOfWeek.AddDays(-7 * i + 7),
                            Label = $"Week {4 - i}"
                        }).Reverse().ToList();

                        var rawData = await _context.GymMembershipMappingMasters
                            .Where(x => x.GymID == InputModel.GymID)
                            .ToListAsync();

                        var revenue = rawData
                            .Where(x => weekRanges.Any(r => x.CreatedAt >= r.Start && x.CreatedAt < r.End))
                            .GroupBy(x => weekRanges.First(r => x.CreatedAt >= r.Start && x.CreatedAt < r.End).Label)
                            .Select(g => new RevenueData
                            {
                                Label = g.Key,
                                Revenue = g.Sum(x => x.PricePaid)
                            })
                            .ToList();
                        response.Revenue = revenue;
                    }
                    else if (InputModel.DashboardDataEnum == DashboardDataEnum.Monthly)
                    {
                        var last6Months = Enumerable.Range(0, 6).Select(i => currentMonth.AddMonths(-i)).ToList();

                        var sixMonthsAgo = last6Months.Last();

                        var data = await _context.GymMembershipMappingMasters
                            .Where(x => x.CreatedAt >= sixMonthsAgo)
                            .ToListAsync();

                        var revenue = data
                            .Where(x => last6Months.Any(m => x.CreatedAt.Year == m.Year && x.CreatedAt.Month == m.Month))
                            .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                            .Select(g => new RevenueData
                            {
                                Label = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                                Revenue = g.Sum(x => x.PricePaid)
                            })
                            .OrderBy(x => x.Label)
                            .ToList();

                        response.Revenue = revenue;
                    }
                    else if (InputModel.DashboardDataEnum == DashboardDataEnum.Yearly)
                    {
                        var currentYear = today.Year;
                        var last3Years = Enumerable.Range(0, 3).Select(i => currentYear - i).ToList();

                        var revenue = await _context.GymMembershipMappingMasters
                            .Where(x => last3Years.Contains(x.CreatedAt.Year))
                            .GroupBy(x => x.CreatedAt.Year)
                            .Select(g => new RevenueData
                            {
                                Label = g.Key.ToString(),
                                Revenue = g.Sum(x => x.PricePaid)
                            })
                            .OrderBy(x => x.Label)
                            .ToListAsync();

                        response.Revenue = revenue;
                    }

                    var dashboardStats = new
                    {
                        TotalMembers = totalMembers,
                        TotalStaff = totalStaff.Count,
                        TotalMembership = totalMemberships,
                        Attendance = attendance,
                        Membership = finalResult,
                        Revenue = response.Revenue
                    };

                    res.Status = true;
                    res.Message = "Dashboard stats fetched successfully";
                    res.Data = dashboardStats;
                }
                else
                {
                    res.Status = false;
                    res.Message = "Not a valid User";
                    res.Data = new object();
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Dashboard Details";
            }
            return res;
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
                        var membership = await _context.GymMemberShipMasters.FirstOrDefaultAsync(x => x.GymMembershipID == InputModel.GymMembershipID);
                        if (membership == null)
                        {
                            res.Status = false;
                            res.Message = "Invalid Membership Type Selected";
                            res.Data = new object();
                            return res;
                        }
                        var newMember = new UserMaster()
                        {
                            FirstName = InputModel.FirstName,
                            LastName = InputModel.LastName,
                            Password = CryptoHelper.EncyptData(InputModel.Password),
                            PhoneNo = InputModel.PhoneNo,
                            Email = InputModel.Email,
                            UserType = UserType.Member,
                            CreatedBy = InputModel.UserID,
                            CreatedAt = DateTime.Now
                        };

                        await _context.UserMasters.AddAsync(newMember);
                        await _context.SaveChangesAsync();

                        if (newMember.UserID != 0)
                        {
                            var memberMap = new GymMembershipMappingMaster()
                            {
                                UserID = newMember.UserID,
                                MembershipStartDate = InputModel.MembershipStartDate,
                                MembershipEndDate = InputModel.MembershipStartDate.AddMonths(membership.Duration),
                                PricePaid = InputModel.PricePaid,
                                PricePaidDate = InputModel.PricePaidDate,
                                GymID = InputModel.GymID,
                                GymMembershipID = InputModel.GymMembershipID
                            };
                            await _context.GymMembershipMappingMasters.AddAsync(memberMap);
                            await _context.SaveChangesAsync();

                            res.Status = true;
                            res.Data = new object();
                            res.Message = "New Member Added Successfully";
                        }
                        else
                        {
                            res.Status = false;
                            res.Data = new object();
                            res.Message = "Invalid UserID";
                        }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid Admin";
                        res.Status = false;
                    }
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Adding New Member Details";
            }
            return res;
        }

        [HttpGet("DeleteMember/")]
        public async Task<ResponseModel> DeleteMember(int userId)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.FirstOrDefaultAsync(x => x.UserID == userId);
                if (user != null)
                {
                    var membership = await _context.GymMembershipMappingMasters.FirstOrDefaultAsync(x => x.UserID == userId);
                    if (membership != null)
                    {
                        _context.GymMembershipMappingMasters.Remove(membership);
                    }
                    var memberAttend = await _context.GymAttendanceMasters.FirstOrDefaultAsync(x => x.UserID == userId);
                    if (memberAttend != null)
                    {
                        _context.GymAttendanceMasters.Remove(memberAttend);
                    }
                    var diet = await _context.DietUserMappingMasters.FirstOrDefaultAsync(x => x.UserID == userId);
                    if (diet != null)
                    {
                        _context.DietUserMappingMasters.Remove(diet);
                    }
                    var workout = await _context.GymWorkoutMappingMasters.FirstOrDefaultAsync(x => x.UserID == userId);
                    if (workout != null)
                    {
                        _context.GymWorkoutMappingMasters.Remove(workout);
                    }
                    _context.UserMasters.Remove(user);
                    await _context.SaveChangesAsync();

                    res.Status = true;
                    res.Data = new object();
                    res.Message = "User Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No User Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Member Details";
            }
            return res;
        }

        [HttpGet("GetAllGymDetails")]
        public async Task<ResponseModel> GetAllGymDetails()
        {
            var response = new ResponseModel();
            try
            {
                var gymList = await (from gymdata in _context.GymStudioMasters
                                     join user in _context.UserMasters
                                     on gymdata.UserID equals user.UserID
                                     join gymsubscription in _context.GymSubscriptionMasters
                                     on gymdata.GymID equals gymsubscription.GymID
                                     join subscriptiondata in _context.SubscriptionMasters
                                     on gymsubscription.SubscriptionID equals subscriptiondata.SubscriptionID
                                     where gymsubscription.SubscriptionStartDate == (
                                         _context.GymSubscriptionMasters
                                         .Where(g => g.GymID == gymdata.GymID)
                                         .Max(g => g.SubscriptionStartDate)
                                     ) // Select only the latest subscription
                                     select new FetchGymStudioListResponseModel()
                                     {
                                         Email = user.Email,
                                         FirstName = user.FirstName,
                                         GymAddress = gymdata.GymAddress,
                                         GymContactNo = gymdata.GymContactNo,
                                         GymEmail = gymdata.GymEmail,
                                         GymLogo = gymdata.GymLogo,
                                         GymID = gymdata.GymID,
                                         GymName = gymdata.GymName,
                                         IsActive = gymdata.IsActive,
                                         LastName = user.LastName,
                                         PhoneNo = user.PhoneNo,
                                         PricePaid = gymsubscription.PricePaid,
                                         SubscriptionEndDate = gymsubscription.SubscriptionEndDate,
                                         SubscriptionID = subscriptiondata.SubscriptionID,
                                         SubscriptionStartDate = gymsubscription.SubscriptionStartDate,
                                         SubscriptionTitle = subscriptiondata.SubscriptionTitle,
                                         UserID = user.UserID
                                     }).ToListAsync();

                if (gymList.Count != 0)
                {
                    response.Status = true;
                    response.Message = "Gym Details Fetched Successfully";
                    response.Data = gymList;
                }
                else
                {
                    response.Status = false;
                    response.Data = new List<FetchGymStudioListResponseModel>();
                    response.Message = "No Gyms Data Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                response.Status = false;
                response.Message = "An Error Occurred While Fetching Gym/Studio Details";
            }
            return response;
        }

        [HttpPost("AddStaffMember")]
        public async Task<ResponseModel> AddStaffMember(AddStaffMemberInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var admin = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.AdminID);
                if (admin)
                {
                    var existingstaff = await _context.UserMasters.AnyAsync(x => x.PhoneNo == InputModel.StaffPhoneNumber);
                    if (!existingstaff)
                    {
                        var newstaff = new UserMaster()
                        {
                            UserType = UserType.GymStaff,
                            Email = InputModel.StaffEmail,
                            FirstName = InputModel.StaffFirstName,
                            LastName = InputModel.StaffLastName,
                            Password = CryptoHelper.EncyptData(InputModel.StaffPassword),
                            PhoneNo = InputModel.StaffPhoneNumber,
                            CreatedAt = DateTime.Now,
                            CreatedBy = InputModel.AdminID
                        };

                        await _context.UserMasters.AddAsync(newstaff);
                        await _context.SaveChangesAsync();

                        if (newstaff.UserID != 0)
                        {
                            var staff = new StaffMaster()
                            {
                                GymID = InputModel.GymID,
                                UserID = newstaff.UserID,
                                StaffType = InputModel.StaffType,
                                CreatedAt = DateTime.Now,
                                CreatedBy = InputModel.AdminID
                            };
                            await _context.StaffMasters.AddAsync(staff);
                            await _context.SaveChangesAsync();

                            res.Data = new object();
                            res.Message = "Staff Member Added Successfully";
                            res.Status = true;
                        }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Already Staff Member Exists from this Phone Number";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid Admin";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Adding New Staff Member Details";
            }
            return res;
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
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Adding Gym/Studio Details";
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
                        res.Data = new object();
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

        [HttpGet("DeleteGymDetails/")]
        public async Task<ResponseModel> DeleteGymFromGymId(int gymId)
        {
            var res = new ResponseModel();
            try
            {
                var gym = await _context.GymStudioMasters.FirstOrDefaultAsync(x => x.GymID == gymId);
                if (gym != null)
                {
                    _context.GymStudioMasters.Remove(gym);
                    await _context.SaveChangesAsync();

                    res.Status = true;
                    res.Data = new object();
                    res.Message = "Gym Deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "No Gym Found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Updating Gym/Studio Details";
            }
            return res;
        }

        [HttpPost("AddNewOrUpdateRoles")]
        public async Task<ResponseModel> AddNewOrUpdateRoles(AddOrUpdateRolesInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var admin = Common.GetCurrentUser(this);
                if (admin != 0)
                {
                    var user = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.UserID);
                    if (user)
                    {
                        foreach (var item in InputModel.RolesInputModels)
                        {
                            var existingrole = await _context.StaffRoleAccessMasters.FirstOrDefaultAsync(x => x.StaffRoleID == item.StaffRoleID);
                            if (existingrole != null)
                            {
                                existingrole.ModuleLists = item.ModuleList;
                                existingrole.ModuleAccessView = item.ModuleAccesssView;
                                existingrole.UpdatedBy = admin;
                                existingrole.UpdatedAt = DateTime.Now;

                                _context.StaffRoleAccessMasters.Update(existingrole);
                                await _context.SaveChangesAsync();
                            }
                            else
                            {
                                var newrole = new StaffRoleAccessMaster()
                                {
                                    ModuleLists = item.ModuleList,
                                    ModuleAccessView = item.ModuleAccesssView,
                                    UserID = InputModel.UserID,
                                    CreatedAt = DateTime.Now,
                                    CreatedBy = admin,
                                };
                                await _context.AddAsync(newrole);
                                await _context.SaveChangesAsync();
                            }
                        }

                        res.Status = true;
                        res.Data = new object();
                        res.Message = "Roles Updated Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Invalid Selected User";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Admin not found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Adding or Updating Role Details";
            }
            return res;
        }

        [HttpGet("GetAllRolesFrom/{UserID:int}")]
        public async Task<ResponseModel> GetAllRolesFrom(int UserID)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == UserID);
                if (user)
                {
                    var roles = await _context.StaffRoleAccessMasters.Where(x => x.UserID == UserID).ToListAsync();
                    if (roles.Count() != 0)
                    {
                        res.Status = true;
                        res.Message = "Roles Fetched Successfully";
                        res.Data = roles;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Roles not found";
                    }
                }
                else
                {
                    res.Status = false;
                    res.Message = "User not found";
                    res.Data = new object();
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Role Details";
            }
            return res;
        }

        [HttpGet("GetAccessFromModuleType/")]
        public async Task<ResponseModel> GetAccessFromModuleType(int UserID, ModuleLists ModuleLists)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == UserID);
                if (user)
                {
                    var access = await _context.StaffRoleAccessMasters.FirstOrDefaultAsync(x => x.UserID == UserID && x.ModuleLists == ModuleLists);
                    if (access != null)
                    {
                        res.Status = true;
                        res.Message = "Access Fetched Successfully";
                        res.Data = access;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Access not found";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "User not found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Fetching Access From Module Type Details";
            }
            return res;
        }

        [HttpGet("DeleteRoleFrom/{StaffRoleID:int}")]
        public async Task<ResponseModel> DeleteRoleFrom(int StaffRoleID)
        {
            var res = new ResponseModel();
            try
            {
                var role = await _context.StaffRoleAccessMasters.FirstOrDefaultAsync(x => x.StaffRoleID == StaffRoleID);
                if (role != null)
                {
                    _context.StaffRoleAccessMasters.Remove(role);
                    await _context.SaveChangesAsync();
                    res.Message = "Role Deleted Successfully";
                    res.Status = true;
                    res.Data = new object();
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Role not found";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occurred While Deleting Role Details";
            }
            return res;
        }

        [HttpGet("DeleteStaffMember")]
        public async Task<ResponseModel> DeleteStaffMember(int UserID)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.FirstOrDefaultAsync(x => x.UserID == UserID);
                if (user != null)
                {
                    var staffdetails = await _context.StaffMasters.FirstOrDefaultAsync(x => x.UserID == UserID);
                    if (staffdetails != null)
                    {
                        _context.StaffMasters.Remove(staffdetails);
                    }
                    var roles = await _context.StaffRoleAccessMasters.Where(x => x.UserID == UserID).ToListAsync();
                    if (roles.Count != 0)
                    {
                        _context.StaffRoleAccessMasters.RemoveRange(roles);
                    }
                    _context.UserMasters.Remove(user);
                    await _context.SaveChangesAsync();

                    res.Data = new object();
                    res.Status = true;
                    res.Message = "Staff Member deleted Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Staff Member Selected";
                    res.Status = false;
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

        [HttpPost("UpdateStaffDetails")]
        public async Task<ResponseModel> UpdateStaffDetails(UpdateStaffDetailsInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var admin = await _context.UserMasters.AnyAsync(x => x.UserID == InputModel.AdminID);
                if (admin)
                {
                    var staffuser = await _context.UserMasters.FirstOrDefaultAsync(x => x.UserID == InputModel.UserID);
                    if (staffuser != null)
                    {
                        staffuser.FirstName = InputModel.FirstName;
                        staffuser.LastName = InputModel.LastName;
                        staffuser.Password = CryptoHelper.EncyptData(InputModel.Password);

                        _context.UserMasters.Update(staffuser);
                        await _context.SaveChangesAsync();

                        var staff = await _context.StaffMasters.FirstOrDefaultAsync(x => x.StaffID == InputModel.StaffID);

                        res.Data = new object();
                        res.Status = true;
                        res.Message = "Staff Updated Successfully";
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Invalid Staff Selected";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Admin ID";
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
    }
}
