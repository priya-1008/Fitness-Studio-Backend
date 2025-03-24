
using DataModels.DBModels;

namespace FitnessStudioBackend.CodeHelpers
{
    public class Config
    {
        public static string SecretKey = "my_secret_Key_19062003559891258152654789";
        public static string issuer = "https://localhost:7051";
        public static string audience = "http://localhost:4200";
    }

    public class Constants
    {
        public static string S3AccessKey = "DO00KJKXGVG2BXTDQ73P";
        public static string S3SecretKey = "qxNlx91R/9KfKbt943BFDcLZo5DpQR1lRh5aJbp6YAE";
        public static string S3BucketName = "FitnessStudio";
        public static string S3ServiceURL = "https://swami.blr1.digitaloceanspaces.com";
        public static string SupportAttachment = "SupportAttachment/";
        public static string GymLogo = "GymLogo/";
        public static string EquipmentImage = "EquipmentImage/";
        public static string DietThumbnail = "DietThumbnail/";

        public static string GetFileURL(string filename, FileType fileType)
        {
            string url = S3ServiceURL + "/" + S3BucketName;

            try
            {
                switch (fileType)
                {
                    case FileType.SupportAttachment:
                        url += "/" + SupportAttachment;
                        break;
                    case FileType.GymLogo:
                        url += "/" + GymLogo;
                        break;
                    case FileType.EquipmentImage:
                        url += "/" + EquipmentImage;
                        break;
                    case FileType.DietThumbnail:
                        url += "/" + DietThumbnail;
                        break;
                    default:
                        break;
                }

                url += filename;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return url;
        }
    }
}
