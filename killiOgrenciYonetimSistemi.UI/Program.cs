using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;
using AkilliOgrenciYonetimSistemi.UI;

namespace AkilliOgrenciYonetimSistemi.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Modern WXI temasını tüm uygulamada aktif eder
           
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
            using var db = new AkilliOgrenciYonetimSistemi.DataAccess.AppDbContext();
            db.Database.EnsureCreated();
            Application.Run(new Form1());
        }
    }
}
