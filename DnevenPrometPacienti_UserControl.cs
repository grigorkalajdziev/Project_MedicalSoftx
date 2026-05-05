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
using DXApplication1.Resources;
using DXApplication1;

namespace DXApplication1
{
    public partial class DnevenPrometPacienti_UserControl : DevExpress.XtraEditors.XtraUserControl
    {
        private ValeoDataSetTableAdapters.PacientiDetaliTableAdapter dpPacientiDetali = new ValeoDataSetTableAdapters.PacientiDetaliTableAdapter();

        DXErrorProvider errorProvider = new DXErrorProvider();
        int RedenBroj;
        DateTime Datum;
        string PacientBroj;
        string _Broj;
        string Ime;
        string Prezime;
        private bool autoCompleteLoaded = false;
        string[] options = { "Фискал – Кеш", "Фискал – Картица", "Кеш" };
        string nacinPlakanje = "КЕШ";

        public DnevenPrometPacienti_UserControl(string uloga)
        {
            InitializeComponent();
            SetBindings();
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

                if (!autoCompleteLoaded)
                {
                    getDataPrezimeTextBox(dataPrezime);
                    getDataImeTextBox(dataIme);
                    autoCompleteLoaded = true; // prevent multiple loads
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void SetBindings()
        {
            gridControl1.DataSource = dpDnevenPromet.GetData();
            gridControl1.DataMember = "DnevenIzvestaj";            
            gridView1.MoveLast();

            DataSet dsDijagnozi = dpDijagnozi.GetData();

            lookUpEditDijagnozi.Properties.DataSource = dsDijagnozi.Tables["Dijagnozi"];
            lookUpEditDijagnozi.Properties.ValueMember = "Br";
            lookUpEditDijagnozi.Properties.DisplayMember = "SifraOpis";

            CenatextEdit2.EditValue = Decimal.Zero;

            LoadKorisnici();
            LoadUslugi();
            Pacienti();

            DataSet dsDP = dpDnevenPromet.GetData();

            if (dsDP.Tables["DnevenIzvestaj"].Rows.Count == 0)
            {
                DataSet ds_Pacienti = dpPacienti.GetData();
                Int32 index = ds_Pacienti.Tables["Pacienti"].Rows.Count - 1;
                if (index != -1)
                {
                    for (int i = 0; i < ds_Pacienti.Tables[0].Rows.Count; i++)
                    {
                        PacientBroj = Convert.ToString(ds_Pacienti.Tables["Pacienti"].Rows[index]["SifraPacient"]);
                        Ime = Convert.ToString(ds_Pacienti.Tables["Pacienti"].Rows[index]["Ime"]);
                        Prezime = Convert.ToString(ds_Pacienti.Tables["Pacienti"].Rows[index]["Prezime"]);
                    }
                }
                else
                {
                    PacientBroj = "0";
                }
                ds_Pacienti.Dispose();
            }
            dsDijagnozi.Dispose();
            dsDP.Dispose();
            CheckZatvoriButtonState();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (simpleButton2.Text == Resources.Resources.Enter)
            {
                if (textEditIme.Text != String.Empty &&
                    textEditPrezime.Text != String.Empty &&
                    CenatextEdit2.Text != String.Empty &&
                    lookUpEditDijagnozi.Text != String.Empty &&
                    lookUpEdit_Terapija.Text != String.Empty &&
                    lookUpEdit_Vraboten.Text != String.Empty)
                {
                    decimal cena = 0;
                    Decimal.TryParse(CenatextEdit2.Text, out cena);

                    // ⚠️ Warn if price is 0, but allow insert
                    if (cena == 0)
                    {
                        if (MyCustomMsgBox.Show(
                                "Износот е 0.\nДали сте сигурни дека сакате да продолжите?",
                                ProgramNameClass.NameProgram(),
                                "Да",
                                "Не") != DialogResult.Yes)
                        {
                            return;
                        }

                    }
                    else
                    {

                        // Ask for payment type using RadioGroup inside MyCustomMsgBox

                        string selectedOption = MyCustomMsgBox4.ShowWithOptions(
                            "Изберете начин на плаќање:",
                            ProgramNameClass.NameProgram(),
                            options,
                            "Кеш"
                        );

                        if (string.IsNullOrEmpty(selectedOption))
                        {
                            // User did not select a payment method → show error
                            errorProvider.SetError(CenatextEdit2, "Ве молам изберете начин на плаќање за цена 0");
                            return;
                        }

                        // Map displayed text to your DB value
                        switch (selectedOption)
                        {
                            case "Фискал – Кеш":
                                nacinPlakanje = "ФИСКАЛ КЕШ";
                                break;
                            case "Фискал – Картица":
                                nacinPlakanje = "ФИСКАЛ КАРТИЦА";
                                break;
                            case "Кеш":
                                nacinPlakanje = "КЕШ";
                                break;
                        }
                    }

                    // Final confirmation for insert
                    if (MyCustomMsgBox.Show(
                            "Дали сте сигурни дека треба да се внесе нова услуга?",
                            ProgramNameClass.NameProgram(),
                            "Да",
                            "Не") == DialogResult.Yes)
                    {
                        try
                        {
                            PacientBroj = PacientiBroj();

                            dpDnevenPromet.InsertData(
                                textEditIme.Text,
                                textEditPrezime.Text,
                                textEditID.Text,
                                Convert.ToDateTime(DatumRaganje.Text),
                                textEditUlica.Text,
                                String.IsNullOrEmpty(textEditTelefon.Text) ? null : textEditTelefon.Text,
                                lookUpEditDijagnozi.Text,                               
                                AimnezamemoEdit1.Text,
                                PreporkamemoEdit3.Text,                                
                                Convert.ToDateTime(DateTime.Now),
                                Convert.ToDecimal(CenatextEdit2.Text),
                                false,
                                PacientBroj,
                                textEditEmail.Text,
                                lookUpEdit_Terapija.Text,
                                lookUpEdit_Vraboten.Text,
                                nacinPlakanje // ← insert selected payment method here
                            );

                            dpPacienti.UpdateCena(PacientBroj);

                            SetBindings();
                            Reset();
                            ReloadAutoComplete();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }
                else
                {
                    if (textEditIme.Text == String.Empty)
                        errorProvider.SetError(textEditIme, "Ве молам внесете го полето Име", ErrorType.Critical);

                    if (textEditPrezime.Text == String.Empty)
                        errorProvider.SetError(textEditPrezime, "Ве молам внесете го полето Презиме", ErrorType.Critical);

                    if (CenatextEdit2.Text == String.Empty)
                        errorProvider.SetError(CenatextEdit2, "Ве молам внесете го полето Цена", ErrorType.Critical);

                    if (lookUpEditDijagnozi.Text == String.Empty)
                        errorProvider.SetError(lookUpEditDijagnozi, "Ве молам внесете го полето Дијагнози", ErrorType.Critical);

                    if (lookUpEdit_Terapija.Text == String.Empty)
                        errorProvider.SetError(lookUpEdit_Terapija, "Ве молам внесете го полето Тип дијагнози", ErrorType.Critical);

                    if (lookUpEdit_Vraboten.Text == String.Empty)
                        errorProvider.SetError(lookUpEdit_Vraboten, "Ве молам внесете го полето Вработен", ErrorType.Critical);

                    if (DatumRaganje.Text == String.Empty)
                        errorProvider.SetError(DatumRaganje, "Ве молам внесете го полето Датум на раѓање", ErrorType.Critical);
                }
            }
            else
            {
                decimal cena = 0;
                Decimal.TryParse(CenatextEdit2.Text, out cena);

                if (cena == 0)
                {
                    if (MyCustomMsgBox.Show(
                            "Износот е 0.\nДали сте сигурни дека сакате да продолжите?",
                            ProgramNameClass.NameProgram(),
                            "Да",
                            "Не") != DialogResult.Yes)
                    {
                        return;
                    }

                }
                else
                {

                    string selectedOption = MyCustomMsgBox4.ShowWithOptions(
                        "Изберете начин на плаќање:",
                        ProgramNameClass.NameProgram(),
                        options,
                        "Кеш"
                    );

                    if (string.IsNullOrEmpty(selectedOption))
                    {
                        errorProvider.SetError(CenatextEdit2, "Ве молам изберете начин на плаќање за цена 0");
                        return;
                    }

                    switch (selectedOption)
                    {
                        case "Фискал – Кеш":
                            nacinPlakanje = "ФИСКАЛ КЕШ";
                            break;
                        case "Фискал – Картица":
                            nacinPlakanje = "ФИСКАЛ КАРТИЦА";
                            break;
                        case "Кеш":
                            nacinPlakanje = "КЕШ";
                            break;
                    }
                }

                if (RedenBroj != 0)
                {
                    if (MyCustomMsgBox.Show(
                            "Дали сте сигурни дека сакате да ги зачувате измените?",
                            ProgramNameClass.NameProgram(),
                            "Да",
                            "Не") == DialogResult.Yes)
                    {
                        UpdateDnevenPregled(RedenBroj);
                        dpPacienti.UpdateCena(PacientBroj);
                    }
                }
            }
        }



        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Reset();
            simpleButton2.Text = Resources.Resources.Enter;

            errorProvider.ClearErrors();
        }

        void Reset()
        {
            textEditIme.EditValue = null;
            textEditPrezime.EditValue = null;
            textEditID.EditValue = null;
            DatumRaganje.EditValue = "01.01.1950";
            textEditTelefon.EditValue = null;
            textEditUlica.EditValue = null;
            lookUpEditDijagnozi.EditValue = null;            
            AimnezamemoEdit1.EditValue = null;            
            PreporkamemoEdit3.EditValue = null;            
            CenatextEdit2.EditValue = Decimal.Zero;
            simpleButton2.Text = Resources.Resources.Enter;
            textEditEmail.EditValue = null;
            lookUpEdit_Terapija.EditValue = null;
            lookUpEdit_Vraboten.EditValue = null;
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

        private void UpdateDnevenPregled(int sender)
        {
            SqlCommand cmd = new SqlCommand("UpdateDI", ConnectionString.GetConnection());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = Convert.ToInt32(sender);
            cmd.Parameters.Add(new SqlParameter("@SifraPacient", SqlDbType.NVarChar)).Value = PacientBroj;
            cmd.Parameters.Add(new SqlParameter("@Ime", SqlDbType.NVarChar)).Value = this.textEditIme.Text;
            cmd.Parameters.Add(new SqlParameter("@Prezime", SqlDbType.NVarChar)).Value = this.textEditPrezime.Text;
            cmd.Parameters.Add(new SqlParameter("@IDBr", SqlDbType.NVarChar)).Value = this.textEditID.Text;
            cmd.Parameters.Add(new SqlParameter("@DatumRaganje", SqlDbType.DateTime)).Value = this.DatumRaganje.Text;
            cmd.Parameters.Add(new SqlParameter("@UlicaBr", SqlDbType.NVarChar)).Value = this.textEditUlica.Text;
            if (this.textEditTelefon.Text != String.Empty)
            {
                cmd.Parameters.Add(new SqlParameter("@Telephone", SqlDbType.NVarChar)).Value = this.textEditTelefon.Text;
            }
            cmd.Parameters.Add(new SqlParameter("@Dijagnoza", SqlDbType.NVarChar)).Value = this.lookUpEditDijagnozi.Text;           
            cmd.Parameters.Add(new SqlParameter("@Naod", SqlDbType.NVarChar)).Value = this.AimnezamemoEdit1.Text;            
            cmd.Parameters.Add(new SqlParameter("@Zabeleska", SqlDbType.NVarChar)).Value = this.PreporkamemoEdit3.Text;            
            cmd.Parameters.Add(new SqlParameter("@Datum", SqlDbType.DateTime)).Value = Datum;
            cmd.Parameters.Add(new SqlParameter("@Cena", SqlDbType.Money)).Value = this.CenatextEdit2.Text;
            cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar)).Value = this.textEditEmail.Text;
            cmd.Parameters.Add(new SqlParameter("@TipTerapija", SqlDbType.NVarChar)).Value = this.lookUpEdit_Terapija.Text;
            cmd.Parameters.Add(new SqlParameter("@Vraboten", SqlDbType.NVarChar)).Value = this.lookUpEdit_Vraboten.Text;
            cmd.Parameters.Add(new SqlParameter("@NacinPlakanje", SqlDbType.NVarChar)).Value = nacinPlakanje.ToString();
            cmd.ExecuteNonQuery();
            SetBindings();
            Reset();

        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            GridView view = sender as GridView;
            if (view == null) return;

            GridHitInfo hitInfo = view.CalcHitInfo(
                view.GridControl.PointToClient(Control.MousePosition)
            );

            if (!hitInfo.InRow)
                return;

            object id = view.GetRowCellValue(hitInfo.RowHandle, "ID");

            textEditIme.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Ime");
            textEditPrezime.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Prezime");
            textEditID.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "IDbr");
            DatumRaganje.Text = view.GetRowCellDisplayText(hitInfo.RowHandle, "DatumRaganje");

            textEditUlica.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "UlicaBr");
            textEditTelefon.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Telephone");
            lookUpEditDijagnozi.Text = view.GetRowCellDisplayText(hitInfo.RowHandle, "Dijagnoza");            
            AimnezamemoEdit1.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Naod");            
            PreporkamemoEdit3.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Zabeleska");
            textEditEmail.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Email");
            CenatextEdit2.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Cena");
            lookUpEdit_Terapija.Text = view.GetRowCellDisplayText(hitInfo.RowHandle, "TipTerapija");
            lookUpEdit_Vraboten.Text = view.GetRowCellDisplayText(hitInfo.RowHandle, "Vraboten");

            nacinPlakanje = Convert.ToString(
                view.GetRowCellValue(hitInfo.RowHandle, "NacinPlakanje")
            );

            object d = view.GetRowCellValue(hitInfo.RowHandle, "Datum");
            if (d != null && d != DBNull.Value)
                Datum = Convert.ToDateTime(d);

            PacientBroj = Convert.ToString(
                view.GetRowCellValue(hitInfo.RowHandle, "SifraPacient")
            );

            RedenBroj = ID(id);

            simpleButton2.Text = Resources.Resources.Change;
        }


