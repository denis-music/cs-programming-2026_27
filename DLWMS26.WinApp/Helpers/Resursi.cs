using System.Globalization;
using System.Resources;

namespace DLWMS26.WinApp.Helpers
{
    public class Resursi
    {
        static ResourceManager rm = new ResourceManager(
            "DLWMS26.WinApp.Properties.Resources", 
            typeof(Resursi).Assembly);

        public static CultureInfo TrenutnaKultura { get; set; } = new CultureInfo("bs");

        public static void PromijeniJezik(string oznakaKulture)//en, de, fr
        {
            TrenutnaKultura = new CultureInfo(oznakaKulture);
            CultureInfo.DefaultThreadCurrentUICulture = TrenutnaKultura;
            Thread.CurrentThread.CurrentUICulture = TrenutnaKultura;
        }

        public static string GetString(string key)//user_name
        {
            return rm.GetString(key);
        }

    }
}
