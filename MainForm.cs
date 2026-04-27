using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Skins;
using DevExpress.LookAndFeel;
using DevExpress.UserSkins;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Localization;
using System.Data.SqlClient;
using DevExpress.XtraBars.Docking2010.Views.WindowsUI;
using DevExpress.XtraBars.Docking2010.Customization;
using DevExpress.XtraScheduler.Services;
using DevExpress.XtraScheduler.Commands;
using DevExpress.Utils.Menu;
using DevExpress.XtraScheduler.Native;
using System.Diagnostics;
using System.IO;
using DevExpress.XtraEditors;


namespace DXApplication1
{
    public partial class MainForm : RibbonForm
    {
        List<Appointment> collection = new List<Appointment>();

        public string r;
        public string uloga;
        Timer timer = new Timer();
        object ID;
      
        public MainForm()
        {
            SchedulerLocalizer.Active = new ContextMenuClass.MyLocalizer();
            InitializeComponent();
            
            schedulerControl.Start = System.DateTime.Now;

            schedulerControl.ActiveViewType = SchedulerViewType.WorkWeek;
            schedulerControl.WorkWeekView.ShowFullWeek = true;           

            VisualStyleInit();
            DevExpress.Skins.SkinManager.EnableFormSkins();
            this.Text = ProgramNameClass.NameProgram();            
         
            schedulerSplitContainerControl.Panel1.Controls.Clear();

            timer.Tick += timer1_Tick;
            timer.Start();

        }      

        private void schedulerControl_EditAppointmentFormShowing(object sender, AppointmentFormEventArgs e)
        {
            DevExpress.XtraScheduler.SchedulerControl scheduler = ((DevExpress.XtraScheduler.SchedulerControl)(sender));
            DXApplication1.OutlookAppointmentForm form = new DXApplication1.OutlookAppointmentForm(scheduler, e.Appointment, e.OpenRecurrenceForm);
            try
            {
                e.DialogResult = form.ShowDialog();
                e.Handled = true;
            }
            finally
            {
                form.Dispose();
            }

        }

        private void MainForm_Load(object sender, EventArgs e)
        {            
            this.valeoDataSet = new ValeoDataSet();

            // Bind the scheduler storage to appointment data.   
            this.schedulerControl.DataStorage.Appointments.DataSource = valeoDataSet.Appointments;

            // Load data to the 'SchedulerTestDataSet.Appointments' table.    
            this.appointmentsTableAdapter = new ValeoDataSetTableAdapters.AppointmentsTableAdapter();
            this.appointmentsTableAdapter.Connection = ConnectionString.GetConnection();
            this.appointmentsTableAdapter.Fill(valeoDataSet.Appointments);
            
            // Bind the scheduler storage to resource data.   
            this.schedulerControl.DataStorage.Resources.DataSource = valeoDataSet.Korisnici;

            // Load data to the 'ShedulerBindingTestDataSet.Resources' table.    
            this.korisniciTableAdapter = new ValeoDataSetTableAdapters.KorisniciTableAdapter();
            this.korisniciTableAdapter.Connection = ConnectionString.GetConnection();
            this.korisniciTableAdapter.Fill(valeoDataSet.Korisnici);

            GroupItem_Roles();
            Roles();

            schedulerSplitContainerControl.Panel1.Controls.Add(new DnevenPrometPacienti_UserControl(uloga));
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;  

            this.schedulerControl.DataStorage.AppointmentsInserted += new PersistentObjectsEventHandler(Storage_AppointmentsModified);
            this.schedulerControl.DataStorage.AppointmentsChanged += new PersistentObjectsEventHandler(Storage_AppointmentsModified);
            this.schedulerControl.DataStorage.AppointmentsDeleted += new PersistentObjectsEventHandler(Storage_AppointmentsModified);            
        }

        void Storage_AppointmentsModified(object sender, PersistentObjectsEventArgs e)
        {
            this.appointmentsTableAdapter.Adapter.Update(this.valeoDataSet);
        }      

