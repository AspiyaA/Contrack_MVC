using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace Contrack.Controllers
{
    [IsUserLoggedIn(Order = 1)]
    [LogUserActivity(Order = 2)]
    [TrackNavigation(Order = 3)]
    [AuthorizeRoles(LoginType.Hub, Order = 4)]
    public class InvoiceController : Controller
    {
        private readonly InvoiceService _invoiceService;
        public InvoiceController()
        {
            IDocumentRepository docRepo = new DocumentRepository();
            IInvoiceRepository repo = new InvoiceRepository(docRepo);
            _invoiceService = new InvoiceService(repo);
        }
        private void InvoiceDropDowns(Invoice invoice)
        {
            var agencies = Dropdowns.GetAgenciesDetailIDDropdown();
            ViewBag.AgenciesDropdown = Common.AlterDropdown(agencies, invoice.Invoicemodel.AgencyDetailID.EncryptedValue, invoice.Invoicemodel.AgencyName);
            ViewBag.ClientDropdown = Common.AlterDropdown(Dropdowns.EmptyDropdown(true), invoice.Invoicemodel.ClientDetailID.EncryptedValue, invoice.Invoicemodel.ClientName);
            ViewBag.CurrencyDropdown = Dropdowns.GetCurrencyDropdown();
            ViewBag.UOMDropdown = Dropdowns.GetUOMDropdown();
        }

        public ActionResult CreateInvoice(string refid = "", string quoteid = "")
        {
            Invoice invoice = new Invoice();
            invoice = _invoiceService.GetInvoiceByUUID(refid);
            InvoiceDropDowns(invoice);
            ViewBag.ReadOnly = false;
            return View(invoice);
        }

        public ActionResult InvoiceModal(InvoiceDetailsDTO detail, string detailuuid)
        {
            InvoiceDetailsDTO matchingdetail = new InvoiceDetailsDTO();
            matchingdetail = _invoiceService.InvoiceModal(detail, detailuuid);
            ViewBag.UOMDropdown = Dropdowns.GetUOMDropdown();
            ViewBag.JobTypeDetailDropdown = Dropdowns.GetJobTypeDetailDropdown("0");
            return PartialView("_ModalInvoiceItem", matchingdetail);
        }

        [HttpPost]
        public ActionResult SaveInvoiceLineItem(InvoiceDetailsDTO single)
        {
            Invoice invoice = new Invoice();
            invoice = _invoiceService.SaveInvoiceLineItem(single);
            SessionManager.CurrentInvoice = invoice.Invoicemodel;
            ViewBag.UOMDropdown = Dropdowns.GetUOMDropdown();
            return PartialView("_InvoiceDetail", invoice);
        }

        [HttpPost]
        public ActionResult DeleteInvoiceLineItem(string detailuid)
        {
            Invoice Invoice = new Invoice();
            Invoice.Invoicemodel = SessionManager.CurrentInvoice;
            if (Invoice.Invoicemodel == null)
                Invoice.Invoicemodel = new InvoiceDTO();
            Invoice.Invoicemodel.InvoiceDetails.RemoveAll(x => x.InvoiceDetailUUID == detailuid);
            return PartialView("_InvoiceDetail", Invoice);
        }

        [HttpPost]
        public ActionResult CreateInvoice(Invoice invoice, HttpPostedFileBase uploadfile)
        {
            _invoiceService.SaveInvoice(invoice);
            if (invoice.Result.ResultId == 1)
            {
                invoice.Result.ResultMessage = Url.Action("CreateInvoice", "Invoice", new { refid = invoice.Result.TargetUUID });
                invoice.Result.TargetUUID = invoice.Invoicemodel.InvoiceUUID;
            }
            return Json(invoice.Result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult List()
        {
            InvoiceListFilter filter = PageSessionManager.GetFilter<InvoiceListFilter>(PageKeys.Invoice);
            if (filter.filters == null) filter.filters = new InvoiceFilter();
            _invoiceService.PopulateInvoiceStatusCounts(filter);
            SetFilterSession(filter);
            InvoiceData(filter);
            return View(filter);
        }

        [HttpPost]
        public ActionResult List(InvoiceListFilter filter, string action)
        {
            int ActiveTab = 0;
            if (action == "Reset")
            {
                ModelState.Clear();
                filter = new InvoiceListFilter();
                SessionManager.InvoiceListFilter = null;
                ActiveTab = 0;
            }
            else
            {
                SessionManager.InvoiceListFilter = filter;
                ActiveTab = 0;
            }
            PageSessionManager.SetAttribute(PageKeys.Invoice, "ActiveTab", ActiveTab);
            SetFilterSession(filter);
            _invoiceService.PopulateInvoiceStatusCounts(filter);
            InvoiceData(filter);
            return View(filter);
        }

        public ActionResult InvoiceListStatus(int status)
        {
            PageSessionManager.SetAttribute(PageKeys.Invoice, "ActiveTab", status);
            InvoiceListFilter filter = PageSessionManager.GetFilter<InvoiceListFilter>(PageKeys.Invoice);
            if (filter.filters == null)
                filter.filters = new InvoiceFilter();
            if (status == 0)
            {
                filter.filters.statuslist = new List<int>();
            }
            else
            {
                filter.filters.statuslist = new List<int> { status };
            }
            SetFilterSession(filter);
            return RedirectToAction("List");
        }

        public ActionResult DeleteInvoice(string invoiceuuid)
        {
            _invoiceService.DeleteInvoiceByUUID(invoiceuuid);
            return Json(_invoiceService.result, JsonRequestBehavior.AllowGet);
        }

        private void SetFilterSession(InvoiceListFilter filter)
        {
            SessionManager.InvoiceListFilter = filter;
            PageSessionManager.SetFilter(PageKeys.Invoice, filter);
        }

        private void InvoiceData(InvoiceListFilter filter)
        {
            SessionManager.InvoiceListFilter = filter;
            InvoiceListDropDowns(new Invoice());
        }

        private void InvoiceListDropDowns(Invoice invoice)
        {
            ViewBag.AgenciesDropdown = Dropdowns.GetAgenciesDropdown(true);
            ViewBag.ClientDropdown = Dropdowns.GetClientsByUserIDDropdown(false);
            ViewBag.CurrencyDropdown = Dropdowns.GetCurrencyDropdown();
            ViewBag.CreatedByDropdown = Dropdowns.GetLoginUsersByRole(Common.Encrypt(0), "", false, false);
            ViewBag.StatusDropdown = Dropdowns.GetStatusDropdown(8, false);
        }

        public ActionResult ApproveInvoice(string refid)
        {
            Invoice invoice = new Invoice();
            invoice = _invoiceService.GetInvoiceByUUID(refid);
            ViewBag.ReadOnly = true;
            return View(invoice);
        }
    }
}