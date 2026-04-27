using System;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    public partial class Komitenti_UserControl : UserControl
    {
        DXErrorProvider errorProvider = new DXErrorProvider();
        KomitentiTableAdapter dpKomitenti = new KomitentiTableAdapter();

        public Komitenti_UserControl()
        {
            InitializeComponent();
            SetBindings();
        }
      
        private void SetBindings()
        {
            gridControl1.DataSource = dpKomitenti.GetData();
            gridView1.MoveLast();
        }
   
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (simpleButton2.Text == Resources.Resources.Enter)
                InsertKomitent();
            else
                UpdateKomitent();
        }

        private void InsertKomitent()
        {
            if (!ValidateFields()) return;

            if (MyCustomMsgBox.Show(
                "Дали сте сигурни дека сакате да внесете нов комитент?",
                ProgramNameClass.NameProgram(),
                "Да", "Не") != DialogResult.Yes)
                return;

            try
            {
                using (var ta = new KomitentiTableAdapter())
                {
                    ta.Insert(
                        textEditClientName.Text,
                        comboBoxEditType.Text,
                        textEditPhone.Text,
                        textEditEmail.Text,
                        memoEditAddress.Text,
                        true,
                        DateTime.Now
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

        private void UpdateKomitent()
        {
            try
            {
                DataRow row = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                if (row == null) return;

                int id = Convert.ToInt32(row["ID"]);

                using (var ta = new KomitentiTableAdapter())
                {
                    ta.Update(
                        textEditClientName.Text,
                        comboBoxEditType.Text,
                        textEditPhone.Text,
                        textEditEmail.Text,
                        memoEditAddress.Text,
                        true,
                        DateTime.Now,
                        id,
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

        // ===================== DELETE =====================
        private void gridControl1_EmbeddedNavigator_ButtonClick(
            object sender,
            NavigatorButtonClickEventArgs e)
        {
            if (e.Button.ButtonType != NavigatorButtonType.Remove) return;

            DialogResult res = MyCustomMsgBox.Show(
                "Дали сте сигурни дека сакате да го избришете комитентот?",
                ProgramNameClass.NameProgram(),
                "Да", "Не");

            if (res != DialogResult.Yes)
            {
                e.Handled = true;
                return;
            }

            DataRow row = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
            if (row == null) return;

            int id = Convert.ToInt32(row["ID"]);

            try
            {
                using (var ta = new KomitentiTableAdapter())
                {
                    ta.Delete(id);
                }

                e.Handled = true;
                SetBindings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Комитентот е поврзан со други записи!\n" + ex.Message);
                e.Handled = true;
            }
        }

        // ===================== GRID DOUBLE CLICK =====================
        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            GridView view = (GridView)sender;
            GridHitInfo hitInfo = view.CalcHitInfo(
                view.GridControl.PointToClient(Control.MousePosition));

            if (!hitInfo.InRow) return;

            textEditClientName.EditValue =
                view.GetRowCellValue(hitInfo.RowHandle, "ClientName");

            comboBoxEditType.EditValue =
                view.GetRowCellValue(hitInfo.RowHandle, "Type");

            textEditPhone.EditValue =
                view.GetRowCellValue(hitInfo.RowHandle, "Phone");

            textEditEmail.EditValue =
                view.GetRowCellValue(hitInfo.RowHandle, "Email");

            memoEditAddress.EditValue =
                view.GetRowCellValue(hitInfo.RowHandle, "Address");

            simpleButton2.Text = Resources.Resources.Change;
        }

        // ===================== RESET =====================
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void Reset()
        {
            textEditClientName.EditValue = null;
            comboBoxEditType.EditValue = null;
            textEditPhone.EditValue = null;
            textEditEmail.EditValue = null;
            memoEditAddress.EditValue = null;

            errorProvider.ClearErrors();
            simpleButton2.Text = Resources.Resources.Enter;
        }

        // ===================== VALIDATION =====================
        private bool ValidateFields()
        {
            errorProvider.ClearErrors();
            bool valid = true;

            if (string.IsNullOrEmpty(textEditClientName.Text))
            {
                errorProvider.SetError(
                    textEditClientName,
                    "Името на комитентот е задолжително",
                    ErrorType.Critical);
                valid = false;
            }

            return valid;
        }

        // ===================== CONTEXT MENU =====================
        private void gridView1_PopupMenuShowing(
            object sender,
            PopupMenuShowingEventArgs e)
        {
            if (e.MenuType != DevExpress.XtraGrid.Views.Grid.GridMenuType.Column)
                return;

            var menu = e.Menu as DevExpress.XtraGrid.Menu.GridViewColumnMenu;

            foreach (DevExpress.Utils.Menu.DXMenuItem i in menu.Items)
            {
                i.Caption = ContextMenuClass.ChangeMenuItemCaptionOfGridView(i);
            }
        }
    }
}
