using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using System.Data.SqlClient;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System.Runtime.Serialization;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;
using DevExpress.Utils;
using System.IO;
using System.Net.Mail;
using System.Net;

namespace DXApplication1
{
    public partial class MedicinskaIstorija_UserControl : DevExpress.XtraEditors.XtraUserControl
    {       
        object ID;
        DataSet ds = new DataSet();

        string report = String.Empty;
        PosleTerapija report_PT = new PosleTerapija();
        IzjavaSoglasnost report_IS = new IzjavaSoglasnost();
        MedicinskaIstorija report_MI = new MedicinskaIstorija();

        string EmailPretprijatie;
        string PasswordPretprijatie;
        string ImePretprijatie;
        string ImePrezimePacient;
        string EmailPacient;
        public MedicinskaIstorija_UserControl()
        {
            InitializeComponent();           
            SetBindings();
        }

        private void SetBindings()
        {           

            ds = dpKorisnici.GetData();

            lookUpVraboteni.Properties.DataSource = ds.Tables["Korisnici"];
            lookUpVraboteni.Properties.ValueMember = "ID";
            lookUpVraboteni.Properties.DisplayMember = "Korisnik";

            ds = dpKonfig.GetData();

            EmailPretprijatie = ds.Tables["Konfig"].Rows[0]["Email"].ToString();
            PasswordPretprijatie = ds.Tables["Konfig"].Rows[0]["Password"].ToString();
            ImePretprijatie = ds.Tables["Konfig"].Rows[0]["ImeProgram"].ToString();

            ID = 1;

            ds = dpKorisnici.GetDataByKey(Convert.ToInt32(ID));

            lookUpVraboteni.EditValue = ds.Tables["Korisnici"].Rows[0]["ID"].ToString();           

            var NameList = new List<string>();            
                NameList.Add("М");
                NameList.Add("Ж");

            lookUpPol.Properties.DataSource = NameList;
            Pacienti();
            ds.Dispose();
        
        }

