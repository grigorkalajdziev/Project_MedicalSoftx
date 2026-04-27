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
using DevExpress.XtraGrid.Views.Base;

namespace DXApplication1
{
    public partial class Korisnici_UserControl : UserControl
    {           
        DXErrorProvider errorProvider = new DXErrorProvider();       

        public Korisnici_UserControl()
        {
            InitializeComponent();            
            SetBindings();           
        }

        private void SetBindings()
        {
            gridControl1.DataSource = dpKorisnici.GetData();
            gridControl1.DataMember = "Korisnici";
            gridView1.MoveLast();   
        }   


        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (simpleButton2.Text == Resources.Resources.Enter)
            {
                if (textEditKorisnik.Text != String.Empty && textEditLozinka.Text != String.Empty)
                {
                    if (MyCustomMsgBox.Show("Дали сте сигурни дека треба да се внесе нов корисник?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
                    {
                        try
                        {

                            SqlCommand cmd = new SqlCommand("InsertKorisnici", ConnectionString.GetConnection());
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add(new SqlParameter("@Korisnik", SqlDbType.NVarChar)).Value = textEditKorisnik.Text;
                            string validationMessage;
                            if (!PasswordValidator.IsStrongPassword(textEditLozinka.Text, out validationMessage))
                            {
                                XtraMessageBox.Show(validationMessage);
                                return;
                            }

                            cmd.Parameters.Add(new SqlParameter("@Lozinka", SqlDbType.NVarChar))
                            .Value = CryptClass.HashPassword(textEditLozinka.Text);
                            cmd.Parameters.Add(new SqlParameter("@Uloga", SqlDbType.NVarChar)).Value = lookUpEditUloga.Text;
                            cmd.Parameters.Add(new SqlParameter("@RabotnoMesto", SqlDbType.NVarChar)).Value = lookUpEditRabMesto.Text;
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
                    if (textEditKorisnik.Text == String.Empty)
                    {
                        errorProvider.SetError(textEditKorisnik, "Ве молам внесете го полето Корисник", ErrorType.Critical);
                    }
                    if (textEditLozinka.Text == String.Empty)
                    {
                        errorProvider.SetError(textEditLozinka, "Ве молам внесете го полето Лозинка", ErrorType.Critical);
                    }
                }
            }
            else
            {
                UpdateKorisnici();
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
            textEditKorisnik.EditValue = null;
            textEditLozinka.EditValue = null;
            lookUpEditRabMesto.EditValue = null;
            lookUpEditUloga.EditValue = null;            
            simpleButton2.Text = Resources.Resources.Enter;
        }

        private void UpdateKorisnici()
        {
            try
            {
                DataRow selectedRowHandles = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                if (textEditKorisnik.EditValue == null) return;
                object ID = selectedRowHandles.ItemArray[0].ToString();

                SqlCommand cmd = new SqlCommand("UpdateKorisnici", ConnectionString.GetConnection());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = Convert.ToInt32(ID);
                cmd.Parameters.Add(new SqlParameter("@Korisnik", SqlDbType.NVarChar)).Value = textEditKorisnik.EditValue;

                if (!string.IsNullOrEmpty(textEditLozinka.Text))
                {
                    string validationMessage;
                    if (!PasswordValidator.IsStrongPassword(textEditLozinka.Text, out validationMessage))
                    {
                        XtraMessageBox.Show(validationMessage);
                        return;
                    }

                    cmd.Parameters.Add(new SqlParameter("@Lozinka", SqlDbType.NVarChar))
                        .Value = CryptClass.HashPassword(textEditLozinka.Text);
                }                
                cmd.Parameters.Add(new SqlParameter("@Uloga", SqlDbType.NVarChar)).Value = lookUpEditUloga.Text;
                cmd.Parameters.Add(new SqlParameter("@RabotnoMesto", SqlDbType.NVarChar)).Value = lookUpEditRabMesto.Text;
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
            GridView view = (GridView)sender;
            GridHitInfo hitInfo = view.CalcHitInfo(view.GridControl.PointToClient(Control.MousePosition));
            if (hitInfo.InRow)
            {
                object id = view.GetRowCellValue(hitInfo.RowHandle, "ID");
                this.textEditKorisnik.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Korisnik");
                //this.textEditLozinka.Text = CryptClass.HashPassword(view.GetRowCellDisplayText(hitInfo.RowHandle, "Lozinka"));
                this.lookUpEditRabMesto.Text = gridView1.GetRowCellDisplayText(hitInfo.RowHandle, "RabotnoMesto");
                this.lookUpEditUloga.Text = gridView1.GetRowCellDisplayText(hitInfo.RowHandle, "Uloga");
            }
            
            simpleButton2.Text = Resources.Resources.Change;
        }

        private void textEditIme_EditValueChanged(object sender, EventArgs e)
        {            
            if (textEditKorisnik.Text != String.Empty)
            {
                errorProvider.SetError(textEditKorisnik, null);
            }
        }

        private void textEditPrezime_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditLozinka.Text != String.Empty)
            {
                errorProvider.SetError(textEditLozinka, null);                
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
                DialogResult res = MyCustomMsgBox.Show("Дали сте сигурни дека треба да се избрише корисникот?", ProgramNameClass.NameProgram(), "Да", "Не");
                if (res == DialogResult.Yes)
                {
                    DataRow selectedRowHandles = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                    if (selectedRowHandles == null) return;
                    object ID = selectedRowHandles.ItemArray[0].ToString();

                    dpKorisnici.DeleteDataByKey(Convert.ToInt32(ID));

                    e.Handled = true;
                    SetBindings();
                    Reset();
                }
                else
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void textEditKorisnik_KeyDown(object sender, KeyEventArgs e)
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

        private void lookUpEditUloga_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void lookUpEditRabMesto_KeyDown(object sender, KeyEventArgs e)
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
    }
}
