using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Net;
using System.Security.Claims;
using System.Text;
using Amazon.S3;
using Amazon.S3.Transfer;
using DataModels.DBModels;
namespace FitnessStudioBackend.CodeHelpers
{
    public static class Common
    {
        public static int GetCurrentUser(ControllerBase controllerBase)
        {
            try
            {
                if (controllerBase.User.HasClaim(c => c.Type == "UserID"))
                {
                    var id = controllerBase.User.Claims.FirstOrDefault(c => c.Type == "UserID")?.Value ?? "0";
                    var UserId = int.Parse(id);
                    return UserId;
                }
                return 0;
            }
            catch (Exception ex)
            {
                _ = ex;
                return 0;
            }
        }

        public static string GetToken(int Userid)
        {
            string key = Config.SecretKey;//Secret key which will be used later during validation    
            var issuer = Config.issuer;  //normally this will be your site URL    

            var audience = Config.audience;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //Create a List of Claims, Keep claims name short    
            var permClaims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("UserID", Userid.ToString())
            };

            var token = new JwtSecurityToken(issuer, //Issure    
                            audience,  //Audience    
                            permClaims,
                            expires: DateTime.Now.AddYears(1),
                            signingCredentials: credentials);
            var jwt_token = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt_token;
        }

        private static Random random = new Random();

        public static string GetRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string GetRandomNumber(int length)
        {
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static bool SendEmail(string toAddress, string subject, string body)
        {
            try
            {
                MailMessage mailMessage = new MailMessage("vatsalmengar@gmail.com", toAddress, subject, body);
                mailMessage.IsBodyHtml = true; // Set to true for HTML content

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");
                smtpClient.Port = 587;
                smtpClient.Credentials = new NetworkCredential("vatsalmengar@gmail.com", "tzgs orvf rhqo hhfq");
                smtpClient.EnableSsl = true;

                smtpClient.Send(mailMessage);

                return true; // Email sent successfully
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false; // Failed to send email
            }
        }

        public static bool IsBase64String(string s)
        {
            try
            {
                byte[] data = Convert.FromBase64String(s);
                return true;
            }
            catch (Exception ex)
            {
                _ = ex;
                return false;
            }
        }

        public static string GetFileExtension(string base64String)
        {
            var data = base64String.Substring(0, 5).ToUpper();

            switch (data)
            {
                case "IVBOR":
                    return ".png";
                case "/9J/4":
                    return ".jpg";
                case "AAAAG":
                    return ".mp4";
                case "AAAAI":
                    return ".mp4";
                case "JVBER":
                    return ".pdf";
                case "AAABA":
                    return ".ico";
                case "UMFYI":
                    return ".rar";
                case "E1XYD":
                    return ".rtf";
                case "U1PKC":
                    return ".txt";
                case "MQOWM":
                case "77U/M":
                    return ".srt";
                case "SUQZA":
                    return ".mp3";
                case "RIFF":
                    return ".webp";
                default:
                    return string.Empty;
            }
        }

        public static async Task<string> UploadMedia(string Base64, FileType fileType)
        {
            var res = "";
            try
            {
                var config = new AmazonS3Config
                {
                    ServiceURL = Constants.S3ServiceURL,
                    ForcePathStyle = true
                };
                string folder = "";

                switch (fileType)
                {
                    case FileType.SupportAttachment:
                        folder = Constants.SupportAttachment;
                        break;
                    //case FileType.ProductCategory:
                    //    folder = Constants.ProductCategory;
                    //    break;
                    //case FileType.AttributeImage:
                    //    folder = Constants.AttributeImage;
                    //    break;
                    //case FileType.ProductImage:
                    //    folder = Constants.ProductImages;
                    //    break;
                    default:
                        break;
                }

                using (var client = new AmazonS3Client(Constants.S3AccessKey, Constants.S3SecretKey, config))
                {

                    try
                    {
                        var stream = new MemoryStream(Convert.FromBase64String(Base64));
                        string filename = DateTime.Now.Ticks + Common.GetFileExtension(Base64);
                        var fileTransferUtility = new TransferUtility(client);
                        var uploadRequest = new TransferUtilityUploadRequest
                        {
                            BucketName = Constants.S3BucketName,
                            InputStream = stream,
                            Key = folder + filename,
                            CannedACL = S3CannedACL.PublicRead,
                            StorageClass = S3StorageClass.Standard
                        };
                        await fileTransferUtility.UploadAsync(uploadRequest);
                        res = Constants.GetFileURL(filename, fileType);
                    }
                    catch (AmazonS3Exception e)
                    {
                        res = e.Message;
                    }
                    catch (Exception e)
                    {
                        res = e.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                res = ex.Message.ToString();
            }
            return res;
        }

        public static async Task<string> UploadMediaWithName(string Base64, FileType fileType, string FileName)
        {
            var res = "";
            try
            {
                var config = new AmazonS3Config
                {
                    ServiceURL = Constants.S3ServiceURL,
                    ForcePathStyle = true
                };
                string folder = "";

                switch (fileType)
                {
                    //case FileType.StudioLogo:
                    //    folder = Constants.StudioLogo;
                    //    break;
                    //case FileType.ProductCategory:
                    //    folder = Constants.ProductCategory;
                    //    break;
                    //case FileType.AttributeImage:
                    //    folder = Constants.AttributeImage;
                    //    break;
                    //case FileType.ProductImage:
                    //    folder = Constants.ProductImages;
                    //    break;
                }

                using (var client = new AmazonS3Client(Constants.S3AccessKey, Constants.S3SecretKey, config))
                {

                    try
                    {
                        var stream = new MemoryStream(Convert.FromBase64String(Base64));
                        string filename = DateTime.Now.Ticks + Common.GetFileExtension(Base64);
                        var fileTransferUtility = new TransferUtility(client);
                        var uploadRequest = new TransferUtilityUploadRequest
                        {
                            BucketName = Constants.S3BucketName,
                            InputStream = stream,
                            Key = folder + "/" + FileName + "/" + filename,
                            CannedACL = S3CannedACL.PublicRead,
                            StorageClass = S3StorageClass.Standard
                        };
                        await fileTransferUtility.UploadAsync(uploadRequest);
                        res = Constants.GetFileURL(filename, fileType);
                    }
                    catch (AmazonS3Exception e)
                    {
                        res = e.Message;
                    }
                    catch (Exception e)
                    {
                        res = e.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                res = ex.Message.ToString();
            }
            return res;
        }
    }
}
