using System.Text;

namespace Chanakya3.Utilities
{
    public class Utilities
    {
        public static string EncDcry(string encDcry, bool decrypt)
        {
            if (decrypt)
            {
                byte[] data = Convert.FromBase64String(encDcry);
                string ToDcry = Encoding.UTF8.GetString(data);

                string ky = "8hlk2KWn^&*#c6Kqmxl0^*3LaQjBEm(!";
                string rtn = "";
                int n = 0;
                int s;
                int k;

                while (n < ToDcry.Length)
                {
                    s = (int)ToDcry.Substring(n, 1)[0];
                    k = (int)ky.Substring((n % ky.Length), 1)[0];
                        rtn += ((char)(s ^ k)).ToString();
                    n += 1;
                }
                return rtn;
            }
            else
            {
                string ToDcry = encDcry;

                string ky = "8hlk2KWn^&*#c6Kqmxl0^*3LaQjBEm(!";
                string rtn = "";
                int n = 0;
                int s;
                int k;

                while (n < ToDcry.Length)
                {
                    s = (int)ToDcry.Substring(n, 1)[0];
                    k = (int)ky.Substring((n % ky.Length), 1)[0];
                    rtn += ((char)(s ^ k)).ToString();
                    n += 1;
                }
                byte[] data = Encoding.UTF8.GetBytes(rtn);
                return Convert.ToBase64String(data);
            }
        }

    }
}
