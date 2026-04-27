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
    public partial class PregledMesecenIzvestajPoNacinPlakanje_UserControl : DevExpress.XtraEditors.XtraUserControl
    {

        public PregledMesecenIzvestajPoNacinPlakanje_UserControl()
        {
            InitializeComponent();
            GodinaSpinEdit.EditValue = DateTime.Now.Year;
            MesecComboBoxEdit.EditValue = DateTime.Now.Month;
        }        
        
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Reset();          
        }

        void Reset()
        {
            GodinaSpinEdit.EditValue = DateTime.Now.Year;
            MesecComboBoxEdit.EditValue = DateTime.Now.Month;                 
        }      

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            int year = Convert.ToInt32(GodinaSpinEdit.EditValue);
            int month = Convert.ToInt32(MesecComboBoxEdit.Text);

            MescenIzvestajPoNacinPlakanje report = new MescenIzvestajPoNacinPlakanje();

            printControl1.PrintingSystem = report.PrintingSystem;

            report.Parameters["Year"].Value = year;
            report.Parameters["Month"].Value = month;

            report.Parameters["Year"].Visible = false;
            report.Parameters["Month"].Visible = false;

            report.RequestParameters = false;

            ExportOptions options = report.ExportOptions;
            options.PrintPreview.ShowOptionsBeforeExport = false;
            report.ShowPrintMarginsWarning = false;

            report.CreateDocument();
        }

        private void dateEditDatum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }                 
                       
    }
}