        private void Pacienti()
        {
            try
            {
                AutoCompleteStringCollection dataPrezime = new AutoCompleteStringCollection();
                AutoCompleteStringCollection dataIme = new AutoCompleteStringCollection();

                textEditPrezime.MaskBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textEditPrezime.MaskBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textEditPrezime.MaskBox.AutoCompleteCustomSource = dataPrezime;

                textEditIme.MaskBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textEditIme.MaskBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textEditIme.MaskBox.AutoCompleteCustomSource = dataIme;

                getDataPrezimeTextBox(dataPrezime);
                getDataImeTextBox(dataIme);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Reset();          
        }

        void Reset()
        {
            textEditIme.EditValue = String.Empty;
            textEditPrezime.EditValue = String.Empty;
            textEditRabMesto.EditValue = String.Empty;
            lookUpVraboteni.EditValue = String.Empty;
            textEditTelefon.EditValue = String.Empty;
            textEditUlica.EditValue = String.Empty;
            textEditEmail.EditValue = String.Empty;
            TerapijatextEdit.EditValue = String.Empty;
            textEditZanimanje.EditValue = String.Empty;
            textEditEMBG.EditValue = String.Empty;
            lookUpPol.EditValue = String.Empty;
            dateEditRaganje.EditValue = String.Empty;
        }

        private void lookUpVraboteni_EditValueChanged(object sender, EventArgs e)
        {
            if (lookUpVraboteni.EditValue != null)
            {                
                ID = lookUpVraboteni.EditValue;

                ds = dpKorisnici.GetDataByKey(Convert.ToInt32(ID));
                textEditRabMesto.EditValue = ds.Tables["Korisnici"].Rows[0]["RabotnoMesto"].ToString();
                ds.Dispose();
            }
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            
            printControl1.PrintingSystem = report_PT.PrintingSystem;

            if (textEditIme.Text != String.Empty) report_PT.p_ImePrezime.Value = textEditIme.EditValue.ToString() + " " + textEditPrezime.EditValue.ToString();
            if (lookUpVraboteni.Text != String.Empty) report_PT.p_Vraboten.Value = lookUpVraboteni.Text.ToString();
            if (textEditRabMesto.Text != String.Empty) report_PT.p_RabotnoMesto.Value = textEditRabMesto.EditValue.ToString();

            ImePrezimePacient = report_PT.p_ImePrezime.Value.ToString();

            report_PT.RequestParameters = false;

            ExportOptions options = report_PT.ExportOptions;
            options.PrintPreview.ShowOptionsBeforeExport = false;
            report_PT.ShowPrintMarginsWarning = false;
            report_PT.DisplayName = "PosleTerapija";

            report = report_PT.DisplayName;

            report_PT.CreateDocument();
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
           
            printControl1.PrintingSystem = report_IS.PrintingSystem;

            if (textEditIme.Text != String.Empty) report_IS.p_ImePrezime.Value = textEditIme.EditValue.ToString() + " " + textEditPrezime.EditValue.ToString();
            if (textEditEMBG.Text != String.Empty) report_IS.p_EMBG.Value = textEditEMBG.EditValue.ToString();
            if (dateEditRaganje.Text != String.Empty) report_IS.p_DatumRaganje.Value = string.Format("{0:MM/dd/yyyy}", dateEditRaganje.Text.ToString());
            if (lookUpVraboteni.Text != String.Empty) report_IS.p_Vraboten.Value = lookUpVraboteni.Text.ToString();
            if (textEditRabMesto.Text != String.Empty) report_IS.p_RabotnoMesto.Value = textEditRabMesto.EditValue.ToString();

            ImePrezimePacient = report_IS.p_ImePrezime.Value.ToString();

            report_IS.RequestParameters = false;

            ExportOptions options = report_IS.ExportOptions;
            options.PrintPreview.ShowOptionsBeforeExport = false;
            report_IS.ShowPrintMarginsWarning = false;
            report_IS.DisplayName = "IzjavaSoglasnost";

            report = report_IS.DisplayName;

            report_IS.CreateDocument();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            
            printControl1.PrintingSystem = report_MI.PrintingSystem;

            if (textEditIme.Text != String.Empty) report_MI.p_ImePrezime.Value = textEditIme.EditValue.ToString() + " " + textEditPrezime.EditValue.ToString();
            if (textEditUlica.Text != String.Empty) report_MI.p_Adresa.Value = textEditUlica.EditValue.ToString();
            if (textEditZanimanje.Text != String.Empty) report_MI.p_Zanimanje.Value = textEditZanimanje.EditValue.ToString();
            if (dateEditRaganje.Text != String.Empty) report_MI.p_DataRaganje.Value = string.Format("{0:MM/dd/yyyy}", dateEditRaganje.Text.ToString());
            if (lookUpPol.Text != String.Empty) report_MI.p_Pol.Value = lookUpPol.EditValue.ToString();
            if (textEditTelefon.Text != String.Empty) report_MI.p_Telefon.Value = textEditTelefon.EditValue.ToString();
            if (lookUpVraboteni.Text != String.Empty) report_MI.p_Vraboten.Value = lookUpVraboteni.Text.ToString();
            if (textEditRabMesto.Text != String.Empty) report_MI.p_RabotnoMest.Value = textEditRabMesto.EditValue.ToString();

            ImePrezimePacient = report_MI.p_ImePrezime.Value.ToString();

            report_MI.RequestParameters = false;

            ExportOptions options = report_MI.ExportOptions;
            options.PrintPreview.ShowOptionsBeforeExport = false;
            report_MI.ShowPrintMarginsWarning = false;
            report_MI.DisplayName = "MedicinskaIstorija";

            report = report_MI.DisplayName;

            report_MI.CreateDocument();
        }

        private void getDataImeTextBox(AutoCompleteStringCollection data)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SelectImeTextBox", ConnectionString.GetConnection());
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.ExecuteNonQuery();
                DataSet ds = new DataSet();
                da.Fill(ds);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    data.Add(row[0].ToString());
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void getDataPrezimeTextBox(AutoCompleteStringCollection data)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SelectPTextBox", ConnectionString.GetConnection());
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.ExecuteNonQuery();
                DataSet ds = new DataSet();
                da.Fill(ds);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    data.Add(row[0].ToString());
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void textEditPrezime_Validated(object sender, EventArgs e)
        {

            DataSet dsPacienti = dpPacienti.FillDataByImePrezime(textEditIme.Text, textEditPrezime.Text);

            if (dsPacienti.Tables["Pacienti"].Rows.Count != 0)
            {
                for (int i = 0; i < dsPacienti.Tables["Pacienti"].Rows.Count; i++)
                {
                    object UlicaBr = (object)dsPacienti.Tables["Pacienti"].Rows[0]["UlicaBr"];
                    object Telefon = (object)dsPacienti.Tables["Pacienti"].Rows[0]["Telefon"];
                    object EMBG = (object)dsPacienti.Tables["Pacienti"].Rows[0]["IDBr"];
                    object DatumRaganje = (object)dsPacienti.Tables["Pacienti"].Rows[0]["DatumRaganje"];
                    object Email = (object)dsPacienti.Tables["Pacienti"].Rows[0]["Email"];

                    if (UlicaBr != null) textEditUlica.EditValue = UlicaBr;
                    if (Telefon != null) textEditTelefon.EditValue = Telefon;
                    if (EMBG != null) textEditEMBG.EditValue = EMBG;
                    if (DatumRaganje != null) dateEditRaganje.EditValue = DatumRaganje;
                    if (Email != null) textEditEmail.EditValue = Email;
                    EmailPacient = Email.ToString();
                }
            }
            else
            {
                textEditUlica.EditValue = String.Empty;
                textEditTelefon.EditValue = String.Empty;
                textEditEMBG.EditValue = String.Empty;
                dateEditRaganje.EditValue = String.Empty;
                textEditEmail.EditValue = String.Empty;
            }

            dsPacienti.Dispose();
        }

        private void textEditIme_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditPrezime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditTelefon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditUlica_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditZanimanje_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditEMBG_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void dateEditRaganje_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void lookUpPol_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void lookUpEditDijagnozi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void TerapijatextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void lookUpVraboteni_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditRabMesto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }        

