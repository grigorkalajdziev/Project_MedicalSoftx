using DevExpress.Utils.Menu;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraScheduler.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DXApplication1
{
    public class ContextMenuClass
    {
        public static string ChangeMenuItemCaptionOfGridView(DXMenuItem menuItem)
        {
            if (menuItem.Tag == null) return null;
            
            GridStringId id = (GridStringId)menuItem.Tag;

            string menuItemCaption = menuItem.Caption;
            switch (id)
            {
                case GridStringId.MenuColumnSortAscending:
                    return Resources.Resources.MenuColumnSortAscending;
                case GridStringId.MenuColumnSortDescending:
                    return Resources.Resources.MenuColumnSortDescending;
                case GridStringId.MenuColumnClearSorting:
                    return Resources.Resources.MenuColumnClearSorting;
                case GridStringId.MenuColumnBestFit:
                    return Resources.Resources.MenuColumnBestFit;
                case GridStringId.MenuColumnBestFitAllColumns:
                    return Resources.Resources.MenuColumnBestFitAllColumns;
                case GridStringId.MenuColumnClearFilter:
                    return Resources.Resources.MenuColumnClearFilter;
                case GridStringId.MenuColumnColumnCustomization:
                    return Resources.Resources.MenuColumnColumnCustomization;
                case GridStringId.MenuColumnFilter:
                    return Resources.Resources.MenuColumnFilter;
                case GridStringId.MenuColumnFilterEditor:
                    return Resources.Resources.MenuColumnFilterEditor;
                case GridStringId.MenuColumnGroup:
                    return Resources.Resources.MenuColumnGroup;
                case GridStringId.MenuColumnGroupBox:
                    return Resources.Resources.MenuColumnGroupBox;
                case GridStringId.MenuColumnRemoveColumn:
                    return Resources.Resources.MenuColumnRemoveColumn;
                case GridStringId.MenuColumnShowColumn:
                    return Resources.Resources.MenuColumnShowColumn;
                case GridStringId.MenuColumnUnGroup:
                    return Resources.Resources.MenuColumnUnGroup;
                case GridStringId.MenuGroupPanelClearGrouping:
                    return Resources.Resources.MenuGroupPanelClearGrouping;
                case GridStringId.MenuGroupPanelFullCollapse:
                    return Resources.Resources.MenuGroupPanelFullCollapse;
                case GridStringId.MenuGroupPanelFullExpand:
                    return Resources.Resources.MenuGroupPanelFullExpand;
                case GridStringId.MenuFooterAverage:
                    return Resources.Resources.MenuFooterAverage;
                case GridStringId.MenuFooterCount:
                    return Resources.Resources.MenuFooterCount;
                case GridStringId.MenuFooterMax:
                    return Resources.Resources.MenuFooterMax;
                case GridStringId.MenuFooterMin:
                    return Resources.Resources.MenuFooterMin;
                case GridStringId.MenuFooterNone:
                    return Resources.Resources.MenuFooterNone;
                case GridStringId.MenuFooterSum:
                    return Resources.Resources.MenuFooterSum;
                case GridStringId.MenuColumnSortGroupBySummaryMenu:
                    return Resources.Resources.MenuColumnSortGroupBySummaryMenu;
                case GridStringId.MenuColumnResetGroupSummarySort:
                    return Resources.Resources.MenuColumnResetGroupSummarySort;
                case GridStringId.MenuColumnFindFilterHide:
                    return Resources.Resources.MenuColumnFindFilterHide;
                case GridStringId.MenuColumnFindFilterShow:
                    return Resources.Resources.MenuColumnFindFilterShow;
                case GridStringId.MenuColumnAutoFilterRowHide:
                    return Resources.Resources.MenuColumnAutoFilterRowHide;
                case GridStringId.MenuColumnAutoFilterRowShow:
                    return Resources.Resources.MenuColumnAutoFilterRowShow;
                case GridStringId.MenuColumnClearAllSorting:
                    return Resources.Resources.MenuColumnClearAllSorting;
            }
            return menuItem.Caption;
        }

        public class MyLocalizer : SchedulerLocalizer
        {
            public override string GetLocalizedString(SchedulerStringId id)
            {
                switch (id)
                {
                    case SchedulerStringId.Caption_PrevAppointment:
                        return "Претходно закажување";
                    case SchedulerStringId.Caption_NextAppointment:
                        return "Следно закажување";
                    case SchedulerStringId.MenuCmd_5Minutes:
                        return "5 Минути";
                    case SchedulerStringId.MenuCmd_6Minutes:
                        return "6 Минути";
                    case SchedulerStringId.MenuCmd_10Minutes:
                        return "10 Минути";
                    case SchedulerStringId.MenuCmd_15Minutes:
                        return "15 Минути";
                    case SchedulerStringId.MenuCmd_20Minutes:
                        return "20 Минути";
                    case SchedulerStringId.MenuCmd_30Minutes:
                        return "30 Минути";
                    case SchedulerStringId.MenuCmd_60Minutes:
                        return "60 Минути";
                    case SchedulerStringId.MenuCmd_CustomizeTimeRuler:
                        return "Прилагодете го времето";
                    case SchedulerStringId.MenuCmd_GotoDate:
                        return "&Оди до датум";
                    case SchedulerStringId.MenuCmd_SwitchToTimelineView:
                        return "&Временски преглед";
                    case SchedulerStringId.MenuCmd_TimeScalesMenu:
                        return "&Мени по временски размери";
                    case SchedulerStringId.MenuCmd_TimeScaleCaptionsMenu:
                        return "&Мени по наслови по временски размери";
                    case SchedulerStringId.MenuCmd_TimeScaleYear:
                        return "&Година";
                    case SchedulerStringId.MenuCmd_TimeScaleQuarter:
                        return "&Квартал";
                    case SchedulerStringId.MenuCmd_TimeScaleMonth:
                        return "&Месец";
                    case SchedulerStringId.MenuCmd_TimeScaleWeek:
                        return "&Недела";
                    case SchedulerStringId.MenuCmd_TimeScaleHour:
                        return "&Сат";
                    case SchedulerStringId.MenuCmd_TimeScaleDay:
                        return "&Ден";
                    case SchedulerStringId.MenuCmd_GotoThisDay:
                        return "&Oди на овој ден";
                    case SchedulerStringId.MenuCmd_LabelAs:
                        return "&Услуга";
                    case SchedulerStringId.MenuCmd_AppointmentLabelNone:
                        return "&ФМС";
                    case SchedulerStringId.MenuCmd_AppointmentLabelImportant:
                        return "&Shockwave";
                    case SchedulerStringId.MenuCmd_AppointmentLabelBusiness:
                        return "&Dry-needling";
                    case SchedulerStringId.MenuCmd_AppointmentLabelMustAttend:
                        return "&Кинезитерапија";
                    case SchedulerStringId.MenuCmd_AppointmentLabelPersonal:
                        return "&Киропрактика";
                    case SchedulerStringId.MenuCmd_AppointmentLabelAnniversary:
                        return "&Масажа";
                    case SchedulerStringId.MenuCmd_AppointmentLabelVacation:
                        return "&Преглед";
                    case SchedulerStringId.MenuCmd_AppointmentLabelTravelRequired:
                        return "&Kinesio tape";
                    case SchedulerStringId.MenuCmd_AppointmentLabelPhoneCall:
                        return "&";
                    case SchedulerStringId.MenuCmd_AppointmentLabelNeedsPreparation:
                        return "&Електро терапија";
                    case SchedulerStringId.MenuCmd_AppointmentLabelBirthday:
                        return "&АЦТ";
                    case SchedulerStringId.MenuCmd_Free:
                        return "&Слободен";
                    case SchedulerStringId.MenuCmd_Busy:
                        return "&Зафатен";
                    case SchedulerStringId.MenuCmd_Tentative:
                        return "&Пробен";
                    case SchedulerStringId.MenuCmd_OutOfOffice:
                        return "&Надвор од канцеларија";
                    case SchedulerStringId.MenuCmd_WorkingElsewhere:
                        return "&Работa на друго место";
                    case SchedulerStringId.MenuCmd_ShowTimeAs:
                        return "&Прикажи го времето како";
                    case SchedulerStringId.AppointmentLabel_None:
                        return "ФМС";
                    case SchedulerStringId.AppointmentLabel_Important:
                        return "Shockwave";
                    case SchedulerStringId.AppointmentLabel_Business:
                        return "Dry-needling";
                    case SchedulerStringId.AppointmentLabel_MustAttend:
                        return "Кинезитерапија";
                    case SchedulerStringId.AppointmentLabel_Personal:
                        return "Киропрактика";
                    case SchedulerStringId.AppointmentLabel_Anniversary:
                        return "Масажа";
                    case SchedulerStringId.AppointmentLabel_Vacation:
                        return "Преглед";
                    case SchedulerStringId.AppointmentLabel_TravelRequired:
                        return "Kinesio tape";
                    case SchedulerStringId.AppointmentLabel_PhoneCall:
                        return "";
                    case SchedulerStringId.AppointmentLabel_NeedsPreparation:
                        return "Електро терапија";
                    case SchedulerStringId.AppointmentLabel_Birthday:
                        return "АЦТ";
                    case SchedulerStringId.Caption_Appointment:
                        return "Термин";
                    case SchedulerStringId.Caption_Free:
                        return "Слободен";
                    case SchedulerStringId.Caption_Busy:
                        return "Зафатен";
                    case SchedulerStringId.Caption_Tentative:
                        return "Пробен";
                    case SchedulerStringId.Caption_WorkingElsewhere:
                        return "Работa на друго место";
                    case SchedulerStringId.Caption_OutOfOffice:
                        return "Надвор од канцеларија";
                    case SchedulerStringId.Caption_Event:
                        return "Целодневен термин";
                    case SchedulerStringId.Caption_Reminders:
                        return "Потсетник";
                    case SchedulerStringId.Abbr_Minutes:
                        return "минути";
                    case SchedulerStringId.Abbr_Hours:
                        return "часа";
                    case SchedulerStringId.Abbr_Hour:
                        return "час";
                    case SchedulerStringId.Abbr_Months:
                        return "месеци";
                    case SchedulerStringId.Abbr_Month:
                        return "месец";
                    case SchedulerStringId.Abbr_Days:
                        return "дена";
                    case SchedulerStringId.Abbr_Day:
                        return "ден";
                    case SchedulerStringId.Abbr_Week:
                        return "недела";
                    case SchedulerStringId.Abbr_Weeks:
                        return "недели";
                    case SchedulerStringId.FlyoutCaption_Location:
                        return "Телефон";
                    case SchedulerStringId.FlyoutCaption_Reminder:
                        return "Потсетник";
                    case SchedulerStringId.FlyoutCaption_Start:
                        return "Датум почеток";
                    case SchedulerStringId.FlyoutCaption_End:
                        return "Датум крај";
                    case SchedulerStringId.Msg_SaveBeforeClose:
                        return "Зачувајте ги промените пред да излезете од терминот?";
                    case SchedulerStringId.Msg_DateOutsideLimitInterval:
                        return "Датумот кој е внесен е надвор од лимитот.";
                    case SchedulerStringId.Msg_InvalidEndDate:
                        return "Датумот што го внесовте е пред почетниот датум.";
                    case SchedulerStringId.TextAppointmentSnapToCells_Always:
                        return "Секогаш";
                    case SchedulerStringId.TextAppointmentSnapToCells_Auto:
                        return "Автоматски";
                    case SchedulerStringId.TextAppointmentSnapToCells_Disabled:
                        return "Исклучи";
                    case SchedulerStringId.TextAppointmentSnapToCells_Never:
                        return "Никогаш";
                    case SchedulerStringId.Caption_EmptyResource:
                        return " ";
                }
                return base.GetLocalizedString(id);
            }
        } 
    }
}