        private void schedulerControl_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.Menu.Id == SchedulerMenuItemId.DefaultMenu)
            {
                e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewRecurringAppointment);
                e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewRecurringEvent);
                e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewAllDayEvent);
                e.Menu.RemoveMenuItem(SchedulerMenuItemId.EditSeries);
                
                // Find the "New Appointment" menu item and rename it.
                SchedulerMenuItem item = e.Menu.GetMenuItemById(SchedulerMenuItemId.NewAppointment);
                if (item != null) item.Caption = "&Нов термин";

                //item = e.Menu.GetMenuItemById(SchedulerMenuItemId.NewAllDayEvent);
                //if (item != null) item.Caption = "&Нов целодневен настан";

                //item = e.Menu.GetMenuItemById(SchedulerMenuItemId.GotoDate);
                //if (item != null) item.Caption = "&Оди до датум";

                item = e.Menu.GetMenuItemById(SchedulerMenuItemId.GotoToday);
                if (item != null) item.Caption = "&Денес";

                SchedulerPopupMenu itemChangeViewTo = e.Menu.GetPopupMenuById(SchedulerMenuItemId.SwitchViewMenu);
                if (itemChangeViewTo != null) itemChangeViewTo.Caption = "&Промени го прегледот";

                SchedulerMenuCheckItem itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToDayView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Дневен преглед";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToWorkWeekView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Преглед на работна недела";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToWeekView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Неделен преглед";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToMonthView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Месечен преглед";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToFullWeekView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Цела недела";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToAgendaView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Преглед агенда";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToGanttView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Преглед Gantt";

                e.Menu.Items.Add(new SchedulerMenuItem("Залепи                                   Ctrl+V", PasteClickHandler, imageCollection1.Images[2]));
            }
            // Check if it's the appointment menu.
            if (e.Menu.Id == SchedulerMenuItemId.AppointmentMenu)
            {             

                e.Menu.RemoveMenuItem(SchedulerMenuItemId.EditSeries);
                SchedulerMenuItem item = e.Menu.GetMenuItemById(SchedulerMenuItemId.OpenAppointment);
                if (item != null) item.Caption = "&Отвори го терминот";

                e.Menu.Items.Add(new SchedulerMenuItem("Сечи                                       Ctrl+X", CutClickHandler, imageCollection1.Images[0]));
                e.Menu.Items.Add(new SchedulerMenuItem("Копирај                                  Ctrl+C", CopyClickHandler, imageCollection1.Images[1]));
                e.Menu.Items.Add(new SchedulerMenuItem("Залепи                                   Ctrl+V", PasteClickHandler, imageCollection1.Images[2]));

                item = e.Menu.GetMenuItemById(SchedulerMenuItemId.DeleteAppointment);
                if (item != null) item.Caption = "&Избриши го терминот";
               
            }

            if (e.Menu.Id == SchedulerMenuItemId.AppointmentDragMenu)
            {

                SchedulerMenuItem item = e.Menu.GetMenuItemById(SchedulerMenuItemId.AppointmentDragCopy);
                if (item != null) item.Caption = "&Копирај";

                item = e.Menu.GetMenuItemById(SchedulerMenuItemId.AppointmentDragMove);
                if (item != null) item.Caption = "&Премести";

                item = e.Menu.GetMenuItemById(SchedulerMenuItemId.AppointmentDragCancel);
                if (item != null) item.Caption = "&Откажи";
            }

            if (e.Menu.Id == SchedulerMenuItemId.RulerMenu)
            {
                e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewRecurringAppointment);
                e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewRecurringEvent);
                e.Menu.RemoveMenuItem(SchedulerMenuItemId.NewAllDayEvent);

                // Find the "New Appointment" menu item and rename it.
                SchedulerMenuItem item = e.Menu.GetMenuItemById(SchedulerMenuItemId.NewAppointment);
                if (item != null) item.Caption = "&Нов термин";

                item = e.Menu.GetMenuItemById(SchedulerMenuItemId.GotoDate);
                if (item != null) item.Caption = "&Оди до датум";

                item = e.Menu.GetMenuItemById(SchedulerMenuItemId.GotoToday);
                if (item != null) item.Caption = "&Денес";

                SchedulerPopupMenu itemChangeViewTo = e.Menu.GetPopupMenuById(SchedulerMenuItemId.SwitchViewMenu);
                if (itemChangeViewTo != null) itemChangeViewTo.Caption = "&Промени го прегледот";

                SchedulerMenuCheckItem itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToDayView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Дневен преглед";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToWorkWeekView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Преглед на работна недела";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToWeekView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Неделен преглед";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToMonthView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Месечен преглед";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToFullWeekView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Цела недела";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToAgendaView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Преглед агенда";

                itemCheckViewTo = e.Menu.GetMenuCheckItemById(SchedulerMenuItemId.SwitchToGanttView);
                if (itemCheckViewTo != null) itemCheckViewTo.Caption = "&Преглед Gantt";
                
            }
            //ISchedulerCommandFactoryService service = schedulerControl.GetService<ISchedulerCommandFactoryService>();
            //SchedulerCommand cmd = service.CreateCommand(SchedulerCommandId.SwitchToGroupByResource);
            //SchedulerMenuItemCommandWinAdapter menuItemCommandAdapter =  new SchedulerMenuItemCommandWinAdapter(cmd);
            //DXMenuItem menuItem = (DXMenuItem)menuItemCommandAdapter.CreateMenuItem(DXMenuItemPriority.Normal);
            //menuItem.BeginGroup = true;
            //e.Menu.Items.Add(menuItem);

            // Insert a new item into the Scheduler popup menu and handle its click event.           
         
        }
        public void CopyClickHandler(object sender, EventArgs e)
        {
            if (schedulerControl.SelectedAppointments.Count != 0)
                collection = schedulerControl.SelectedAppointments.ToList();           
        }
        public void CutClickHandler(object sender, EventArgs e)
        {
            if (schedulerControl.SelectedAppointments.Count != 0)
                collection = schedulerControl.SelectedAppointments.ToList();
            schedulerControl.DeleteSelectedAppointments();            
        }
        public void PasteClickHandler(object sender, EventArgs e)
        {
            if (collection.Count != 0 && schedulerControl.SelectedInterval.Duration != TimeSpan.Zero)
            {
                foreach (Appointment apt in collection)
                {
                    Appointment newAppointment = apt.Copy();
                    newAppointment.Start = schedulerControl.SelectedInterval.Start;
                    newAppointment.End = schedulerControl.SelectedInterval.End;

                    schedulerControl.DataStorage.Appointments.Add(newAppointment);

                    this.appointmentsTableAdapter.Adapter.Update(this.valeoDataSet);
                    this.valeoDataSet.AcceptChanges();
                }
            }
        }

        public string DefaultSkinName;
        const string RegVisualStyleName = "VisualStyle";
        const string RegDefaultSkinName = "DefaultSkinName";
        public void VisualStyleInit()
        {
            DefaultSkinName = (string)GetValueFromRegistry(RegVisualStyleName, RegDefaultSkinName, defaultLookAndFeel1.LookAndFeel.ActiveSkinName);
            defaultLookAndFeel1.LookAndFeel.SkinName = DefaultSkinName;

            var settings = Properties.Settings.Default;
            if (!String.IsNullOrEmpty(settings.SkinName))
            {
                if (!String.IsNullOrEmpty(settings.SkinName))
                {
                    UserLookAndFeel.Default.SetSkinStyle(settings.SkinName, settings.Palette);
                }
                else
                    UserLookAndFeel.Default.SetSkinStyle(settings.SkinName);
            }
        }

        public static object GetValueFromRegistry(string KeyName, string ValueName, object DefaultValue)
        {
            try
            {
                Microsoft.Win32.RegistryKey regKey = GetRegistryKey(KeyName);
                object o = regKey.GetValue(ValueName, DefaultValue); ;
                regKey.Close();
                return o;
            }
            catch { return DefaultValue; }
        }

        static Microsoft.Win32.RegistryKey GetRegistryKey(string KeyName)
        {
            try
            {
                Microsoft.Win32.RegistryKey regKey = Application.UserAppDataRegistry.OpenSubKey(KeyName, true);
                if (regKey == null)
                {
                    regKey = Application.UserAppDataRegistry.CreateSubKey(KeyName);
                }
                return regKey;
            }
            catch
            {
                return null;
            }
        }


        public static void SaveToRegistry(string KeyName, string ValueName, string value)
        {
            try
            {
                Microsoft.Win32.RegistryKey regKey = GetRegistryKey(KeyName);
                using (regKey)
                {
                    regKey.SetValue(ValueName, value, Microsoft.Win32.RegistryValueKind.String);
                }
            }
            catch { }
        }       

        private void PregledNaTermini_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new PregledTermini_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;  

            calendarToolsRibbonPageCategory1.Visible = false;
            
        }  

        private void VnesuvanjePacientiBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new DnevenPrometPacienti_UserControl(uloga));
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;  
            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);           
           
        }

        private void calendarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(schedulerControl);

            valeoDataSet.Appointments.Clear();
            appointmentsTableAdapter.Fill(valeoDataSet.Appointments);

            schedulerControl.RefreshData();
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;
            ribbonControl.SelectPage(homeRibbonPage1);           
        }

        private void openScheduleItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new DnevenPrometPacienti_UserControl(uloga));
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;  
            PregledPacientiGroup.Expanded = true;
            calendarToolsRibbonPageCategory1.Visible = false;           
          
        }

        private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Pacienti_UserControl(uloga));
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;  

            PregledPacientiGroup.Expanded = true;
            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);           
          
        }

        private void PacientiBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Pacienti_UserControl(uloga));
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;  

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);           
           
        }

        private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(schedulerControl);
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;  
            TerminiGroup.Expanded = true;
            ribbonControl.SelectPage(homeRibbonPage1);            
           
        }

        private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Dijagnozi_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;  

            DijagnoziGroup.Expanded = true;
            calendarToolsRibbonPageCategory1.Visible = false;           
           
        }

        private void DijagnozinavBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Dijagnozi_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;      

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);            
          
        }

        private void MedicinskaIstorijaBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new MedicinskaIstorija_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true; 

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);           
           
        }

        private void PregledMesecenDetalno_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new PregledMesecenDetalno_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
           
        }  
        private void barButtonItem6_ItemClick(object sender, ItemClickEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Korisnici_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            PodesuvanjeGroup.Expanded = true;
            calendarToolsRibbonPageCategory1.Visible = false;
           
        }

        private void KorisnicinavBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Korisnici_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;
            PodesuvanjeGroup.Expanded = true;
            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);            
            
        }

        private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Podesuvanje_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            PodesuvanjeGroup.Expanded = true;
            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);            
           
        }

        private void PodesuvanjenavBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Podesuvanje_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;
            calendarToolsRibbonPageCategory1.Visible = false;
             ribbonControl.SelectPage(fileRibbonPage1);            
           
        }      

        private void dnevenIzvestajBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();

            r = "XtraReport1";

            var myContro2 = new Reports_UserControl();
            myContro2.Report = r;
            //splitContainerControl.Panel2.Controls.Add(myContro2);

            schedulerSplitContainerControl.Panel1.Controls.Add(myContro2);
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);            
          
        }

        private void mesecenIzvestajBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();

            r = "XtraReport2";

            var myContro2 = new Reports_UserControl();
            myContro2.Report = r;
            //splitContainerControl.Panel2.Controls.Add(myContro2);

            schedulerSplitContainerControl.Panel1.Controls.Add(myContro2);
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);          

        }

        private void Rodendeni_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();

            r = "XtraReport4";

            var myContro2 = new Reports_UserControl();
            myContro2.Report = r;           

            schedulerSplitContainerControl.Panel1.Controls.Add(myContro2);
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
          
        }   

        private void godisenIzvestajBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();

            r = "XtraReport3";

            var myContro2 = new Reports_UserControl();
            myContro2.Report = r;
            //splitContainerControl.Panel2.Controls.Add(myContro2);

            schedulerSplitContainerControl.Panel1.Controls.Add(myContro2);
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
           
        }

        private void PregledNaTerminiPoVraboteni_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new PregledTerminiVraboteni_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
           
        }       

        public string LabelText
        {
            get { return this.siInfo.Caption; }
            set { this.siInfo.Caption = value; }
        }
        public object LabelID
        {
            get { return ID; }
            set { ID = value; }
        }

        public void Roles()
        {
            UlogaSP();
        }
        public void UlogaSP()
        {
            dpKorisnici dpKorisnici = new dpKorisnici();
            DataSet dsKorisnici = new DataSet();
            
            dsKorisnici = dpKorisnici.GetDataByKey(Convert.ToInt32(ID));
            uloga = dsKorisnici.Tables["Korisnici"].Rows[0]["Uloga"].ToString();
        }

        private void iExit_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (MyCustomMsgBox.Show("Дали сакате да излезете од програмата?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
            {
                var settings = Properties.Settings.Default;
                settings.SkinName = UserLookAndFeel.Default.SkinName;
                settings.Palette = UserLookAndFeel.Default.ActiveSvgPaletteName;
                settings.Save();

                defaultLookAndFeel1.LookAndFeel.SkinName = UserLookAndFeel.Default.SkinName;
                SaveToRegistry(RegVisualStyleName, RegDefaultSkinName, defaultLookAndFeel1.LookAndFeel.SkinName);

                CreateBackUP();
                Application.ExitThread();           
                
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                if (MyCustomMsgBox.Show("Дали сакате да излезете од програмата?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
                {
                    var settings = Properties.Settings.Default;
                    settings.SkinName = UserLookAndFeel.Default.SkinName;
                    settings.Palette = UserLookAndFeel.Default.ActiveSvgPaletteName;
                    settings.Save();

                    defaultLookAndFeel1.LookAndFeel.SkinName = UserLookAndFeel.Default.SkinName;
                    SaveToRegistry(RegVisualStyleName, RegDefaultSkinName, defaultLookAndFeel1.LookAndFeel.SkinName);

                    CreateBackUP();
                    Application.ExitThread();                  
                   
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MyCustomMsgBox.Show("Дали сакате да излезете од програмата?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
            {
                var settings = Properties.Settings.Default;
                settings.SkinName = UserLookAndFeel.Default.SkinName;
                settings.Palette = UserLookAndFeel.Default.ActiveSvgPaletteName;
                settings.Save();

                defaultLookAndFeel1.LookAndFeel.SkinName = UserLookAndFeel.Default.SkinName;
                SaveToRegistry(RegVisualStyleName, RegDefaultSkinName, defaultLookAndFeel1.LookAndFeel.SkinName);

                CreateBackUP();
                Application.ExitThread();              
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void CreateBackUP()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("CreateBackUpDB", ConnectionString.GetConnection());
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer.Interval = (1000) * (1);              // Timer will tick every second
            timer.Enabled = true;                     // Enable the timer           

            barStaticDatum.Caption = "Датум: " + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString();           
        }

        private void GroupItem_Roles()
        {
            if (uloga == "Administrator")
            {
                dnevenPregled.Visible = true;
                mesecenPregled.Visible = true;
                GodisenPregled.Visible = true;               
                ribbonPageGroup2.Visible = true;
                PregledMesecenDetalno.Visible = true;
                PregledNaTerminiPoVraboteni.Visible = true;
                PodesuvanjeGroup.Visible = true;
                PregledNaTermini.Visible = true;
                TrosociGroup.Visible = true;
                navBarItem_MesecenIzvestajPoVraboten.Visible = true;
                navBarItem_MesecenIzvestajPoUsluigi.Visible = true;
                navBarItem_MesecenIzvestajZaBonusi.Visible = true;
                navBarItem_MesecenIzvestajPoNacinPlakanje.Visible = true;
                barButtonItem7.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            }
            else
            {
                dnevenPregled.Visible = false;
                mesecenPregled.Visible = false;
                GodisenPregled.Visible = false;               
                ribbonPageGroup2.Visible = false;
                PregledMesecenDetalno.Visible = false;
                PregledNaTerminiPoVraboteni.Visible = false;
                PodesuvanjeGroup.Visible = false;
                PregledNaTermini.Visible = false;
                TrosociGroup.Visible = false;
                navBarItem_MesecenIzvestajPoVraboten.Visible = false;
                navBarItem_MesecenIzvestajPoUsluigi.Visible = false;
                navBarItem_MesecenIzvestajZaBonusi.Visible = false;
                navBarItem_MesecenIzvestajPoNacinPlakanje.Visible = false;
                barButtonItem7.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            }
        }


       
        private void schedulerControl_KeyDown(object sender, KeyEventArgs e)
        {
            //Ctrl+C  
            if (e.Control & e.KeyCode == Keys.C)
            {
                if (schedulerControl.SelectedAppointments.Count != 0)
                    collection = schedulerControl.SelectedAppointments.ToList();
            }
            if (e.Control & e.KeyCode == Keys.X)
            {
                if (schedulerControl.SelectedAppointments.Count != 0)
                    collection = schedulerControl.SelectedAppointments.ToList();
                schedulerControl.DeleteSelectedAppointments();  
            }
            //Ctrl+V  
            if (e.Control & e.KeyCode == Keys.V)
            {
                if (collection.Count != 0 && schedulerControl.SelectedInterval.Duration != TimeSpan.Zero)
                {
                    foreach (Appointment apt in collection)
                    {
                        Appointment newAppointment = apt.Copy();                        
                        newAppointment.Start = schedulerControl.SelectedInterval.Start;
                        newAppointment.End = schedulerControl.SelectedInterval.End;                        
                        
                        schedulerControl.DataStorage.Appointments.Add(newAppointment);

                        this.appointmentsTableAdapter.Adapter.Update(this.valeoDataSet);
                        this.valeoDataSet.AcceptChanges();
                    }
                }
            }
        }

        private void schedulerControl_CustomizeAppointmentFlyout(object sender, CustomizeAppointmentFlyoutEventArgs e)
        {
            e.ShowReminder = false;            
        }

        private void backstageViewButtonItem1_ItemClick(object sender, BackstageViewItemEventArgs e)
        {
            if (MyCustomMsgBox.Show("Дали сакате да излезете од програмата?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
            {
                defaultLookAndFeel1.LookAndFeel.SkinName = UserLookAndFeel.Default.SkinName;
                SaveToRegistry(RegVisualStyleName, RegDefaultSkinName, defaultLookAndFeel1.LookAndFeel.SkinName);

                CreateBackUP();
                Application.ExitThread();

            }
        }

        private void backstageViewButtonItem2_ItemClick(object sender, BackstageViewItemEventArgs e)
        {
            if (MyCustomMsgBox.Show("Дали сте сигурни дека треба да се затвори дневниот промет?", ProgramNameClass.NameProgram(), "Да", "Не") == DialogResult.Yes)
            {
                try
                {
                    DnevenPrometPacienti_UserControl dp_UC = new DnevenPrometPacienti_UserControl(uloga);

                    int Rows = dp_UC.gridView1.RowCount;
                    double RowsSum = Convert.ToInt32(CellSum());

                    SqlCommand cmd = new SqlCommand("InsertMI", ConnectionString.GetConnection());
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@VkupenPromet", SqlDbType.BigInt)).Value = RowsSum;
                    cmd.Parameters.Add(new SqlParameter("@VkupenBrojUslugi", SqlDbType.BigInt)).Value = Rows;
                    cmd.Parameters.Add(new SqlParameter("@Datum", SqlDbType.SmallDateTime)).Value = DateTime.Now.ToShortDateString();
                    cmd.ExecuteNonQuery();

                    schedulerSplitContainerControl.Panel1.Controls.Clear();
                    schedulerSplitContainerControl.Panel1.Controls.Add(new DnevenPrometPacienti_UserControl(uloga));
                    schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
                    schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;
                    PregledPacientiGroup.Expanded = true;
                    calendarToolsRibbonPageCategory1.Visible = false;
                   
                    MyCustomMsgBox2.Show("Дневниот промет е успешно затворен.", ProgramNameClass.NameProgram(), "OK");
                }
                catch (Exception ex)
                {
                    MyCustomMsgBox2.Show("Дневниот промет не е успешно затворен!" + ex.ToString(), ProgramNameClass.NameProgram(), "OK");
                }
            }
        }

        private double CellSum()
        {
            DnevenPrometPacienti_UserControl dp_UC = new DnevenPrometPacienti_UserControl(uloga);
            double sum = 0;
            for (int i = 0; i < dp_UC.gridView1.DataRowCount; ++i)
            {
                double d = 0;

                DataRow row = dp_UC.gridView1.GetDataRow(i);

                Double.TryParse(row["Cena"].ToString(), out d);
                sum += d;
            }

            return sum;
        }

        private void iAbout_ItemClick(object sender, ItemClickEventArgs e)
        {
            AboutBox1 AboutForm = new AboutBox1();

            AboutForm.Owner = this;

            AboutForm.ShowDialog();
        }

        private void Trosoci_NavBarItem1_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Trosoci_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;
            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
           
        }

        private void VlezniFakturi_navBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new VlezniFakturi_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;
            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
           
        }

        private void IzlezniFakturi_navBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new IzlezniFakturi_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;
            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
           
        }

        private void Komitenti_navBarItem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Komitenti_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;
            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
            
        }

        private void navBarItem_FinancialReport_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new PregledFinansiskiPregled_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
           
        }

        private void navBarItem_MesecenIzvestajPoVraboten_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new PregledMesecenIzvestajPoVraboten_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
          
        }

        private void navBarItem_MesecenIzvestajPoUsluigi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new PregledMesecenIzvestajPoUslugi_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
            
        }

        private void navBarItem_MesecenIzvestajZaBonusi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new PregledMesecenIzvestajZaBonusi_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
        }

        private void barButtonItem7_ItemClick(object sender, ItemClickEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new Trosoci_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            TrosociGroup.Expanded = true;
            calendarToolsRibbonPageCategory1.Visible = false;
        }

        private void navBarItem_MesecenIzvestajPoNacinPlakanje_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            schedulerSplitContainerControl.Panel1.Controls.Clear();
            schedulerSplitContainerControl.Panel1.Controls.Add(new PregledMesecenIzvestajPoNacinPlakanje_UserControl());
            schedulerSplitContainerControl.Panel1.Controls[0].Dock = DockStyle.Fill;
            schedulerSplitContainerControl.Panel1.Controls[0].Visible = true;

            calendarToolsRibbonPageCategory1.Visible = false;
            ribbonControl.SelectPage(fileRibbonPage1);
        }

        private void iHelp_ItemClick(object sender, ItemClickEventArgs e)
        {
            string pdfPath = Path.Combine(
                Application.StartupPath,
                "Manuals",
                "UserManual.pdf"
            );

            // Проверка дали постои PDF датотеката
            if (File.Exists(pdfPath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = pdfPath,
                    UseShellExecute = true
                });
            }
            else
            {
                XtraMessageBox.Show(
                    "Не е пронајдено корисничкото упатство (PDF).",
                    "Помош",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }        

    }
}