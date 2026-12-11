using ProiectInchirieriSportive.Data;
using ProiectInchirieriSportive.Forms;
using SQLitePCL;
using System;
using System.Windows.Forms;

namespace ProiectInchirieriSportive
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Batteries_V2.Init();

            using (AppDbContext db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmLogin());
        }
    }
}