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
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.UI;
using DevExpress.XtraPrinting;
using DevExpress.Utils.Menu;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraGrid;


namespace DXApplication1
{
    public partial class Pacienti_UserControl : DevExpress.XtraEditors.XtraUserControl
    {
        DXErrorProvider errorProvider = new DXErrorProvider();
        int RedenBroj;
        DateTime Datum;
        string SifraPacient;
        string SifraPacientDetali;
        string Ime;

        public Pacienti_UserControl(string uloga)
        {
            InitializeComponent();
            SetBindings();

            if (uloga == "Administrator")
            {
                gridView1.Columns["Cena"].Visible = true;
                gridView2.Columns["Cena"].Visible = true;
                labelControl11.Visible = true;
                VkupnoTextEdit.Visible = true;
                simpleButton6.Visible = true;
            }
            else
            {
                gridView1.Columns["Cena"].Visible = false;
                gridView2.Columns["Cena"].Visible = false;
                labelControl11.Visible = false;
                VkupnoTextEdit.Visible = false;
                simpleButton6.Visible = false;
            }
        }

        private void SetBindings()
        {
            gridControl1.DataSource = dpPacienti.GetData();
            gridControl1.DataMember = "Pacienti";
            gridView1.MoveLast();

            gridView2.Columns["Zatvoreno"].OptionsColumn.AllowEdit = false;
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {

            if (RedenBroj != 0)
            {
                UpdateDnevenPregled(RedenBroj);
            }

        }      

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Reset();

            ButtonChange.Text = Resources.Resources.Show;
            errorProvider.ClearErrors();
        }

        void Reset()
        {
            textEditIme.EditValue = String.Empty;
            textEditPrezime.EditValue = String.Empty;
            textEditID.EditValue = String.Empty;
            textEditTelefon.EditValue = String.Empty;
            textEditUlica.EditValue = String.Empty;
            textEditDijagonza.EditValue = String.Empty;
            PredTerapijatextEdit1.EditValue = String.Empty;
            AimnezamemoEdit1.EditValue = String.Empty;
            TerapijamemoEdit2.EditValue = String.Empty;
            PreporkamemoEdit3.EditValue = String.Empty;
            PosleTretmanmemoEdit4.EditValue = String.Empty;
            VkupnoTextEdit.EditValue = String.Empty;
            DatumRaganje.EditValue = String.Empty;

            DatumRaganje.Properties.ReadOnly = true;
            PosleTretmanmemoEdit4.Properties.ReadOnly = true;
            PreporkamemoEdit3.Properties.ReadOnly = true;
            textEditIme.Properties.ReadOnly = true;
            textEditPrezime.Properties.ReadOnly = true;
            textEditID.Properties.ReadOnly = true;
            textEditUlica.Properties.ReadOnly = true;
            textEditTelefon.Properties.ReadOnly = true;
            textEditDijagonza.Properties.ReadOnly = true;
            PredTerapijatextEdit1.Properties.ReadOnly = true;
            AimnezamemoEdit1.Properties.ReadOnly = true;
            TerapijamemoEdit2.Properties.ReadOnly = true;
            PosleTretmanmemoEdit4.Properties.ReadOnly = true;
            SifraPacient = null;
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


        private void UpdateDnevenPregled(int sender)
        {
            SqlCommand cmd = new SqlCommand("UpdatePregledPacienti", ConnectionString.GetConnection());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.NVarChar)).Value = Convert.ToInt32(sender);
            cmd.Parameters.Add(new SqlParameter("@PreporakaSovet", SqlDbType.NVarChar)).Value = PreporkamemoEdit3.Text;
            cmd.Parameters.Add(new SqlParameter("@PosleTretman", SqlDbType.NVarChar)).Value = PosleTretmanmemoEdit4.Text;
            cmd.Parameters.Add(new SqlParameter("@Ime", SqlDbType.NVarChar)).Value = textEditIme.Text;
            cmd.Parameters.Add(new SqlParameter("@Prezime", SqlDbType.NVarChar)).Value = textEditPrezime.Text;
            cmd.Parameters.Add(new SqlParameter("@IDbr", SqlDbType.NVarChar)).Value = textEditID.Text;
            cmd.Parameters.Add(new SqlParameter("@DatumRaganje", SqlDbType.DateTime)).Value = DatumRaganje.Text;
            cmd.Parameters.Add(new SqlParameter("@UlicaBr", SqlDbType.NVarChar)).Value = textEditUlica.Text;
            cmd.Parameters.Add(new SqlParameter("@Telefon", SqlDbType.NVarChar)).Value = textEditTelefon.Text;
            cmd.Parameters.Add(new SqlParameter("@SifraPacient", SqlDbType.NVarChar)).Value = SifraPacient;
            cmd.ExecuteNonQuery();
            SetBindings();
            Reset();

        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            GridView view = (GridView)sender;
            GridHitInfo hitInfo = view.CalcHitInfo(view.GridControl.PointToClient(Control.MousePosition));
            if (hitInfo.InRow)
            {
                object id = view.GetRowCellValue(hitInfo.RowHandle, "ID");
                gridView2.Columns["Zatvoreno"].OptionsColumn.AllowEdit = false;
                if (id == null) return;
                Ime = gridView1.GetRowCellValue(hitInfo.RowHandle, "Ime").ToString();
                textEditIme.EditValue = Ime;
                textEditPrezime.EditValue = gridView1.GetRowCellValue(hitInfo.RowHandle, "Prezime");
                textEditID.EditValue = gridView1.GetRowCellValue(hitInfo.RowHandle, "IDBr");
                DatumRaganje.EditValue = gridView1.GetRowCellValue(hitInfo.RowHandle, "DatumRaganje");
                textEditUlica.EditValue = gridView1.GetRowCellValue(hitInfo.RowHandle, "UlicaBr");
                textEditTelefon.EditValue = gridView1.GetRowCellValue(hitInfo.RowHandle, "Telefon");
                VkupnoTextEdit.EditValue = gridView1.GetRowCellValue(hitInfo.RowHandle, "Cena");
                Datum = Convert.ToDateTime(gridView1.GetRowCellValue(hitInfo.RowHandle, "Datum"));
                SifraPacient = gridView1.GetRowCellValue(hitInfo.RowHandle, "SifraPacient").ToString();
                RedenBroj = ID(id);

                PosleTretmanmemoEdit4.Properties.ReadOnly = false;
                PreporkamemoEdit3.Properties.ReadOnly = false;
                textEditIme.Properties.ReadOnly = false;
                textEditPrezime.Properties.ReadOnly = false;
                textEditID.Properties.ReadOnly = false;
                DatumRaganje.Properties.ReadOnly = false;
                textEditUlica.Properties.ReadOnly = false;
                textEditTelefon.Properties.ReadOnly = false;
                textEditDijagonza.Properties.ReadOnly = false;
                PredTerapijatextEdit1.Properties.ReadOnly = false;
                AimnezamemoEdit1.Properties.ReadOnly = false;
                TerapijamemoEdit2.Properties.ReadOnly = false;
                PosleTretmanmemoEdit4.Properties.ReadOnly = false;


                textEditDijagonza.EditValue = String.Empty;
                PredTerapijatextEdit1.EditValue = String.Empty;
                AimnezamemoEdit1.EditValue = String.Empty;
                TerapijamemoEdit2.EditValue = String.Empty;
                PosleTretmanmemoEdit4.EditValue = String.Empty;
                PreporkamemoEdit3.EditValue = String.Empty;
            }

