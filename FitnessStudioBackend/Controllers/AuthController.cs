using DataModels;
using DataModels.DBModels;
using DataModels.IOModels;
using FitnessStudioBackend.CodeHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;

namespace FitnessStudioBackend.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        public readonly FitnessStudioDBContext _context;
        public AuthController(FitnessStudioDBContext context)
        {
            this._context = context;
        }

        [HttpPost("SuperAdminDashboard")]
        public async Task<ResponseModel> SuperAdminDashboard(SuperAdminInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                var user = await _context.UserMasters.FirstOrDefaultAsync(x => x.UserID == InputModel.UserID && x.UserType == UserType.SuperAdmin);
                if (user != null)
                {

                    var totalSubtypes = await _context.SubscriptionMasters.CountAsync();
                    var activeStudio = await _context.GymStudioMasters.CountAsync(u => u.IsActive);
                    var totalSupportTicket = await _context.SupportMasters.CountAsync();

                    var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    var sixMonths = Enumerable.Range(0, 6)
                        .Select(offset => currentMonth.AddMonths(offset))
                        .ToList();


                    var subscriptionsSold = await (from studio in _context.GymSubscriptionMasters
                                                   join subscription in _context.SubscriptionMasters
                                                       on studio.SubscriptionID equals subscription.SubscriptionID
                                                   where studio.CreatedAt.Year == currentMonth.Year &&
                                                         studio.CreatedAt.Month == currentMonth.Month
                                                   group studio by subscription.SubscriptionTitle into g
                                                   select new
                                                   {
                                                       SubscriptionType = g.Key,
                                                       Sold = g.Count()
                                                   }).ToListAsync();

                    var finalResult = subscriptionsSold
                        .GroupBy(m => m.SubscriptionType)
                        .Select(g => new
                        {
                            subscriptionType = g.Key,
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

                        var rawData = await _context.GymSubscriptionMasters.ToListAsync();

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

                        var data = await (from mapping in _context.GymMembershipMappingMasters
                                          join gym in _context.GymSubscriptionMasters
                                              on mapping.GymID equals gym.GymID
                                          join subscription in _context.GymSubscriptionMasters
                                              on gym.SubscriptionID equals subscription.SubscriptionID
                                          where mapping.CreatedAt >= sixMonthsAgo
                                          select new
                                          {
                                              mapping.CreatedAt,
                                              mapping.PricePaid
                                          }).ToListAsync();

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

                        var revenue = await _context.GymSubscriptionMasters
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
                    var dashboard = new
                    {
                        TotalSubTypes = totalSubtypes,
                        ActiveStudio = activeStudio,
                        SupportTicket = totalSupportTicket,
                        Subscription = finalResult,
                        Revenue = response.Revenue
                    };

                    res.Data = dashboard;
                    res.Status = true;
                    res.Message = "Dashboard Details Fetch Successfully";
                }
                else
                {
                    res.Data = new object();
                    res.Status = false;
                    res.Message = "Invalid User";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error To Display Super Admin Dashboard";
            }
            return res;
        }

        [HttpGet("Test")]
        [AllowAnonymous]
        public IActionResult Test()
        {
            return Ok("Testing Done");
        }

        [AllowAnonymous]
        [HttpGet("GetTempToken")]
        public string GetTempToken(int UserID)
        {
            return Common.GetToken(UserID);
        }

        [AllowAnonymous]
        [HttpPost("EncryptData")]
        public string GetEncryptedData(string PlainText)
        {
            return CryptoHelper.EncyptData(PlainText);
        }

        [AllowAnonymous]
        [HttpPost("DecryptData")]
        public string GetDecryptedData(string CipherText)
        {
            return CryptoHelper.DecryptData(CipherText);
        }

        [AllowAnonymous]
        [HttpPost("Signup")]
        public async Task<ResponseModel> Signup(SignupInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(InputModel.Email))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper email";
                    res.Status = false;
                    return res;
                }
                if (string.IsNullOrEmpty(InputModel.PhoneNo))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper Phone No";
                    res.Status = false;
                    return res;
                }
                if (string.IsNullOrEmpty(InputModel.Password))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper password";
                    res.Status = false;
                    return res;
                }
                if (string.IsNullOrEmpty(InputModel.FirstName) || string.IsNullOrEmpty(InputModel.LastName))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper value";
                    res.Status = false;
                    return res;
                }
                var existinguser = await _context.UserMasters.AnyAsync(x => x.Email.ToLower().Trim() == InputModel.Email.ToLower().Trim()
                                                                    || x.PhoneNo.ToLower().Trim() == InputModel.PhoneNo.ToLower().Trim());
                if (existinguser)
                {
                    res.Data = new object();
                    res.Message = "Already User Exists From Phone number or Email";
                    res.Status = false;
                    return res;
                }

                //await _context.Database.ExecuteSqlInterpolatedAsync
                //($@"EXEC Signup 
                //@FirstName = {InputModel.FirstName}, 
                //@LastName = {InputModel.LastName}, 
                //@PhoneNo = {InputModel.PhoneNo},
                //@Email = {InputModel.Email}, 
                //@Password = {CryptoHelper.EncyptData(InputModel.Password)}, 
                //@UserType = {0}, 
                //@CreatedAt = {DateTime.Now}");

                var InputData = JsonConvert.DeserializeObject<UserMaster>(JsonConvert.SerializeObject(InputModel)) ?? new();
                InputData.Email = InputData.Email;
                InputData.PhoneNo = InputData.PhoneNo;
                InputData.FirstName = InputData.FirstName;
                InputData.LastName = InputData.LastName;
                InputData.Password = CryptoHelper.EncyptData(InputData.Password);
                InputData.CreatedAt = DateTime.Now;
                InputData.UserType = UserType.SuperAdmin;
                await _context.UserMasters.AddAsync(InputData);
                await _context.SaveChangesAsync();

                var UserData = _context.UserMasters.FirstOrDefault(b => b.Email == InputData.Email);

                var user = await _context.UserMasters.FirstOrDefaultAsync(x => x.PhoneNo.ToLower() == InputModel.PhoneNo.ToLower());

                var loginResponseData = JsonConvert.DeserializeObject<SignupResponseModel>(JsonConvert.SerializeObject(user));
                loginResponseData!.Token = Common.GetToken(loginResponseData.UserID);
                if (loginResponseData is not null)
                {
                    res.Status = true;
                    res.Message = "Signup success !!";
                    res.Data = loginResponseData;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Signup Failed";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An Exception Occur While Signup";
                res.Status = false;
            }
            return res;
        }

        [AllowAnonymous]
        [HttpPost("SuperAdminLogin")]
        public async Task<ResponseModel> SuperAdminLogin(LoginInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(InputModel.PhoneNo))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper Phone Number";
                    res.Status = false;
                    return res;
                }
                if (string.IsNullOrEmpty(InputModel.Password))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper password";
                    res.Status = false;
                    return res;
                }
                var password = CryptoHelper.EncyptData(InputModel.Password);
                //var user = await _context.UserMasters
                //.FromSqlInterpolated($@"EXEC SuperAdminLogin 
                //@PhoneNo = {InputModel.PhoneNo}, 
                //@Password = {CryptoHelper.EncryptData(InputModel.Password)}").ToListAsync();

                var userdata = await _context.UserMasters.FirstOrDefaultAsync(x => x.PhoneNo == InputModel.PhoneNo && x.UserType == UserType.SuperAdmin);
                if (userdata != null)
                {

                    //if (user.Count() != 0)
                    //{
                    //var userdata = user.First();
                    //if (userdata != null)
                    //{
                    InputModel.Password = password;
                    if (userdata.PhoneNo == InputModel.PhoneNo && userdata.Password == InputModel.Password)
                    {
                        var loginResponseData = JsonConvert.DeserializeObject<SignupResponseModel>(JsonConvert.SerializeObject(userdata));
                        loginResponseData!.Token = Common.GetToken(loginResponseData.UserID);

                        res.Status = true;
                        res.Message = "Login successful!";
                        res.Data = loginResponseData;
                    }

                    else
                    {
                        res.Status = false;
                        res.Message = "Password Is Wrong!";
                        res.Data = new object();
                    }

                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Credentials";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An error occurred while logging in";
            }
            return res;
        }

        [HttpPost("AddNewGymStudio")]
        public async Task<ResponseModel> AddNewGymStudio(AddGymStudioInputModelForSuperAdmin inputModel)
        {
            var res = new ResponseModel();
            try
            {
                var dateTime = DateTime.Now;
                var user = await _context.UserMasters.AnyAsync(x => x.UserID == inputModel.AdminID);
                if (user)
                {
                    var phoneNo = await _context.UserMasters.AnyAsync(x => x.PhoneNo.ToLower().Trim() == inputModel.PhoneNo);
                    if (phoneNo)
                    {
                        res.Status = false;
                        res.Message = "Already This Number Exists";
                        res.Data = new object();
                        return res;
                    }
                    var subscription = await _context.SubscriptionMasters.AnyAsync(x => x.SubscriptionID == inputModel.SubscriptionID);
                    if (!subscription)
                    {
                        res.Status = false;
                        res.Message = "Subscription not properly selected";
                        res.Data = new object();
                        return res;
                    }
                    var newUser = new UserMaster()
                    {
                        FirstName = inputModel.FirstName,
                        LastName = inputModel.LastName,
                        Password = CryptoHelper.EncyptData(inputModel.Password),
                        PhoneNo = inputModel.PhoneNo,
                        UserType = UserType.GymAdmin,
                        Email = inputModel.Email,
                        CreatedBy = inputModel.AdminID,
                        CreatedAt = dateTime
                    };
                    await _context.UserMasters.AddAsync(newUser);
                    await _context.SaveChangesAsync();

                    if (newUser.UserID != 0)
                    {
                        var subscriptiondetails = await _context.SubscriptionMasters.FirstOrDefaultAsync(x => x.SubscriptionID == inputModel.SubscriptionID);
                        if (subscriptiondetails != null)
                        {
                            var studiologo = await Common.UploadMediaWithName(inputModel.GymLogo, FileType.GymLogo, inputModel.GymName.Trim());
                            var studio = new GymStudioMaster()
                            {
                                UserID = newUser.UserID,
                                GymName = inputModel.GymName,
                                GymContactNo = inputModel.GymContactNo,
                                GymEmail = inputModel.GymEmail,
                                GymLogo = studiologo,
                                GymAddress = inputModel.GymAddress,
                                IsActive = true,
                                CreatedAt = dateTime,
                                CreatedBy = newUser.UserID
                            };

                            await _context.GymStudioMasters.AddAsync(studio);
                            await _context.SaveChangesAsync();

                            var subscriptionentry = new GymSubscriptionMaster()
                            {
                                GymID = studio.GymID,
                                SubscriptionStartDate = inputModel.SubscriptionStartDate,
                                SubscriptionEndDate = inputModel.SubscriptionStartDate.AddMonths(subscriptiondetails.Duration),
                                SubscriptionID = subscriptiondetails.SubscriptionID,
                                CreatedAt = dateTime,
                                PricePaid = inputModel.PaidPrice,
                                CreatedBy = inputModel.AdminID,
                            };
                            await _context.GymSubscriptionMasters.AddAsync(subscriptionentry);
                            await _context.SaveChangesAsync();
                        }

                        res.Data = new object();
                        res.Message = "New Gym Studio Added Successfully";
                        res.Status = true;
                    }
                }
                else
                {
                    res.Status = false;
                    res.Data = new object();
                    res.Message = "Invalid Admin!!";
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An Error Occur While Adding New Studio or Gym";
            }
            return res;
        }

        [AllowAnonymous]
        [HttpPost("GymAdminLogin")]
        public async Task<ResponseModel> GymAdminLogin(LoginInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(InputModel.PhoneNo))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper Phone Number";
                    res.Status = false;
                    return res;
                }
                if (string.IsNullOrEmpty(InputModel.Password))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper password";
                    res.Status = false;
                    return res;
                }
                var password = CryptoHelper.EncyptData(InputModel.Password);
                //var user = await _context.UserMasters
                //.FromSqlInterpolated($@"EXEC GymAdminLogin 
                //@PhoneNo = {InputModel.PhoneNo}, 
                //@Password = {CryptoHelper.EncyptData(InputModel.Password)}").ToListAsync();
                //if (user.Count() != 0)
                //{
                //    var userdata = user.First();
                var userdata = await _context.UserMasters.FirstOrDefaultAsync(x => x.PhoneNo == InputModel.PhoneNo && x.UserType == UserType.GymAdmin);
                if (userdata != null)
                {
                    InputModel.Password = password;
                    if (userdata.PhoneNo == InputModel.PhoneNo && userdata.Password == InputModel.Password)
                    {
                        var loginResponseData = JsonConvert.DeserializeObject<AdminLoginResponseModel>(JsonConvert.SerializeObject(userdata));
                        loginResponseData!.Token = Common.GetToken(loginResponseData.UserID);
                        var gymdata = await _context.GymStudioMasters.FirstOrDefaultAsync(x => x.UserID == loginResponseData.UserID);
                        if (gymdata != null)
                        {
                            loginResponseData.GymDetails = gymdata;
                        }
                        else
                        {
                            loginResponseData.GymDetails = new GymStudioMaster();
                        }

                        res.Status = true;
                        res.Message = "Login successful!";
                        res.Data = loginResponseData;
                    }
                    else
                    {
                        res.Status = false;
                        res.Message = "Password Is Wrong!";
                        res.Data = new object();
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Credentials";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An error occurred while logging in";
            }
            return res;
        }

        [AllowAnonymous]
        [HttpPost("GymStaffLogin")]
        public async Task<ResponseModel> GymStaffLogin(LoginInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(InputModel.PhoneNo))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper Phone Number";
                    res.Status = false;
                    return res;
                }
                if (string.IsNullOrEmpty(InputModel.Password))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper password";
                    res.Status = false;
                    return res;
                }
                //var user = await _context.UserMasters
                //.FromSqlInterpolated($@"EXEC GymStaffLogin 
                //@PhoneNo = {InputModel.PhoneNo}, 
                //@Password = {CryptoHelper.EncyptData(InputModel.Password)}").ToListAsync();
                //if (user.Count() != 0)
                //{
                //    var userdata = user.First();
                var userdata = await _context.UserMasters.FirstOrDefaultAsync(x => x.PhoneNo == InputModel.PhoneNo && x.UserType == UserType.GymStaff);
                if (userdata != null)
                {
                    var password = CryptoHelper.EncyptData(InputModel.Password);
                    if (userdata.Password == password)
                    {
                        var loginResponseData = JsonConvert.DeserializeObject<StaffLoginResponseModel>(JsonConvert.SerializeObject(userdata));
                        loginResponseData!.Token = Common.GetToken(loginResponseData.UserID);
                        var staff = await _context.StaffMasters.FirstOrDefaultAsync(x => x.UserID == userdata.UserID);
                        if (staff != null)
                        {
                            var gymdata = await _context.GymStudioMasters.FirstOrDefaultAsync(x => x.GymID == staff.GymID);
                            if (gymdata != null)
                            {
                                loginResponseData.GymDetails = gymdata;
                            }
                            else
                            {
                                loginResponseData.GymDetails = new GymStudioMaster();
                            }
                            var roles = await _context.StaffRoleAccessMasters.Where(x => x.UserID == userdata.UserID).ToListAsync();
                            loginResponseData.Roles = roles;
                        }
                        res.Status = true;
                        res.Message = "Login successful!";
                        res.Data = loginResponseData;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Wrong Password. Please check your password";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Credentials";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An error occurred while logging in";
            }
            return res;
        }

        [AllowAnonymous]
        [HttpPost("GymMemberLogin")]
        public async Task<ResponseModel> GymMemberLogin(LoginInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(InputModel.PhoneNo))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper Phone Number";
                    res.Status = false;
                    return res;
                }
                if (string.IsNullOrEmpty(InputModel.Password))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper password";
                    res.Status = false;
                    return res;
                }
                //var user = await _context.UserMasters
                //.FromSqlInterpolated($@"EXEC GymMemberLogin 
                //@PhoneNo = {InputModel.PhoneNo}, 
                //@Password = {CryptoHelper.EncyptData(InputModel.Password)}").ToListAsync();
                //if (user.Count() != 0)
                //{
                //    var userdata = user.First();
                var userdata = await _context.UserMasters.FirstOrDefaultAsync(x => x.PhoneNo == InputModel.PhoneNo && x.UserType == UserType.Member);
                if (userdata != null)
                {
                    var password = CryptoHelper.EncyptData(InputModel.Password);
                    if (userdata.Password == password)
                    {
                        var loginResponseData = JsonConvert.DeserializeObject<SignupResponseModel>(JsonConvert.SerializeObject(userdata));
                        loginResponseData!.Token = Common.GetToken(loginResponseData.UserID);

                        res.Status = true;
                        res.Message = "Login successful!";
                        res.Data = loginResponseData;
                    }
                    else
                    {
                        res.Data = new object();
                        res.Status = false;
                        res.Message = "Wrong Password. Please Check your Password";
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Invalid Credentials";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Status = false;
                res.Message = "An error occurred while logging in";
            }
            return res;
        }

        [AllowAnonymous]
        [HttpPost("SendOTP")]
        public async Task<ResponseModel> SendOTP(SendOTPInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(InputModel.PhoneNo))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper Phone Number";
                    res.Status = false;
                    return res;
                }
                var existingemail = await _context.UserMasters.AnyAsync(x => x.PhoneNo.ToLower() == InputModel.PhoneNo.ToLower());
                if (existingemail)
                {
                    var datetime = DateTime.Now;
                    var otp = Common.GetRandomNumber(4);

                    //var sendotp = await _context.AuthOTPMasters.FromSqlInterpolated($@"EXEC SendOTP 
                    //@PhoneNo = {InputModel.PhoneNo}, 
                    //@OTP = {otp}, 
                    //@IsValidTill = {DateTime.Now.AddMinutes(30)}, 
                    //@CreatedAt = {DateTime.Now}")
                    //.ToListAsync();

                    var sendotp = new AuthOTPMaster()
                    {
                        PhoneNo = InputModel.PhoneNo,
                        OTP = otp,
                        IsValidTill = DateTime.Now.AddMinutes(30),
                        CreatedAt = datetime
                    };
                    await _context.AuthOTPMasters.AddAsync(sendotp);
                    await _context.SaveChangesAsync();
                    if (sendotp != null)
                    {
                        res.Data = sendotp;
                        res.Message = "OTP Sent Successfully";
                        res.Status = true;

                        //var otpdata = sendotp.First();
                        //var message = "";
                        //if (sendmail)
                        //{
                        // }
                        // else
                        // {
                        //     res.Data = otpdata;
                        //     res.Message = "Unable to Send OTP";
                        //     res.Status = false;
                        // }
                    }
                    else
                    {
                        res.Data = new object();
                        res.Message = "Unable to Generate OTP";
                        res.Status = false;
                    }
                }
                else
                {
                    res.Data = new object();
                    res.Message = "This Number Doesn't Exists as User";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An Error Occurred While Sending OTP";
                res.Status = false;
            }
            return res;
        }

        [AllowAnonymous]
        [HttpPost("VerifyOTP")]
        public async Task<ResponseModel> VerifyOTP(VerifyOTPInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(InputModel.OTP))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper OTP";
                    res.Status = false;
                    return res;
                }
                var datetime = DateTime.Now;
                //var verifyotp = await _context.Database.
                //ExecuteSqlInterpolatedAsync($@"EXEC VerifyOTP 
                //    @AuthOTPID = {InputModel.AuthOTPID}, 
                //    @OTP = {InputModel.OTP}, 
                //    @IsValidTill = {DateTime.Now}");

                var verifyotp = await _context.AuthOTPMasters.FirstOrDefaultAsync(x => x.AuthOTPID == InputModel.AuthOTPID && x.IsUsed == false
                && x.IsValidTill > DateTime.Now && x.OTP == InputModel.OTP);
                if (verifyotp != null)
                {
                    verifyotp.IsUsed = true;
                    _context.AuthOTPMasters.Update(verifyotp);
                    await _context.SaveChangesAsync();

                    res.Data = new object();
                    res.Message = "OTP Verification Done Successfully";
                    res.Status = true;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "OTP Already Used or Not Valid";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An Error Occurred While Verifying OTP";
                res.Status = false;
            }
            return res;
        }

        [AllowAnonymous]
        [HttpPost("UpdatePassword")]
        public async Task<ResponseModel> UpdatePassword(ChangePasswordInputModel InputModel)
        {
            var res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(InputModel.Password))
                {
                    res.Data = new object();
                    res.Message = "Please Enter proper password";
                    res.Status = false;
                    return res;
                }
                var password = CryptoHelper.EncyptData(InputModel.Password);
                //var changepassword = await _context.UserMasters
                //.FromSqlInterpolated($@"EXEC UpdatePassword 
                //@PhoneNo = {InputModel.PhoneNo}, 
                //@Password = {password}")
                //.ToListAsync();
                var changePassword = _context.UserMasters.FirstOrDefault(x => x.PhoneNo.ToLower() == InputModel.PhoneNo.Trim().ToLower());
                if (changePassword != null)
                {
                    changePassword.Password = CryptoHelper.EncyptData(InputModel.Password);
                    _context.UserMasters.Update(changePassword);
                    await _context.SaveChangesAsync();

                    res.Data = new object();
                    res.Message = "Password Changed Successfully";
                    res.Status = true;
                }
                else
                {
                    res.Data = new object();
                    res.Message = "Unable to find user with this Email";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An Error Occurred While Changing Password";
                res.Status = false;
            }
            return res;
        }

        [HttpGet("GetAllUsers")]
        public async Task<ResponseModel> GetAllUsers()
        {
            var res = new ResponseModel();
            try
            {
                var getallusers = await _context.UserMasters.ToListAsync();
                if (getallusers.Count() != 0)
                {
                    res.Data = getallusers;
                    res.Message = "Users Fetched Successfully";
                    res.Status = true;
                }
                else
                {
                    res.Data = new List<UserMaster>();
                    res.Message = "Users not found";
                    res.Status = false;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                res.Message = "An error occurred while Fetch Users.";
                res.Status = false;
            }
            return res;
        }
    }
}
