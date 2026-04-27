using System;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Repository;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    public partial class IzlezniFakturi_UserControl : UserControl
    {
        DXErrorProvider errorProvider = new DXErrorProvider();

        IzlezniFakturiTableAdapter taFakturi = new IzlezniFakturiTableAdapter();
        KomitentiTableAdapter taKomitenti = new KomitentiTableAdapter();

        RepositoryItemLookUpEdit repoKomitent = new RepositoryItemLookUpEdit();
        RepositoryItemCheckEdit repoStatus = new RepositoryItemCheckEdit();

        public IzlezniFakturi_UserControl()
        {
            InitializeComponent();
            InitForm();
            LoadKomitenti();
            LoadKomitentiLookUp();
            LoadFakturi();
            InitStatusColumn();

            // Row coloring event
            gridView1.RowStyle += gridView1_RowStyle;
        }

        // ===================== INIT FORM =====================
        private void InitForm()
        {
            dateEditInvoiceDate.DateTime = DateTime.Today;
            textEditAmount.EditValue = Decimal.Zero;
        }

        // ===================== LOAD GRID =====================
        private void LoadFakturi()
        {
            gridControl1.DataSource = taFakturi.GetData();
        }

        // ===================== STATUS CHECKBOX =====================
        private void InitStatusColumn()
        {
            repoStatus.ValueChecked = true;
            repoStatus.ValueUnchecked = false;
            repoStatus.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked;

            // Commit immediately when checkbox clicked
            repoStatus.EditValueChanged += (s, e) =>
            {
                gridView1.PostEditor();
            };

            gridControl1.RepositoryItems.Add(repoStatus);

            gridView1.Columns["Status"].ColumnEdit = repoStatus;
            gridView1.Columns["Status"].OptionsColumn.AllowEdit = true;           

            // Make only Status editable
            gridView1.OptionsBehavior.Editable = true;
            foreach (DevExpress.XtraGrid.Columns.GridColumn col in gridView1.Columns)
            {
                col.OptionsColumn.AllowEdit = false;
            }
            gridView1.Columns["Status"].OptionsColumn.AllowEdit = true;

            // UX: remove focus rectangle
            gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;

            // Attach event for status change
            gridView1.CellValueChanged += gridView1_CellValueChanged;
        }

        // ===================== LOAD KOMITENTI (GRID) =====================
        private void LoadKomitenti()
        {
            repoKomitent.DataSource = taKomitenti.GetData();
            repoKomitent.DisplayMember = "ClientName";
            repoKomitent.ValueMember = "ID";
            repoKomitent.NullText = "Избери комитент";

            repoKomitent.Columns.Clear();
            repoKomitent.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                    "ClientName", "Комитент"));

            repoKomitent.ShowHeader = false;

            gridControl1.RepositoryItems.Add(repoKomitent);
            gridView1.Columns["ClientID"].ColumnEdit = repoKomitent;
        }

        private void LoadKomitentiLookUp()
        {
            lookUpEditClient.Properties.DataSource = taKomitenti.GetData();
            lookUpEditClient.Properties.DisplayMember = "ClientName";
            lookUpEditClient.Properties.ValueMember = "ID";

            lookUpEditClient.Properties.NullText = "Избери комитент";
            lookUpEditClient.Properties.ShowHeader = false;

            lookUpEditClient.Properties.Columns.Clear();
            lookUpEditClient.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                    "ClientName", "Комитент"));
        }

        // ===================== SAVE =====================
        private void simpleButtonSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            if (simpleButtonSave.Text == "Внеси")
                InsertInvoice();
            else
                UpdateInvoice();
        }

        // ===================== INSERT =====================
        private void InsertInvoice()
        {
            taFakturi.Insert(
                textEditInvoiceNumber.Text,
                dateEditInvoiceDate.DateTime,
                Convert.ToInt32(lookUpEditClient.EditValue),
                memoEditDescription.Text,
                Convert.ToDecimal(textEditAmount.EditValue),
                false,
                null,
                DateTime.Now);

            LoadFakturi();
            Reset();
        }

        // ===================== UPDATE =====================
        private void UpdateInvoice()
        {
            DataRow row = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
            int id = Convert.ToInt32(row["ID"]);
            bool currentStatus = Convert.ToBoolean(row["Status"]);

            taFakturi.Update(
                textEditInvoiceNumber.Text,
                dateEditInvoiceDate.DateTime,
                Convert.ToInt32(lookUpEditClient.EditValue),
                memoEditDescription.Text,
                Convert.ToDecimal(textEditAmount.EditValue),
                currentStatus,
                DateTime.Now,
                DateTime.Now,
                id);

            LoadFakturi();
            Reset();
        }

        // ===================== DELETE =====================
        private void gridControl1_EmbeddedNavigator_ButtonClick(
            object sender,
            NavigatorButtonClickEventArgs e)
        {
            if (e.Button.ButtonType != NavigatorButtonType.Remove)
                return;

            if (MessageBox.Show(
                "Дали сте сигурни?",
                "Потврда",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                e.Handled = true;
                return;
            }

            DataRow row = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
            taFakturi.Delete(Convert.ToInt32(row["ID"]));

            e.Handled = true;
            LoadFakturi();
        }

        // ===================== GRID DOUBLE CLICK =====================
        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            GridView view = sender as GridView;
            GridHitInfo hit = view.CalcHitInfo(
                view.GridControl.PointToClient(Control.MousePosition));

            if (!hit.InRow) return;

            textEditInvoiceNumber.EditValue = view.GetRowCellValue(hit.RowHandle, "InvoiceNumber");
            dateEditInvoiceDate.EditValue = view.GetRowCellValue(hit.RowHandle, "InvoiceDate");
            lookUpEditClient.EditValue = view.GetRowCellValue(hit.RowHandle, "ClientID");
            memoEditDescription.EditValue = view.GetRowCellValue(hit.RowHandle, "Description");
            textEditAmount.EditValue = view.GetRowCellValue(hit.RowHandle, "Amount");

            simpleButtonSave.Text = "Измени";
        }

        // ===================== RESET =====================
        private void Reset()
        {
            textEditInvoiceNumber.EditValue = null;
            dateEditInvoiceDate.DateTime = DateTime.Today;
            lookUpEditClient.EditValue = null;
            memoEditDescription.EditValue = null;
            textEditAmount.EditValue = Decimal.Zero;

            simpleButtonSave.Text = "Внеси";
            errorProvider.ClearErrors();
        }

        // ===================== VALIDATION =====================
        private bool ValidateFields()
        {
            errorProvider.ClearErrors();
            bool ok = true;

            if (string.IsNullOrEmpty(textEditInvoiceNumber.Text))
            {
                errorProvider.SetError(textEditInvoiceNumber, "Број на фактура е задолжителен");
                ok = false;
            }

            if (lookUpEditClient.EditValue == null)
            {
                errorProvider.SetError(lookUpEditClient, "Изберете комитент");
                ok = false;
            }

            if (textEditAmount.EditValue == null)
            {
                errorProvider.SetError(textEditAmount, "Внесете износ");
                ok = false;
            }

            return ok;
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Reset();
        }

        // ===================== STATUS SAVE =====================
        private void gridView1_CellValueChanged(
            object sender,
            DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName != "Status") return;

            int id = Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, "ID"));
            bool status = Convert.ToBoolean(e.Value);

            taFakturi.UpdateStatus(status, id);

            // Refresh row style immediately
            gridView1.RefreshRow(e.RowHandle);
        }

        // ===================== ROW COLOR =====================
        private void gridView1_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (e.RowHandle < 0) return;

            GridView view = sender as GridView;
            object val = view.GetRowCellValue(e.RowHandle, "Status");
            if (val == DBNull.Value) return;

            bool status = Convert.ToBoolean(val);

            if (status)
                e.Appearance.BackColor = System.Drawing.Color.FromArgb(220, 255, 220); // light green
            else
                e.Appearance.BackColor = System.Drawing.Color.FromArgb(255, 220, 220); // light red

            e.HighPriority = true;
        }
    }
}
