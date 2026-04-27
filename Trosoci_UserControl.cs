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
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    public partial class Trosoci_UserControl : UserControl
    {               
        DXErrorProvider errorProvider = new DXErrorProvider();

        public Trosoci_UserControl()
        {
            InitializeComponent();           
            SetBindings();           
        }

        private void SetBindings()
        {            
            gridControl1.DataSource = dpTrosoci.GetData();
            gridControl1.DataMember = "Trosoci";
            gridView1.MoveLast();
            textEditIznos.EditValue = Decimal.Zero;
            dateEdit.EditValue = DateTime.Now;
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (simpleButton2.Text == Resources.Resources.Enter)
            {
                if (!string.IsNullOrEmpty(textEditKategorija.Text) &&
                    !string.IsNullOrEmpty(textEditOpis.Text))
                {
                    if (MyCustomMsgBox.Show(
                        "Дали сте сигурни дека треба да се внесе нов трошок?",
                        ProgramNameClass.NameProgram(),
                        "Да", "Не") == DialogResult.Yes)
                    {
                        try
                        {
                            using (var ta = new TrosociTableAdapter())
                            {
                                ta.Insert(dateEdit.DateTime,
                                    textEditKategorija.Text,
                                    textEditOpis.Text,
                                    Convert.ToDecimal(textEditIznos.EditValue)
                                );
                            }

                            SetBindings();
                            Reset();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(textEditKategorija.Text))
                        errorProvider.SetError(
                            textEditKategorija,
                            "Ве молам внесете категорија",
                            ErrorType.Critical);

                    if (string.IsNullOrEmpty(textEditOpis.Text))
                        errorProvider.SetError(
                            textEditOpis,
                            "Ве молам внесете опис",
                            ErrorType.Critical);
                }
            }
            else
            {
                IzmeniTrosok();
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
            textEditKategorija.EditValue = null;
            textEditOpis.EditValue = null;
            dateEdit.DateTime = DateTime.Now;
            textEditIznos.EditValue = Decimal.Zero;
            simpleButton2.Text = Resources.Resources.Enter;
        }

        private void IzmeniTrosok()
        {
            try
            {
                DataRow row = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                if (row == null) return;

                int id = Convert.ToInt32(row["ID"]);

                using (var ta = new TrosociTableAdapter())
                {
                    ta.Update(
                        dateEdit.DateTime,
                        textEditKategorija.Text,
                        textEditOpis.Text,
                        Convert.ToDecimal(textEditIznos.EditValue),
                        id
                    );
                }

                SetBindings();
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            GridView view = (GridView)sender;
            GridHitInfo hitInfo = view.CalcHitInfo(
                view.GridControl.PointToClient(Control.MousePosition));

            if (hitInfo.InRow)
            {
                dateEdit.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Datum");
                textEditKategorija.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Kategorija");
                textEditOpis.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Opis");
                textEditIznos.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Iznos");
            }

            simpleButton2.Text = Resources.Resources.Change;

        }

        private void textEditIme_EditValueChanged(object sender, EventArgs e)
        {

            if (textEditKategorija.Text != String.Empty)
            {
                errorProvider.SetError(textEditKategorija, null);
            }
        }

        private void textEditPrezime_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditOpis.Text != String.Empty)
            {
                errorProvider.SetError(textEditOpis, null);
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
                DialogResult res = MyCustomMsgBox.Show(
                    "Дали сте сигурни дека треба да се избрише трошокот?",
                    ProgramNameClass.NameProgram(),
                    "Да", "Не");

                if (res == DialogResult.Yes)
                {
                    DataRow row = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                    if (row == null) return;

                    int br = Convert.ToInt32(row["Br"]);

                    using (var ta = new TrosociTableAdapter())
                    {
                        ta.Delete(br);
                    }

                    e.Handled = true;
                    SetBindings();
                }
                else
                {
                    e.Handled = true;
                }
            }

        }       

        private void textEditBroj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditDijagnoza_KeyDown(object sender, KeyEventArgs e)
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
