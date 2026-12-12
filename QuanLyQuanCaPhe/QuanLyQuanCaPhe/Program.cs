using QuanLyQuanCaPhe.Functions;
using QuanLyQuanCaPhe.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            UserSession.MaNhanVien = "NV01";
            UserSession.TenVaiTro = "Admin";

            Form testForm = new Form
            {
                Text = "Test Quản lý Ca làm việc",
                Size = new System.Drawing.Size(1150, 620),
                StartPosition = FormStartPosition.CenterScreen
            };

            QuanLyCa uc = new QuanLyCa { Dock = DockStyle.Fill };
            testForm.Controls.Add(uc);

            Application.Run(testForm);
        }
    }
}