            ButtonChange.Text = Resources.Resources.Change;

        }

        private void gridView2_DoubleClick(object sender, EventArgs e)
        {
            GridView view = (GridView)sender;
            GridHitInfo hitInfo = view.CalcHitInfo(view.GridControl.PointToClient(Control.MousePosition));
            if (hitInfo.InRow)
            {

                try
                {
                    SifraPacientDetali = view.GetRowCellValue(hitInfo.RowHandle, "SifraPacientDetali").ToString();

                    if (SifraPacient == SifraPacientDetali)
                    {
                        if (Ime != String.Empty)
                        {
                            ButtonChange.Visible = true;
                            gridView2.Columns["Zatvoreno"].OptionsColumn.AllowEdit = true;

                            object id = view.GetRowCellValue(hitInfo.RowHandle, "ID");
                            object Dijagnoza = view.GetRowCellValue(hitInfo.RowHandle, "Dijagnoza");
                            object PredTerapija = view.GetRowCellValue(hitInfo.RowHandle, "PredTerapija");
                            object Naod = view.GetRowCellValue(hitInfo.RowHandle, "Naod");
                            object Terapija = view.GetRowCellValue(hitInfo.RowHandle, "Terapija");
                            object Zabeleska = view.GetRowCellValue(hitInfo.RowHandle, "Zabeleska");
                            object PosleTerapija = view.GetRowCellValue(hitInfo.RowHandle, "PosleTerapija");
                            object Iznos = view.GetRowCellValue(hitInfo.RowHandle, "Cena");

                            textEditDijagonza.EditValue = Dijagnoza.ToString();
                            PredTerapijatextEdit1.EditValue = PredTerapija.ToString();
                            AimnezamemoEdit1.EditValue = Naod.ToString();
                            TerapijamemoEdit2.EditValue = Terapija.ToString();
                            PreporkamemoEdit3.EditValue = Zabeleska.ToString();
                            PosleTretmanmemoEdit4.EditValue = PosleTerapija.ToString();
                            VkupnoTextEdit.Text = String.Format("{0:0.00}", Iznos);

                            RedenBroj = ID(id);
                        }
                    }
                }
                catch (Exception ex)
                { }
            }
        }

