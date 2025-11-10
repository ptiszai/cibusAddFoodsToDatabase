
using System.Text;
using System.Security.Cryptography;

namespace cibusAddFoodsToDatabase.core
{
    public partial class HelperFunctions
    {
        //-----------------------------------------------------
        static public string GetMd5Hash(string input)
        {
            MD5 md5Hash = MD5.Create();
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }

        //-----------------------------------------------------
        // Verify a hash against a string.
        static public bool VerifyMd5Hash(string input, string hash)
        {
            MD5 md5Hash = MD5.Create();
            // Hash the input.
            string hashOfInput = GetMd5Hash(input);

            // Create a StringComparer an compare the hashes.
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            if (0 == comparer.Compare(hashOfInput, hash))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //---------------------------
        static public  byte[] ConvertIntToHexByteArray(int value)
        {
            return ConvertUintToHexByteArray((uint)value);
        }

        //---------------------------
        static public byte[] ConvertUintToHexByteArray(uint value)
        {
            byte[] uintBytes = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(uintBytes);
            return ByteArrayToHexByteArray(uintBytes);
        }

        //---------------------------
        static public byte[] ByteArrayToHexByteArray(byte[] value)
        {
            string hex = BitConverter.ToString(value);
            hex = hex.Replace("-", "");
            ASCIIEncoding encoding = new ASCIIEncoding();
            return encoding.GetBytes(hex);
        }

        //---------------------------
        static public int CalculateSeconds(DateTime dtNow)
        {
            DateTime dt = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Local);//from 1970/1/1 00:00:00 to now
          //  DateTime dtNow = DateTime.Now;
            TimeSpan result = dtNow.Subtract(dt);
            int seconds = Convert.ToInt32(result.TotalSeconds);
            return seconds;
        }
    }
}
