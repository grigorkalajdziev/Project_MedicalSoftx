using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraReports.UI;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Preview;
using DevExpress.LookAndFeel;
using DevExpress.XtraPrinting.Control;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.Native;
using System.Net.Mail;


namespace DXApplication1
{
    public partial class Reports_UserControl : UserControl
    {
        string reports;

        public Reports_UserControl()
        {
            InitializeComponent();
        }

        private void printControl1_Load(object sender, EventArgs e)
        {
            if (reports == Resources.Resources.Report1)
            {
                DnevenIzvestaj report = new DnevenIzvestaj();
                printControl1.PrintingSystem = report.PrintingSystem;

                ExportOptions options = report.ExportOptions;
                options.PrintPreview.ShowOptionsBeforeExport = false;
                report.ShowPrintMarginsWarning = false;

                report.CreateDocument();               
               
            }         

            if (reports == Resources.Resources.Report2)
            {
                MesecenIzvestaj report = new MesecenIzvestaj();
                printControl1.PrintingSystem = report.PrintingSystem;

                ExportOptions options = report.ExportOptions;
                options.PrintPreview.ShowOptionsBeforeExport = false;
                report.ShowPrintMarginsWarning = false;

                report.CreateDocument();
                
            }

            if (reports == Resources.Resources.Report3)
            {
                GodisenIzvestaj report = new GodisenIzvestaj();
                printControl1.PrintingSystem = report.PrintingSystem;

                ExportOptions options = report.ExportOptions;
                options.PrintPreview.ShowOptionsBeforeExport = false;
                report.ShowPrintMarginsWarning = false;

                report.CreateDocument();

            }

            if (reports == Resources.Resources.Report5)
            {
                RodendeniIzvestaj report = new RodendeniIzvestaj();
                printControl1.PrintingSystem = report.PrintingSystem;

                ExportOptions options = report.ExportOptions;
                options.PrintPreview.ShowOptionsBeforeExport = false;
                report.ShowPrintMarginsWarning = false;

                report.CreateDocument();
            }

            if (reports == Resources.Resources.Report6)
            {
                MesecenIzvestajPoUslugi report = new MesecenIzvestajPoUslugi();
                printControl1.PrintingSystem = report.PrintingSystem;

                ExportOptions options = report.ExportOptions;
                options.PrintPreview.ShowOptionsBeforeExport = false;
                report.ShowPrintMarginsWarning = false;

                report.CreateDocument();
            }
          
        }

        public string Report
        {
            set { reports = value; }
        } 
    }
}