        private void printPreviewBarItem24_ItemPress(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {              
                MemoryStream stream = new MemoryStream();
               
                if (report == "MedicinskaIstorija")
                    report_MI.ExportToPdf(stream);
                if (report == "IzjavaSoglasnost")
                    report_IS.ExportToPdf(stream);
                if (report == "PosleTerapija")
                    report_PT.ExportToPdf(stream);

                stream.Seek(0, System.IO.SeekOrigin.Begin);
                Attachment attachedDoc = new Attachment(stream, report, "application/pdf");

                MailMessage mail = new MailMessage();
                mail.Attachments.Add(attachedDoc);

                mail.From = new MailAddress(EmailPretprijatie, ImePretprijatie);
                mail.To.Add(new MailAddress(EmailPacient, ImePrezimePacient));

                mail.Subject = "Здраво " + ImePrezimePacient + ",";
                mail.Body = "Содржината на оваа е-пошта е доверлива. Доколку Вие не сте именуваниот примател или ако оваа порака по грешка е адресирана до Вас, Ве молиме веднаш да го известите испраќачот и да ja избришете оваа е-пошта. Било какво неавторизирано копирање и препраќање е забрането. Безбедно пренесување на е-поштата не може да се гарантира. Ако се бара верификација, Ве молиме барајте отпечатен примерок." + Environment.NewLine +
                            "The contents of this e-mail is confidential. If you are not the named addressee or if this transmission has been addressed to you in error, please notify the sender immediately and then delete this e-mail. Any unauthorized copying and transmission is forbidden. E-Mail transmission cannot be guaranteed to be secure. If verification is required, please request a hard copy version." + Environment.NewLine +
                            "Ова е-пошта e испратена од Валео - Физиотерапија и кинезитерапија." + Environment.NewLine + "Ви благодариме за Вашата доверба.";

                string SmtpHost = "smtp.gmail.com";
                int SmtpPort = 587;
                if (string.IsNullOrEmpty(SmtpHost) || SmtpPort == -1)
                {
                    throw new ArgumentException("Ве молиме да ги конфигурирате поставките за SMTP серверот.");                    
                }

                string SmtpUserName = EmailPretprijatie;
                string SmtpUserPassword = PasswordPretprijatie;
                SmtpClient smtpClient = new SmtpClient(SmtpHost, SmtpPort);
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(SmtpUserName, SmtpUserPassword);
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;                
               
                smtpClient.EnableSsl = true;
                smtpClient.Send(mail);

                stream.Close();
                stream.Flush();
                MyCustomMsgBox2.Show("Пораката е успешно испратена.", ProgramNameClass.NameProgram(), "OK");                
            }
            catch (Exception ex)
            {
                MyCustomMsgBoxError.Show("Пораката не е успешно испратена.\n" + ex.ToString(), ProgramNameClass.NameProgram(), "OK");
            }
        }       
    }
}
