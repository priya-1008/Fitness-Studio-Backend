using System.Security.Cryptography;
using System.Text;

namespace FitnessStudioBackend.CodeHelpers
{
    public static class CryptoHelper
    {
        #region EncryptData
        public static string EncyptData(string Text)
        {
            var key = Encoding.ASCII.GetBytes("@@CM$Ref^ExpOs#Application^Mon%%");
            var plainText = Text;
            var encryptedData = EncryptStringToBytes(key, plainText);
            string StrPwdFromByte = ByteArrayToString(encryptedData);
            return StrPwdFromByte;
        }

        public static string DecryptData(string Text)
        {
            var key = Encoding.UTF8.GetBytes("@@CM$Ref^ExpOs#Application^Mon%%");
            Byte[] BytePassword = StringToByteArray(Text);
            var decryptedData = DecryptBytesToString(key, BytePassword);
            return (decryptedData);
        }

        #endregion
        static byte[] EncryptStringToBytes(byte[] key, string plainText)
        {
            byte[] encrypted;
            byte[] iv;

            // Create an RijndaelManaged object with the specified key. 
            using (var aes = CreateAes256Algorithm())
            {
                aes.Key = key;

                iv = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76, 0x12, 0x71, 0x20 };

                // Create a encrytor to perform the stream transform.
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, iv);

                // Create the streams used for encryption. 
                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                        // convert stream to bytes
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            return encrypted;
        }

        static Aes CreateAes256Algorithm()
        {
            var aes = Aes.Create();
            aes.KeySize = 256;
            aes.BlockSize = 128;
            return aes;
        }

        #region ByteArrayToString
        static string ByteArrayToString(byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:x2}", b);
            return hex.ToString();
        }
        #endregion

        #region StringToByteArray
        static byte[] StringToByteArray(string hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }
        #endregion

        static string DecryptBytesToString(byte[] key, byte[] data)
        {
            byte[] iv;
            iv = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76, 0x12, 0x71, 0x20 };
            byte[] cipherText = data;

            // Declare the string used to hold the decrypted text. 
            string plaintext;

            // Create an RijndaelManaged object 
            // with the specified key and IV. 
            using (var aes = CreateAes256Algorithm())
            {
                aes.Key = key;
                aes.IV = iv;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                // Create the streams used for decryption. 
                using (var msDecrypt = new MemoryStream(cipherText))
                {
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (var srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream 
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
            return plaintext;
        }
    }
}
