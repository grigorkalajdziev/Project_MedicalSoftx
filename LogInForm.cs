using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using DevExpress.XtraBars.Ribbon;
using DevExpress.Skins;
using DevExpress.LookAndFeel;

namespace DXApplication1
{
    public partial class LogInForm : Form
    {
        DataSet ds = new DataSet();
        string passDB;
        string Password;
        object Slika;

        public LogInForm()
        {
            InitializeComponent();
            VisualStyleInit();
            DevExpress.Skins.SkinManager.EnableFormSkins();

            try
            {
                ds = dpKorisnici.GetData();

                lookUpEditKorisnik.Properties.DataSource = ds.Tables["Korisnici"];
                lookUpEditKorisnik.Properties.ValueMember = "ID";
                lookUpEditKorisnik.Properties.DisplayMember = "Korisnik";

                ds = dpKonfig.GetData();

                Slika = ds.Tables["Konfig"].Rows[0]["Slika"];
                pictureEdit1.EditValue = Slika;

                
            }
            catch (Exception ex)
            {
                MyCustomMsgBoxError.Show(ex.ToString(), ProgramNameClass.NameProgram(), "OK");               
            }
           
        }

        private void Login()
        {
            try
            {
                if (CryptClass.VerifyPassword(textEditLozinka.Text, passDB))
                {
                    SqlCommand cmd = new SqlCommand("SelectKorisnici", ConnectionString.GetConnection());
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    cmd.Parameters.Add(new SqlParameter("@Korisnik", SqlDbType.NVarChar)).Value = lookUpEditKorisnik.Text;
                    cmd.Parameters.Add(new SqlParameter("@Lozinka", SqlDbType.NVarChar)).Value = textEditLozinka.Text;
                    cmd.ExecuteNonQuery();
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    this.Hide();
                    MainForm f1 = new MainForm();                    
                    f1.Text = ProgramNameClass.NameProgram() + " - " + "(" + lookUpEditKorisnik.Text + ")";
                    f1.LabelText = lookUpEditKorisnik.Text;
                    f1.LabelID = lookUpEditKorisnik.EditValue;                   
                    f1.Roles();
                    f1.Show();

                }
                else
                {
                    MyCustomMsgBoxError.Show("Внесената лозинка не е точна.", ProgramNameClass.NameProgram(), "OK");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (lookUpEditKorisnik.Text != String.Empty )
            {
                if (textEditLozinka.Text != String.Empty)
                {
                    Login();
                }
                else
                {
                    MyCustomMsgBoxError.Show("Ве молам внесете го полето лозика.", ProgramNameClass.NameProgram(), "OK");
                }
            }
            else
            {
                MyCustomMsgBoxError.Show("Ве молам внесете го полето корисник.", ProgramNameClass.NameProgram(), "OK");
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Application.ExitThread();
        }

        private void lookUpEditKorisnik_EditValueChanged(object sender, EventArgs e)
        {
            ds = dpKorisnici.GetDataByKey(Convert.ToInt32(lookUpEditKorisnik.EditValue));

            foreach (DataRow dr in ds.Tables["Korisnici"].Rows)
            {
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    passDB = Convert.ToString(ds.Tables["Korisnici"].Rows[0]["Lozinka"]);
                    //Password = CryptClass.HashPassword(passDB);
                }
            }

            textEditLozinka.EditValue = null;
        }

        private void lookUpEditKorisnik_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditLozinka_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        public string DefaultSkinName;
        const string RegVisualStyleName = "VisualStyle";
        const string RegDefaultSkinName = "DefaultSkinName";

        public void VisualStyleInit()
        {

            DefaultSkinName = (string)GetValueFromRegistry(RegVisualStyleName, RegDefaultSkinName, defaultLookAndFeel1.LookAndFeel.ActiveSkinName);
            defaultLookAndFeel1.LookAndFeel.SkinName = DefaultSkinName;
            var settings = Properties.Settings.Default;
            if (!String.IsNullOrEmpty(settings.SkinName))
            {
                if (!String.IsNullOrEmpty(settings.SkinName))
                {
                    UserLookAndFeel.Default.SetSkinStyle(settings.SkinName, settings.Palette);
                }
                else
                    UserLookAndFeel.Default.SetSkinStyle(settings.SkinName);
            }
        }

        public static object GetValueFromRegistry(string KeyName, string ValueName, object DefaultValue)
        {
            try
            {
                Microsoft.Win32.RegistryKey regKey = GetRegistryKey(KeyName);
                object o = regKey.GetValue(ValueName, DefaultValue); ;
                regKey.Close();
                return o;
            }
            catch { return DefaultValue; }
        }

        static Microsoft.Win32.RegistryKey GetRegistryKey(string KeyName)
        {
            try
            {
                Microsoft.Win32.RegistryKey regKey = Application.UserAppDataRegistry.OpenSubKey(KeyName, true);
                if (regKey == null)
                {
                    regKey = Application.UserAppDataRegistry.CreateSubKey(KeyName);
                }
                return regKey;
            }
            catch
            {
                return null;
            }
        }

        private void hyperlinkLabelControl1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lookUpEditKorisnik.Text))
            {
                MyCustomMsgBoxError.Show("Изберете корисник прво.", ProgramNameClass.NameProgram(), "OK");
                return;
            }

            ChangePasswordForm frm = new ChangePasswordForm(lookUpEditKorisnik.Text);
            frm.ShowDialog();

            if (lookUpEditKorisnik.EditValue != null)
            {
                ds = dpKorisnici.GetDataByKey(Convert.ToInt32(lookUpEditKorisnik.EditValue));
                if (ds.Tables["Korisnici"].Rows.Count > 0)
                {
                    passDB = Convert.ToString(ds.Tables["Korisnici"].Rows[0]["Lozinka"]);
                }
            }
        }       
    }
}
