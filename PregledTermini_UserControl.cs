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
using DevExpress.DataAccess.Sql;

namespace DXApplication1
{
    public partial class PregledTermini_UserControl : DevExpress.XtraEditors.XtraUserControl
    {
        object ID;
        DataSet dsKorisnici = new DataSet();

        public PregledTermini_UserControl()
        {
            InitializeComponent();
            SetBindings();
        }

        private void SetBindings()
        {
            Pacienti();
        }

        private void Pacienti()
        {
            try
            {
                AutoCompleteStringCollection dataPrezime = new AutoCompleteStringCollection();
                AutoCompleteStringCollection dataIme = new AutoCompleteStringCollection();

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
            textEditIme.EditValue = null;
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {

            PregledTermini report = new PregledTermini();
            printControl1.PrintingSystem = report.PrintingSystem;

            report.Parameters["Subject"].Value = textEditIme.Text.ToString();
            report.RequestParameters = false;

            ExportOptions options = report.ExportOptions;
            options.PrintPreview.ShowOptionsBeforeExport = false;
            report.ShowPrintMarginsWarning = false;

            report.CreateDocument();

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
    }
}
