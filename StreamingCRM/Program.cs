using System;
using System.Windows.Forms;

namespace StreamingCRM
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Db.Initialize();

            // 1) Mostrar login como diálogo modal
            using (var login = new LoginForm())
            {
                var result = login.ShowDialog();

                // 2) Si el login fue OK, abrimos la app principal
                if (result == DialogResult.OK)
                {
                    Application.Run(new Form1()); // luego cambiar a MainForm cuando lo tengas
                }
                // 3) Si cerró o falló, salimos sin abrir Form1
            }
        }
    }
}
