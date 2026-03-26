using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Contrack
{
    public class InvoiceService : CustomException, IInvoiceService
    {
        private readonly IInvoiceRepository _repo;
        public InvoiceService(IInvoiceRepository repo)
        {
            _repo = repo;
        }
        public Result result = new Result();
        public void SaveInvoice(Invoice invoice)
        {
            try
            {
                /* Cloning the session and adding details avoid reference issue */
                var MasterDetailsList = SessionManager.CurrentInvoiceDetails;
                if (MasterDetailsList == null)
                    MasterDetailsList = new List<InvoiceDetailsDTO>();
                var SubmittedDetailsList = invoice.Invoicemodel.InvoiceDetails ?? new List<InvoiceDetailsDTO>();
                foreach (var masterItem in MasterDetailsList)
                {
                    var submittedItem = SubmittedDetailsList.FirstOrDefault(x => x.InvoiceDetailUUID == masterItem.InvoiceDetailUUID);

                    if (submittedItem != null)
                    {
                        masterItem.Qty = submittedItem.Qty;
                        masterItem.InvoiceAmount = submittedItem.InvoiceAmount;
                        masterItem.Tax = submittedItem.Tax;
                    }
                    else
                    {
                        masterItem.IsDeleted = true;
                    }
                }
                foreach (var submittedItem in SubmittedDetailsList)
                {
                    if (!MasterDetailsList.Any(x => x.InvoiceDetailUUID == submittedItem.InvoiceDetailUUID))
                    {
                        MasterDetailsList.Add(submittedItem);
                    }
                }
                invoice.Invoicemodel.InvoiceDetails = MasterDetailsList;
                string headerdata = "{}";
                string detailsdata = "{}";
                InvoiceHeader header = new InvoiceHeader()
                {
                    invoiceid = Common.Decrypt(invoice.Invoicemodel.InvoiceID.EncryptedValue),
                    invoiceuuid = string.IsNullOrWhiteSpace(invoice.Invoicemodel.InvoiceUUID) ? null : Common.Escape(invoice.Invoicemodel.InvoiceUUID),
                    purchaseintentid = 0,
                    quotationid = Common.Decrypt(invoice.Invoicemodel.QuoteId.EncryptedValue),
                    invoicedate = Common.ToDateTime(invoice.Invoicemodel.InvoiceDate.DBFormattedText),
                    duedate = Common.ToDateTime(invoice.Invoicemodel.DueDate.DBFormattedText),
                    agencydetailid = Common.Decrypt(invoice.Invoicemodel.AgencyDetailID.EncryptedValue),
                    clientdetailid = Common.Decrypt(invoice.Invoicemodel.ClientDetailID.EncryptedValue),
                    currency = Common.Escape(invoice.Invoicemodel.Currency),
                    billto = Common.Escape(invoice.Invoicemodel.BillTo),
                    comments = Common.Escape(invoice.Invoicemodel.Remarks),
                    appid = Common.MyAppID,
                    isdirectinvoice = Common.ToBool(invoice.Invoicemodel.IsDirectInvoice),
                    subtotalamount = invoice.Invoicemodel.InvoiceDetails.Where(x => x.IsDeleted == false).Sum(x => x.Qty * x.InvoiceAmount),
                    taxtotal = invoice.Invoicemodel.InvoiceDetails.Where(x => x.IsDeleted == false).Sum(x => x.Tax),
                    grandtotal = invoice.Invoicemodel.InvoiceDetails.Where(x => x.IsDeleted == false).Sum(x => (x.Qty * x.InvoiceAmount) + x.Tax)
                };
                headerdata = JsonConvert.SerializeObject(header);
                List<InvoiceDetails> invdetails = invoice.Invoicemodel.InvoiceDetails.Select(x => new InvoiceDetails()
                {
                    invoicedetailid = x.InvoiceDetailID,
                    invoicedetailuuid = string.IsNullOrWhiteSpace(x.InvoiceDetailUUID) ? null : Common.Escape(x.InvoiceDetailUUID),
                    invoiceid = Common.Decrypt(invoice.Invoicemodel.InvoiceID.EncryptedValue),
                    itemname = Common.Escape(x.Description),
                    remarks = Common.Escape(x.Remarks),
                    uom = Common.Escape(x.UOM),
                    quantity = x.Qty,
                    amount = x.InvoiceAmount,
                    tax = x.Tax,
                    isdeleted = x.IsDeleted
                }).ToList();
                detailsdata = JsonConvert.SerializeObject(invdetails);
                invoice.Result = _repo.SaveInvoice(headerdata, detailsdata);
            }
            catch (Exception ex)
            {
                result = Common.ErrorMessage(ex.Message);
                RecordException(ex);
            }
        }

        public Invoice GetInvoiceByUUID(string invoiceUuid)
        {
            Invoice invoice = new Invoice();
            try
            {
                if (!string.IsNullOrEmpty(invoiceUuid))
                {
                    invoice.Invoicemodel = _repo.GetInvoiceByUUID(invoiceUuid, true);
                }
                SessionManager.CurrentInvoice = invoice.Invoicemodel;
                var copy = Cloner.DeepClone(invoice);
                SessionManager.CurrentInvoiceDetails = copy.Invoicemodel.InvoiceDetails;
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }
            return invoice;
        }

        public void DeleteInvoiceByUUID(string invoiceUuid)
        {
            try
            {
                result = _repo.DeleteInvoiceByUUID(invoiceUuid);
            }
            catch (Exception ex)
            {
                result = Common.ErrorMessage(ex.ToString());
                RecordException(ex);
            }
        }

        public Invoice SaveInvoiceLineItem(InvoiceDetailsDTO single)
        {
            Invoice invoice = new Invoice();
            invoice.Invoicemodel = SessionManager.CurrentInvoice;
            if (invoice.Invoicemodel == null)
                invoice.Invoicemodel = new InvoiceDTO();

            try
            {
                int index = invoice.Invoicemodel.InvoiceDetails.FindIndex(y => y.InvoiceDetailUUID == single.InvoiceDetailUUID);
                if (index < 0)
                {
                    if (string.IsNullOrEmpty(single.InvoiceDetailUUID))
                        single.InvoiceDetailUUID = Guid.NewGuid().ToString();
                    invoice.Invoicemodel.InvoiceDetails.Add(single);
                }
                else
                {
                    invoice.Invoicemodel.InvoiceDetails[index] = single;
                }
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }
           
            return invoice;
        }

        public InvoiceDetailsDTO InvoiceModal(InvoiceDetailsDTO detail, string detailuuid)
        {
            InvoiceDetailsDTO matchingdetail = new InvoiceDetailsDTO();
            try
            {
                if (!string.IsNullOrEmpty(detailuuid))
                {
                    if (SessionManager.CurrentInvoice != null)
                    {
                        matchingdetail = SessionManager.CurrentInvoice.InvoiceDetails.
                         Where(y => y.InvoiceDetailUUID == detailuuid).FirstOrDefault();

                        if (matchingdetail == null)
                            matchingdetail = new InvoiceDetailsDTO();

                        if (detail != null)
                        {
                            matchingdetail.Qty = detail.Qty;
                            matchingdetail.InvoiceAmount = detail.InvoiceAmount;
                            matchingdetail.QuoteQty = detail.QuoteQty;
                            matchingdetail.QuoteAmount = detail.QuoteAmount;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }
            return matchingdetail;
        }

        public List<InvoiceList> GetInvoiceList(InvoiceListFilter filter)
        {
            List<InvoiceListDTO> list = new List<InvoiceListDTO>();
            try
            {
                list = _repo.GetInvoiceList(filter);
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }

            return list.Select(x => new InvoiceList()
            {
                invoiceList = x,
                menu = new MasterMenus()
                {
                    edit = true
                }
            }).ToList();
        }

        public void PopulateInvoiceStatusCounts(InvoiceListFilter filter)
        {
            try
            {
                ProcessInvoiceFilters(filter);
                string json = JsonConvert.SerializeObject(filter);
                InvoiceListFilter countFilter = JsonConvert.DeserializeObject<InvoiceListFilter>(json);
                filter.StatusCount = _repo.GetInvoiceStatusCount(countFilter);
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }
        }

        public List<InvoiceStatusCountDTO> GetInvoiceStatusCount(InvoiceListFilter filter)
        {
            try
            {
                ProcessInvoiceFilters(filter);
                return _repo.GetInvoiceStatusCount(filter);
            }
            catch (Exception ex)
            {
                RecordException(ex);
                return new List<InvoiceStatusCountDTO>();
            }
        }

        private void ProcessInvoiceFilters(InvoiceListFilter filter)
        {
            if (filter.filters == null)
                filter.filters = new InvoiceFilter();

            if (filter.filters.agencyuuids == null)
                filter.filters.agencyuuids = new List<string>();

            if (filter.filters.clientuuids == null)
                filter.filters.clientuuids = new List<string>();

            if (filter.filters.createdby == null)
                filter.filters.createdby = new List<int>();
        }
    }
}