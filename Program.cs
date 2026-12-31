using System;
using System.Windows.Forms;

namespace CsvToDbApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }

            Application.Run(new MainForm());
        }
    }
}