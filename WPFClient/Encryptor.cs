using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFClient
{
    using System;
    using System.Text;

    public static class Encryptor
    {
        private const byte Key = 0xAA;

        public static string Encrypt(string input)
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(input);
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] ^= Key;
            return Convert.ToBase64String(bytes);
        }

        public static string Decrypt(string base64)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(base64);
                for (int i = 0; i < bytes.Length; i++)
                    bytes[i] ^= Key;
                return System.Text.Encoding.UTF8.GetString(bytes);
            }
            catch   
            {
                return "[DECRYPTION ERROR]";
            }
        }
    }

}
