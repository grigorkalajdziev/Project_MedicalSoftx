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

namespace DXApplication1
{
    public partial class Dijagnozi_UserControl : UserControl
    {               
        DXErrorProvider errorProvider = new DXErrorProvider();        

        public Dijagnozi_UserControl()
        {
            InitializeComponent();           
            SetBindings();           
        }

        private void SetBindings()
        {
            gridControl1.DataSource = dpDijagnozi.GetData();
            gridControl1.DataMember = "Dijagnozi";
            gridView1.MoveLast(); 
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (simpleButton2.Text == Resources.Resources.Enter)
            {
                if (textEditBroj.Text != String.Empty && textEditDijagnoza.Text != String.Empty)
                {
                    if (MyCustomMsgBox.Show("Дали сте сигурни дека треба да се внесе нова дијагноза?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
                    {
                        try
                        {
                            dpDijagnozi.InsertData(textEditBroj.Text, textEditDijagnoza.Text);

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
                    if (textEditBroj.Text == String.Empty)
                    {
                        errorProvider.SetError(textEditBroj, "Ве молам внесете го полето Број", ErrorType.Critical);
                    }
                    if (textEditDijagnoza.Text == String.Empty)
                    {
                        errorProvider.SetError(textEditDijagnoza, "Ве молам внесете го полето Дијагноза", ErrorType.Critical);
                    }
                }
            }
            else
            {
                IzmeniDijagnozi();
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
            textEditBroj.EditValue = null;
            textEditDijagnoza.EditValue = null;            
            simpleButton2.Text = Resources.Resources.Enter;
        }

        private void IzmeniDijagnozi()
        {
            try
            {
                DataRow selectedRowHandles = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                if (selectedRowHandles == null) return;
                object ID = selectedRowHandles.ItemArray[0].ToString();

                SqlCommand cmd = new SqlCommand("UpdateDijagnoziD", ConnectionString.GetConnection());
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@BR", SqlDbType.Int)).Value = Convert.ToInt32(ID);
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.NVarChar)).Value = textEditBroj.EditValue;
                cmd.Parameters.Add(new SqlParameter("@Dijagnoza", SqlDbType.NVarChar)).Value = textEditDijagnoza.EditValue;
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
                object id = view.GetRowCellValue(hitInfo.RowHandle, "Br");
                this.textEditBroj.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "ID");
                this.textEditDijagnoza.EditValue = view.GetRowCellValue(hitInfo.RowHandle, "Dijagnoza");
            }
            
            simpleButton2.Text = Resources.Resources.Change;

        }

        private void textEditIme_EditValueChanged(object sender, EventArgs e)
        {

            if (textEditBroj.Text != String.Empty)
            {
                errorProvider.SetError(textEditBroj, null);
            }
        }

        private void textEditPrezime_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditDijagnoza.Text != String.Empty)
            {
                errorProvider.SetError(textEditDijagnoza, null);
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
                DialogResult res = MyCustomMsgBox.Show("Дали сте сигурни дека треба да се избрише дијагнозата?", ProgramNameClass.NameProgram(), "Да", "Не");
                if (res == DialogResult.Yes)
                {
                    DataRow selectedRowHandles = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                    if (selectedRowHandles == null) return;
                    object ID = selectedRowHandles.ItemArray[0].ToString();

                    dpDijagnozi.DeleteDataByKey(Convert.ToInt32(ID));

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