        private void textEditIme_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditIme.Text != String.Empty)
            {
                errorProvider.SetError(textEditIme, null);
            }
        }

        private void textEditPrezime_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditPrezime.Text != String.Empty)
            {
                errorProvider.SetError(textEditPrezime, null);
            }
        }

        private void DatumRaganje_EditValueChanged(object sender, EventArgs e)
        {
            if (DatumRaganje.Text != String.Empty)
            {
                errorProvider.SetError(DatumRaganje, null);
            }
        }

        private void CenatextEdit2_EditValueChanged(object sender, EventArgs e)
        {
            if (CenatextEdit2.Text != String.Empty)
            {
                errorProvider.SetError(CenatextEdit2, null);
            }
        }

        private void lookUpEditDijagnozi_EditValueChanged(object sender, EventArgs e)
        {

            if (lookUpEditDijagnozi.Text != String.Empty)
            {
                errorProvider.SetError(lookUpEditDijagnozi, null);
            }
        }

        private void lookUpEdit_Terapija_EditValueChanged(object sender, EventArgs e)
        {

            if (lookUpEdit_Terapija.Text != String.Empty)
            {
                errorProvider.SetError(lookUpEdit_Terapija, null);
            }
        }

        private void lookUpEdit_Vraboten_EditValueChanged(object sender, EventArgs e)
        {

            if (lookUpEdit_Vraboten.Text != String.Empty)
            {
                errorProvider.SetError(lookUpEdit_Vraboten, null);
            }
        }

        static int ID(object x)
        {
            int ID = Convert.ToInt32(x);
            int i = ID;
            return i;
        }

        private void gridControl1_EmbeddedNavigator_ButtonClick(object sender, NavigatorButtonClickEventArgs e)
        {
            if (e.Button.ButtonType == NavigatorButtonType.Remove)
            {
                DialogResult res = MyCustomMsgBox.Show("Дали сте сигурни дека треба да се избрише услугата?", ProgramNameClass.NameProgram(), "Да", "Не");
                if (res == DialogResult.Yes)
                {
                    DataRow selectedRowHandles = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                    if (selectedRowHandles == null) return;
                    object ID = selectedRowHandles.ItemArray[0].ToString();
                    object Cena = selectedRowHandles.ItemArray[12].ToString();
                    object Datum = selectedRowHandles.ItemArray[13].ToString();
                    object SifraPacient = selectedRowHandles.ItemArray[15].ToString();

                    dpDnevenPromet.DeleteDataByKey(Convert.ToInt32(ID));
                    dpPacienti.DeleteDataByKey(Convert.ToString(SifraPacient), Convert.ToDecimal(Cena), Convert.ToDateTime(Datum));

                    e.Handled = true;
                    SetBindings();
                }
                else
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private double CellSum()
        {
            double sum = 0;
            for (int i = 0; i < gridView1.DataRowCount; ++i)
            {
                double d = 0;

                DataRow row = gridView1.GetDataRow(i);

                Double.TryParse(row["Cena"].ToString(), out d);
                sum += d;
            }

            return sum;
        }

        private string PacientiBroj()
        {
            int Broj = 0;
            string godinaToString;
            int Godina = DateTime.Today.Year;
            godinaToString = Godina.ToString();

            PacientBroj = dpPacienti.GetDataByImePrezime(textEditIme.Text, textEditPrezime.Text);

            if (PacientBroj != String.Empty)
            {
                godinaToString = PacientBroj.Substring(PacientBroj.Length - 4);
                PacientBroj = PacientBroj.Remove(PacientBroj.Length - 5);
                Broj = Convert.ToInt32(PacientBroj);

            }
            else
            {
                PacientBroj = dpPacienti.GetDataByKeyMaxSifra();
                if (PacientBroj != String.Empty)
                {
                    PacientBroj = PacientBroj.Remove(PacientBroj.Length - 5);
                    Broj = Convert.ToInt32(PacientBroj);
                    Broj++;
                }
            }

            if (Convert.ToString(Broj) != PacientBroj)
            {
                if (Broj == 0)
                {
                    Broj++;
                    _Broj = Broj + "/" + godinaToString;
                }
                else
                {
                    _Broj = Broj + "/" + godinaToString;
                }
            }
            else
            {

                _Broj = PacientBroj + "/" + godinaToString;
            }

            return Convert.ToString(_Broj);
        }

        public string Pacient
        {
            set { PacientBroj = value; }
        }

        public string _Ime
        {
            set { Ime = value; }
        }

        public string _Prezime
        {
            set { Prezime = value; }
        }
        private void textEditPrezime_Validated(object sender, EventArgs e)
        {
            DataSet dsPacienti =
                dpPacienti.FillDataByImePrezime(textEditIme.Text, textEditPrezime.Text);

            if (dsPacienti.Tables["Pacienti"].Rows.Count == 0)
                return;

            DataRow row = dsPacienti.Tables["Pacienti"].Rows[0];

            if (row["UlicaBr"] != DBNull.Value)
                textEditUlica.EditValue = row["UlicaBr"];

            if (row["Telefon"] != DBNull.Value)
                textEditTelefon.EditValue = row["Telefon"];

            if (row["IDBr"] != DBNull.Value)
                textEditID.EditValue = row["IDBr"];

            if (row["DatumRaganje"] != DBNull.Value)
                DatumRaganje.EditValue = row["DatumRaganje"];

            if (row["Dijagnoza"] != DBNull.Value)
                lookUpEditDijagnozi.Text = row["Dijagnoza"].ToString();           

            if (row["Naod"] != DBNull.Value)
                AimnezamemoEdit1.EditValue = row["Naod"];

            if (row["Zabeleska"] != DBNull.Value)
                PreporkamemoEdit3.EditValue = row["Zabeleska"];            

            if (row["Email"] != DBNull.Value)
                textEditEmail.EditValue = row["Email"];

            if (row["TipTerapija"] != DBNull.Value)
                lookUpEdit_Terapija.Text = row["TipTerapija"].ToString();

            if (row["Vraboten"] != DBNull.Value)
                lookUpEdit_Vraboten.Text = row["Vraboten"].ToString();

            if (row["SifraPacient"] != DBNull.Value)
                PacientBroj = row["SifraPacient"].ToString();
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

        private void textEditID_KeyDown(object sender, KeyEventArgs e)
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

        private void textEditTelefon_KeyDown(object sender, KeyEventArgs e)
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

        private void lookUpEdit_Terapija_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void lookUpEdit_Vraboten_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void PredTerapijatextEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void AimnezamemoEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void TerapijamemoEdit2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void PreporkamemoEdit3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void PosleTretmanmemoEdit4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void CenatextEdit2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void DatumRaganje_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == DevExpress.XtraGrid.Views.Grid.GridMenuType.Column)
            {
                DevExpress.XtraGrid.Menu.GridViewColumnMenu menu = e.Menu as DevExpress.XtraGrid.Menu.GridViewColumnMenu;
                foreach (DevExpress.Utils.Menu.DXMenuItem i in menu.Items)
                {
                    i.Caption = ContextMenuClass.ChangeMenuItemCaptionOfGridView(i);
                }
            }
        }

        private void LoadKorisnici()
        {
            DataSet ds = dpKorisnici.GetData();

            lookUpEdit_Vraboten.Properties.DataSource = ds.Tables["Korisnici"];
            lookUpEdit_Vraboten.Properties.ValueMember = "ID";
            lookUpEdit_Vraboten.Properties.DisplayMember = "Korisnik";
            lookUpEdit_Vraboten.Properties.NullText = "";

            lookUpEdit_Vraboten.Properties.Columns.Clear();
            lookUpEdit_Vraboten.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Korisnik", "Вработен")
            );
        }

        private void LoadUslugi()
        {
            DataSet ds = dpUslugi.GetData();

            lookUpEdit_Terapija.Properties.DataSource = ds.Tables["Uslugi"];
            lookUpEdit_Terapija.Properties.ValueMember = "Sifra";
            lookUpEdit_Terapija.Properties.DisplayMember = "Usluga";
            lookUpEdit_Terapija.Properties.NullText = "";

            lookUpEdit_Terapija.Properties.Columns.Clear();
            lookUpEdit_Terapija.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Usluga", "Услуга")
            );

        }

        private void ReloadAutoComplete()
        {
            try
            {
                AutoCompleteStringCollection dataPrezime = new AutoCompleteStringCollection();
                AutoCompleteStringCollection dataIme = new AutoCompleteStringCollection();

                getDataPrezimeTextBox(dataPrezime);
                getDataImeTextBox(dataIme);

                textEditPrezime.MaskBox.AutoCompleteCustomSource = dataPrezime;
                textEditIme.MaskBox.AutoCompleteCustomSource = dataIme;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {          

            if (MyCustomMsgBox.Show("Дали сте сигурни дека треба да се затвори дневниот промет?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
            {
                try
                {
                    int Rows = gridView1.RowCount;
                    double RowsSum = Convert.ToInt32(CellSum());

                    SqlCommand cmd = new SqlCommand("InsertMI", ConnectionString.GetConnection());
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@VkupenPromet", SqlDbType.BigInt)).Value = RowsSum;
                    cmd.Parameters.Add(new SqlParameter("@VkupenBrojUslugi", SqlDbType.BigInt)).Value = Rows;
                    cmd.Parameters.Add(new SqlParameter("@Datum", SqlDbType.SmallDateTime)).Value = DateTime.Now.ToShortDateString();
                    cmd.ExecuteNonQuery();

                    SetBindings();

                    MyCustomMsgBox2.Show("Дневниот промет е успешно затворен.", ProgramNameClass.NameProgram(), "OK");
                }
                catch (Exception ex)
                {
                    MyCustomMsgBox2.Show("Дневниот промет не е успешно затворен!" + ex.ToString(), ProgramNameClass.NameProgram(), "OK");
                }
            }
        }

        // Додади го овој метод во класата
        private void CheckZatvoriButtonState()
        {
            // Проверка 1: Дали има ставки во дневниот промет
            bool hasRecords = gridView1.RowCount > 0;

            // Проверка 2: Дали веќе е затворен прометот за денес
            bool alreadyClosed = IsPrometClosedForToday();

            // Копчето еEnabled само ако има записи И прометот не е затворен
            simpleButton3.Enabled = hasRecords && !alreadyClosed;
            simpleButton2.Enabled = !alreadyClosed;  // Копче Внеси/Промени
            simpleButton1.Enabled = !alreadyClosed;  // Копче Откажи
            gridControl1.EmbeddedNavigator.Buttons.Remove.Enabled = !alreadyClosed;

            // Опционално: промени го текстот или додади tooltip
            if (!hasRecords)
            {
                simpleButton3.ToolTip = "Нема ставки за затворање";
            }
            else if (alreadyClosed)
            {
                simpleButton3.ToolTip = "Прометот за денес е веќе затворен";
            }
            else
            {
                simpleButton3.ToolTip = "Затвори дневен промет";
            }
        }

        // Метод за проверка дали прометот е веќе затворен за денес
        private bool IsPrometClosedForToday()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("CheckIfPrometClosedToday", ConnectionString.GetConnection());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Datum", SqlDbType.Date)).Value = DateTime.Today;

                SqlParameter returnValue = new SqlParameter("@ReturnValue", SqlDbType.Int);
                returnValue.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnValue);

                cmd.ExecuteNonQuery();

                int result = Convert.ToInt32(returnValue.Value);
                return result > 0; // Ако е > 0, значи е затворен
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Грешка при проверка на промет: " + ex.Message);
                return false;
            }
        }
    }
}
