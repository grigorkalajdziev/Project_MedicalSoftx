using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace DXApplication1
{
    public partial class ChangePasswordForm : DevExpress.XtraEditors.XtraForm
    {
        private string _username;
        public ChangePasswordForm(string username)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;

            _username = username;
            labelControl4.Text = _username;

            textEdit1.Properties.UseSystemPasswordChar = true;
            textEdit2.Properties.UseSystemPasswordChar = true;
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string newPass = textEdit1.Text;
            string confirmPass = textEdit2.Text;

            if (string.IsNullOrEmpty(newPass))
            {
                XtraMessageBox.Show("Внесете нова лозинка.");
                return;
            }

            if (newPass != confirmPass)
            {
                XtraMessageBox.Show("Лозинките не се совпаѓаат.");
                return;
            }

            string message;

            if (!PasswordValidator.IsStrongPassword(newPass, out message))
            {
                XtraMessageBox.Show(message);
                return;
            }

            try
            {
                string hash = CryptClass.HashPassword(newPass);

                using (SqlConnection conn = ConnectionString.GetConnection())
                {                    

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Korisnici SET Lozinka = @Lozinka WHERE Korisnik = @Korisnik",
                        conn);

                    cmd.Parameters.AddWithValue("@Lozinka", hash);
                    cmd.Parameters.AddWithValue("@Korisnik", _username);

                    cmd.ExecuteNonQuery();
                }

                XtraMessageBox.Show("Лозинката е успешно променета.");

                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Грешка: " + ex.Message);
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }       
    }
}