        private void textEditIme_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditIme.Text != String.Empty)
            {
                errorProvider.SetError(textEditIme, null);
            }
        }

        private void textEditPrezime_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditPrezime.Text != String.Empty)
            {
                errorProvider.SetError(textEditPrezime, null);
            }
        }

        private void CenatextEdit2_EditValueChanged(object sender, EventArgs e)
        {
            if (VkupnoTextEdit.Text != String.Empty)
            {
                errorProvider.SetError(VkupnoTextEdit, null);
            }
        }

        static int ID(object x)
        {
            int ID = Convert.ToInt32(x);
            int i = ID;
            return i;
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            Izvestaj report = new Izvestaj();

            if (textEditIme.Text != String.Empty) report.p_ImePrezime.Value = textEditIme.EditValue.ToString() + " " + textEditPrezime.EditValue.ToString();
            if (textEditID.Text != String.Empty) report.p_ID.Value = textEditID.EditValue.ToString();
            if (textEditDijagonza.Text != String.Empty) report.p_Dijagnoza.Value = textEditDijagonza.EditValue.ToString();
            if (AimnezamemoEdit1.Text != String.Empty) report.p_Naod.Value = AimnezamemoEdit1.EditValue.ToString();
            if (PosleTretmanmemoEdit4.Text != String.Empty) report.p_PosleTerapija.Value = PosleTretmanmemoEdit4.EditValue.ToString();
            if (PredTerapijatextEdit1.Text != String.Empty) report.p_PredTerapija.Value = PredTerapijatextEdit1.EditValue.ToString();
            if (textEditTelefon.Text != String.Empty) report.p_Telefon.Value = textEditTelefon.EditValue.ToString();
            if (TerapijamemoEdit2.Text != String.Empty) report.p_Terapija.Value = TerapijamemoEdit2.EditValue.ToString();
            if (textEditUlica.Text != String.Empty) report.p_UlicaBr.Value = textEditUlica.EditValue.ToString();
            if (PreporkamemoEdit3.Text != String.Empty) report.p_Zabeleska.Value = PreporkamemoEdit3.EditValue.ToString();
            if (VkupnoTextEdit.Text != String.Empty) report.p_Vkupno.Value = String.Format("{0:F}", VkupnoTextEdit.EditValue) + " ден.";

            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.ClosePreview, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Parameters, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(new PrintingSystemCommand[] { PrintingSystemCommand.SendFile, PrintingSystemCommand.SendGraphic,  
                                                       PrintingSystemCommand.SendMht, PrintingSystemCommand.SendPdf, PrintingSystemCommand.SendRtf, 
                                                       PrintingSystemCommand.SendTxt, PrintingSystemCommand.SendXls, PrintingSystemCommand.SendXlsx, 
                                                       PrintingSystemCommand.SendXps }, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Watermark, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.HandTool, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Background, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.MultiplePages, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Magnifier, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Scale, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.PageSetup, CommandVisibility.None);

            report.RequestParameters = false;
            report.ShowPrintMarginsWarning = false;

            ExportOptions options = report.ExportOptions;
            options.PrintPreview.ShowOptionsBeforeExport = false;

            report.ShowPreview();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        private void simpleButton6_Click(object sender, EventArgs e)
        {
            Potvrda report = new Potvrda();

            if (textEditIme.Text != String.Empty) report.p_ImePrezime.Value = "Цената на третманот за пациентот " + textEditIme.EditValue.ToString() + " " + textEditPrezime.EditValue.ToString() + " изнесува " + String.Format("{0:F}", VkupnoTextEdit.EditValue) + " денари.";

            if (VkupnoTextEdit.Text != String.Empty) report.p_Cena.Value = String.Format("{0:F}", VkupnoTextEdit.EditValue);

            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.ClosePreview, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Parameters, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(new PrintingSystemCommand[] { PrintingSystemCommand.SendFile, PrintingSystemCommand.SendGraphic,  
                                                       PrintingSystemCommand.SendMht, PrintingSystemCommand.SendPdf, PrintingSystemCommand.SendRtf, 
                                                       PrintingSystemCommand.SendTxt, PrintingSystemCommand.SendXls, PrintingSystemCommand.SendXlsx, 
                                                       PrintingSystemCommand.SendXps }, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Watermark, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.HandTool, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Background, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.MultiplePages, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Magnifier, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Scale, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.PageSetup, CommandVisibility.None);

            report.RequestParameters = false;
            report.ShowPrintMarginsWarning = false;

            ExportOptions options = report.ExportOptions;
            options.PrintPreview.ShowOptionsBeforeExport = false;

            report.ShowPreview();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        private void simpleButton7_Click(object sender, EventArgs e)
        {
            Report report = new Report();

            ExportOptions options = report.ExportOptions;

            if (textEditIme.Text != String.Empty) report.p_Name.Value = textEditIme.EditValue.ToString() + " " + textEditPrezime.EditValue.ToString();
            if (textEditDijagonza.Text != String.Empty) report.p_Diagnosis.Value = textEditDijagonza.EditValue.ToString();
            if (AimnezamemoEdit1.Text != String.Empty) report.p_Opinion.Value = AimnezamemoEdit1.EditValue.ToString();
            if (PosleTretmanmemoEdit4.Text != String.Empty) report.p_PhysicalFindings.Value = PosleTretmanmemoEdit4.EditValue.ToString();
            if (PredTerapijatextEdit1.Text != String.Empty) report.p_ObjComplaints.Value = PredTerapijatextEdit1.EditValue.ToString();
            if (TerapijamemoEdit2.Text != String.Empty) report.p_SubCoplaints.Value = TerapijamemoEdit2.EditValue.ToString();
            if (VkupnoTextEdit.Text != String.Empty) report.p_Price.Value = String.Format("{0:F}", VkupnoTextEdit.EditValue);

            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.ClosePreview, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Parameters, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(new PrintingSystemCommand[] { PrintingSystemCommand.SendFile, PrintingSystemCommand.SendGraphic,  
                                                       PrintingSystemCommand.SendMht, PrintingSystemCommand.SendPdf, PrintingSystemCommand.SendRtf, 
                                                       PrintingSystemCommand.SendTxt, PrintingSystemCommand.SendXls, PrintingSystemCommand.SendXlsx, 
                                                       PrintingSystemCommand.SendXps }, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Watermark, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.HandTool, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Background, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.MultiplePages, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.MultiplePages, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Magnifier, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Scale, CommandVisibility.None);
            report.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.PageSetup, CommandVisibility.None);

            report.RequestParameters = false;
            report.ShowPrintMarginsWarning = false;
            options.PrintPreview.ShowOptionsBeforeExport = false;
            report.ShowPreview();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

        }
             

        private void gridView2_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            GridView view = sender as GridView;
            if (e.Column.FieldName != "Zatvoreno") return;
            if (Convert.ToBoolean(e.CellValue) == true)
                e.Appearance.BackColor = Color.FromArgb(60, Color.Red);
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

        private void textEditID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEditUlica_KeyDown(object sender, KeyEventArgs e)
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

        private void textEditDijagonza_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void PredTerapijatextEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void AimnezamemoEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void TerapijamemoEdit2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void PreporkamemoEdit3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void PosleTretmanmemoEdit4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void OdDatumdateEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void DoDatumdateEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEdit3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void textEdit2_KeyDown(object sender, KeyEventArgs e)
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

        private void gridView2_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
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

        private void repositoryItemCheckEditZatvoreno_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit edit = sender as CheckEdit;
            if (edit.Checked)
            {
                try
                {
                   
                    if (SifraPacientDetali == null) return;
                    SqlCommand cmd = new SqlCommand("UpdatePacienti", ConnectionString.GetConnection());
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@SifraPacient", SqlDbType.NVarChar)).Value = SifraPacientDetali;
                    cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = RedenBroj;
                    cmd.Parameters.Add(new SqlParameter("@Zatvoreno", SqlDbType.Bit)).Value = true;
                    cmd.ExecuteNonQuery();

                    gridControl1.RefreshDataSource();                    
                   
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Услугата не е успешно затворена!" + ex.ToString(), Name.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                try
                {
                    

                    if (SifraPacientDetali == null) return;
                    SqlCommand cmd = new SqlCommand("UpdatePacienti", ConnectionString.GetConnection());
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@SifraPacient", SqlDbType.NVarChar)).Value = SifraPacientDetali;
                    cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = RedenBroj;
                    cmd.Parameters.Add(new SqlParameter("@Zatvoreno", SqlDbType.Bit)).Value = false;
                    cmd.ExecuteNonQuery();

                    gridControl1.RefreshDataSource();                    
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Услугата не е успешно отворена!" + ex.ToString(), Name.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }           
    }
}
