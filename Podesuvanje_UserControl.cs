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
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Calendar;
using DevExpress.XtraGrid.Views.Card;
using DevExpress.XtraGrid.Views.Card.ViewInfo;
using DevExpress.Utils;
using System.Xml.Linq;
using System.IO;

namespace DXApplication1
{
    public partial class Podesuvanje_UserControl : UserControl
    {
        DXErrorProvider errorProvider = new DXErrorProvider();       
        string SlikaPat;

        public Podesuvanje_UserControl()
        {
            InitializeComponent();            
            SetBindings();            
        }

        private void SetBindings()
        {
            gridControl1.DataSource = dpKonfig.GetData();
            gridControl1.DataMember = "Konfig";
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (simpleButton2.Text == Resources.Resources.Enter)
            {
                if (textEditImeNaFirma.Text != String.Empty && textEditKompanija.Text != String.Empty)
                {
                    if (MyCustomMsgBox.Show("Дали сте сигурни дека треба да се внесе нова компанија?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
                    {
                        try
                        {                              

                            byte[] img = null;

                            FileStream FS = new FileStream(SlikaPat, FileMode.Open, FileAccess.Read);
                            img = new byte[FS.Length];
                            FS.Read(img, 0, Convert.ToInt32(FS.Length));

                            SqlCommand cmd = new SqlCommand("InsertKonfig", ConnectionString.GetConnection());
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@ImeProgram", textEditImeNaFirma.EditValue);
                            cmd.Parameters.AddWithValue("@Kompanija", textEditKompanija.EditValue);
                            cmd.Parameters.AddWithValue("@Dejnost", textEditDejnost.EditValue);
                            cmd.Parameters.AddWithValue("@UlicaBr", textEditUlicaBroj.EditValue);
                            cmd.Parameters.AddWithValue("@Bsmetka", textEditBankarskaSmetka.EditValue);
                            cmd.Parameters.AddWithValue("@Telefon", textEditTelefon.EditValue);
                            cmd.Parameters.AddWithValue("@Email", textEditEmail.EditValue);
                            if (img != null)
                            {
                                cmd.Parameters.Add("@Slika", SqlDbType.Image).Value = img;
                                cmd.Parameters.AddWithValue("@PatSlika", SlikaPat);
                            }                            
                            cmd.ExecuteNonQuery();
                            SetBindings();
                            Reset();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }
                else
                {
                    if (textEditImeNaFirma.Text == String.Empty)
                    {
                        errorProvider.SetError(textEditImeNaFirma, "Ве молам внесете го полето Име на фирма", ErrorType.Critical);
                    }
                    if (textEditKompanija.Text == String.Empty)
                    {
                        errorProvider.SetError(textEditKompanija, "Ве молам внесете го полето Компанија", ErrorType.Critical);
                    }
                }
            }
            else
            {
                Izmeni();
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
            textEditImeNaFirma.EditValue = null;
            textEditKompanija.EditValue = null;
            textEditDejnost.EditValue = null;
            textEditUlicaBroj.EditValue = null;
            textEditBankarskaSmetka.EditValue = null;
            textEditTelefon.EditValue = null;
            textEditEmail.EditValue = null;
            pictureEdit1.EditValue = null;
            
            simpleButton2.Text = Resources.Resources.Enter;
        }

        private void Izmeni()
        {
            try
            {
                DataRow selectedRowHandles = cardView1.GetDataRow(cardView1.GetSelectedRows()[0]);
                if (textEditImeNaFirma.EditValue == null) return;

                byte[] img = null;

                FileStream FS = new FileStream(SlikaPat, FileMode.Open, FileAccess.Read);
                img = new byte[FS.Length];
                FS.Read(img, 0, Convert.ToInt32(FS.Length));

                SqlCommand cmd = new SqlCommand("UpdateKonfig", ConnectionString.GetConnection());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ImeProgram", textEditImeNaFirma.EditValue);
                cmd.Parameters.AddWithValue("@Kompanija", textEditKompanija.EditValue);
                cmd.Parameters.AddWithValue("@Dejnost", textEditDejnost.EditValue);
                cmd.Parameters.AddWithValue("@UlicaBr", textEditUlicaBroj.EditValue);
                cmd.Parameters.AddWithValue("@Bsmetka", textEditBankarskaSmetka.EditValue);
                cmd.Parameters.AddWithValue("@Telefon", textEditTelefon.EditValue);
                cmd.Parameters.AddWithValue("@Email", textEditEmail.EditValue);
                cmd.Parameters.AddWithValue("@Slika", img);
                if (SlikaPat != null)
                {
                    cmd.Parameters.AddWithValue("@PatSlika", SlikaPat);
                }
                cmd.ExecuteNonQuery();
                SetBindings();
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            DXMouseEventArgs ea = e as DXMouseEventArgs;
            CardView view = sender as CardView;
            CardHitInfo info = view.CalcHitInfo(ea.Location);

            object ImeProgram = view.GetRowCellValue(info.RowHandle, "ImeProgram");
            object Kompanija = view.GetRowCellValue(info.RowHandle, "Kompanija");
            object Dejnost = view.GetRowCellValue(info.RowHandle, "Dejnost");
            object UlicaBr = view.GetRowCellValue(info.RowHandle, "UlicaBr");
            object BankarskaSmetka = view.GetRowCellValue(info.RowHandle, "Bsmetka");
            object Telefon = view.GetRowCellValue(info.RowHandle, "Telefon");
            object Email = view.GetRowCellValue(info.RowHandle, "Email");
            object Slika = view.GetRowCellValue(info.RowHandle, "Slika");
            object PatSlika = view.GetRowCellValue(info.RowHandle, "PatSlika");    

            textEditImeNaFirma.EditValue = ImeProgram;
            textEditKompanija.EditValue = Kompanija;
            textEditDejnost.EditValue = Dejnost;
            textEditUlicaBroj.EditValue = UlicaBr;
            textEditBankarskaSmetka.EditValue = BankarskaSmetka;
            textEditTelefon.EditValue = Telefon;
            textEditEmail.EditValue = Email;
            pictureEdit1.EditValue = Slika;
            SlikaPat = PatSlika.ToString();            
            simpleButton2.Text = Resources.Resources.Change;
        }

        private void textEditIme_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditImeNaFirma.Text != String.Empty)
            {
                errorProvider.SetError(textEditImeNaFirma, null);
            }
        }

        private void textEditPrezime_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditKompanija.Text != String.Empty)
            {
                errorProvider.SetError(textEditKompanija, null);
            }
        }

        private void gridControl1_EmbeddedNavigator_ButtonClick(object sender, NavigatorButtonClickEventArgs e)
        {
            if (e.Button.ButtonType == NavigatorButtonType.Remove)
            {
                DialogResult res = MyCustomMsgBox.Show("Дали сте сигурни дека треба да се избрише фирмата?", ProgramNameClass.NameProgram(), "Да", "Не");
                if (res == DialogResult.Yes)
                {
                    DataRow selectedRowHandles = cardView1.GetDataRow(cardView1.GetSelectedRows()[0]);
                    if (selectedRowHandles == null) return;
                    object ID = selectedRowHandles.ItemArray[15].ToString();

                    dpKonfig.DeleteDataByKey(Convert.ToInt32(ID));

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

        private void pictureEdit1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.InitialDirectory = "c:\\";
            openFileDialog1.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";
            openFileDialog1.FilterIndex = 2;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureEdit1.Image = new Bitmap(openFileDialog1.FileName);

                    SlikaPat = openFileDialog1.FileName;

                    byte[] bytes = new byte[1];
                    MemoryStream ms = new MemoryStream();
                    System.Drawing.Image image = new Bitmap(openFileDialog1.FileName);

                    image.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                    bytes = ms.ToArray();
                    XElement Image = new XElement("Image", Convert.ToBase64String(bytes));

                    pictureEdit1.Refresh();
                }
                catch (Exception ex)
                {
                    MyCustomMsgBoxError.Show("Грешка при вчитување на сликата " + ex.Message, ProgramNameClass.NameProgram(), "ОК");
                }
            }
        }

        private void textEditImeNaFirma_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditKompanija_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditDejnost_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditUlicaBroj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditBankarskaSmetka_KeyDown(object sender, KeyEventArgs e)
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

        private void textEditEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void pictureEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }
    }
}
