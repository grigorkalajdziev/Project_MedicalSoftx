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
    public partial class PregledTerminiVraboteni_UserControl : DevExpress.XtraEditors.XtraUserControl
    {
        object ID;
        DataSet ds = new DataSet();        

        public PregledTerminiVraboteni_UserControl()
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
        }       

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Reset();
        }

        void Reset()
        {
            lookUpVraboteni.EditValue = null;
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            PregledTerminiVraboteni report = new PregledTerminiVraboteni();
            printControl1.PrintingSystem = report.PrintingSystem;

            report.Parameters["Vraboten"].Value = lookUpVraboteni.Text.ToString();            
            report.RequestParameters = false;

            ExportOptions options = report.ExportOptions;
            options.PrintPreview.ShowOptionsBeforeExport = false;
            report.ShowPrintMarginsWarning = false;

            report.CreateDocument();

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
