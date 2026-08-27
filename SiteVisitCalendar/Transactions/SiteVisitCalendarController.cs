using ETIIOnlineInquiry.Models;
using ETIIOnlineInquiry.Models.SiteVisitCalendar.Transactions;
using ETIIOnlineInquiry.ViewModels.SiteVisitCalendar.References;
using ETIIOnlineInquiry.ViewModels.SiteVisitCalendar.Transactions;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ETIIOnlineInquiry.Controllers.SiteVisitCalendar.Transactions
{
    public class SiteVisitCalendarController : Controller
    {
        // GET: SiteVisitCalendar
        public async Task<ActionResult> Index()
        {
            if (MvcApplication.AppEnvironment == MvcApplication.Constant.Production)
            {
                if (Session["page"] == null)
                {
                    SiteConfigViewModel handler = new SiteConfigViewModel();
                    RouteModel routeModel = await handler.RouteAsync(null);
                    return Redirect(routeModel.RouteUrl);
                }
            }

            ViewBag.Title = "ETII Site Visit Scheduled Calendar";

            SiteVisitCalendarModel model = new SiteVisitCalendarModel();

            SiteProjectViewModel siteprojectHandler = new SiteProjectViewModel();
            PreferredTimeViewModel preftimeHandler = new PreferredTimeViewModel();

            ViewBag.LoadPreferredTimeList = await preftimeHandler.GetList();
            ViewBag.LoadSiteProjectList = await siteprojectHandler.GetList();

            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> Submit(SiteVisitCalendarModel model)
        {
            try
            {
                SiteVisitCalendarViewModel handler = new SiteVisitCalendarViewModel();
                var result = await handler.SubmitAsync(model);

                return Json(new { success = result });
            }
            catch (Exception ex)
            {
                return View(false);
            }
        }

        public ActionResult SuccessPage()
        {
            return View();
        }

        [HttpGet]
        public async Task<PartialViewResult> LoadPreferredTime(string selectedDate)
        {
            try
            {
              
                PreferredTimeViewModel handler = new PreferredTimeViewModel();

                ViewBag.LoadPreferredTimeList = await handler.GetListByScheduledDate(selectedDate);
                
                return PartialView("_LoadPreferredTimePartialList");
            }
            catch (Exception ex)
            {
                return PartialView(false);
            }
        }
    }
}