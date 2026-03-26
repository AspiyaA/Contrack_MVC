using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Contrack
{
    public class InvoiceRepository : CustomException, IInvoiceRepository
    {
        private readonly IDocumentRepository _docRepository;
        public InvoiceRepository(IDocumentRepository docRepository)
        {
            _docRepository = docRepository;
        }
        public Result SaveInvoice(string headerdata, string detailsdata)
        {
            Result result = new Result();
            try
            {
                using (SqlDB Db = new SqlDB())
                {
                    DataTable tbl = Db.GetDataTable("SELECT * from finance.save_client_invoice(" +
                        "p_header_json := '" + Common.Escape(headerdata) + "'," +
                        "p_details_json :='" + Common.Escape(detailsdata) + "'," +
                        "p_hub_id := '" + Common.HubID + "'," +
                        "p_created_by := '" + Common.LoginID + "'" +
                        ");");
                    if (tbl.Rows.Count > 0)
                    {
                        if (tbl.Rows[0][0].ToString() == "1")
                        {
                            result = Common.SuccessMessage(tbl.Rows[0][1].ToString());
                            result.TargetUUID = Convert.ToString(tbl.Rows[0][2].ToString());
                        }
                        else
                            result = Common.ErrorMessage(tbl.Rows[0][1].ToString());
                    }
                    else
                        result = Common.ErrorMessage("Cannot Save Invoice");
                }
            }
            catch (Exception ex)
            {
                result = Common.ErrorMessage(ex.Message);
                RecordException(ex);
            }
            return result;
        }

        public InvoiceDTO GetInvoiceByUUID(string invoiceUuid, bool fetchdocuments = true)
        {
            InvoiceDTO invoice = new InvoiceDTO();
            try
            {
                if (invoiceUuid != "")
                {
                    using (SqlDB Db = new SqlDB())
                    {
                        DataTable tbl = Db.GetDataTable("SELECT * FROM  finance.get_client_inv_uuid('" + Common.HubID + "','" + invoiceUuid + "','" + Common.LoginID + "');");
                        if (tbl.Rows.Count != 0)
                        {
                            invoice.InvoiceDate = FormatConvertor.ToDateTimeFormat(Common.ToDateTime(tbl.Rows[0]["h_invoicedate"]));
                            invoice.DueDate = FormatConvertor.ToDateTimeFormat(Common.ToDateTime(tbl.Rows[0]["h_duedate"]));
                            invoice.InvoiceID = new EncryptedData()
                            {
                                NumericValue = Common.ToInt(tbl.Rows[0]["h_invoiceid"]),
                                EncryptedValue = Common.Encrypt(Common.ToInt(tbl.Rows[0]["h_invoiceid"])),
                            };
                            invoice.InvoiceUUID = Common.ToString(tbl.Rows[0]["h_invoiceuuid"]);
                            invoice.InvoiceNo = Common.ToString(tbl.Rows[0]["h_invoiceno"]);
                            invoice.Currency = Common.ToString(tbl.Rows[0]["h_currency"]);
                            invoice.BillTo = Common.ToString(tbl.Rows[0]["h_billto"]);
                            invoice.Remarks = Common.ToString(tbl.Rows[0]["h_comments"]);
                            invoice.AgencyName = Common.ToString(tbl.Rows[0]["agency_name"]);
                            invoice.ClientName = Common.ToString(tbl.Rows[0]["client_name"]);
                            invoice.StatusName = Common.ToString(tbl.Rows[0]["status_desc"]);
                            invoice.CreatedUser = Common.ToString(tbl.Rows[0]["createdby_username"]);
                            invoice.IsDirectInvoice = Common.ToBool(tbl.Rows[0]["h_isdirectinvoice"]);
                            invoice.Status = FormatConvertor.ToStatus(Common.ToInt(tbl.Rows[0]["h_status"]), StatusEnum.Invoice);
                            invoice.QuoteId = new EncryptedData()
                            {
                                NumericValue = Common.ToInt(tbl.Rows[0]["h_quotationid"]),
                                EncryptedValue = Common.Encrypt(Common.ToInt(tbl.Rows[0]["h_quotationid"])),
                            };
                            invoice.QuoteNo = Common.ToString(tbl.Rows[0]["quotation_no"]);
                            invoice.AgencyDetailID = new EncryptedData()
                            {
                                EncryptedValue = Common.Encrypt(Common.ToInt(tbl.Rows[0]["h_agencydetailid"])),
                                NumericValue = Common.ToInt(tbl.Rows[0]["h_agencydetailid"])
                            };
                            invoice.ClientDetailID = new EncryptedData()
                            {
                                EncryptedValue = Common.Encrypt(Common.ToInt(tbl.Rows[0]["h_clientdetailid"])),
                                NumericValue = Common.ToInt(tbl.Rows[0]["h_clientdetailid"])
                            };

                            invoice.InvoiceDetails = (from drinner in tbl.AsEnumerable()
                                                      where Common.ToString(drinner["d_invoicedetailuuid"]) != ""
                                                      select new InvoiceDetailsDTO()
                                                      {
                                                          InvoiceDetailID = Common.ToInt(drinner["d_invoicedetailid"]),
                                                          InvoiceDetailUUID = Common.ToString(drinner["d_invoicedetailuuid"]),
                                                          Remarks = Common.ToString(drinner["d_remarks"]),
                                                          UOM = Common.ToString(drinner["d_uom"]),
                                                          Qty = Common.ToDecimal(drinner["d_quantity"]),
                                                          InvoiceAmount = Common.ToDecimal(drinner["d_amount"]),
                                                          Tax = Common.ToDecimal(drinner["d_tax"]),
                                                      }).ToList();
                            if (fetchdocuments)
                                invoice.Documents = _docRepository.GetDocumentListUUID(invoice.InvoiceUUID, AttachmentFileTypes.Invoice);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }
            return invoice;
        }

        public Result DeleteInvoiceByUUID(string invoiceUuid)
        {
            Result result = new Result();
            try
            {
                using (SqlDB Db = new SqlDB())
                {
                    DataTable tbl = Db.GetDataTable("SELECT * from finance.delete_client_invoice(" +
                       "'" + invoiceUuid + "'," +
                       "'" + Common.HubID + "'," +
                       "'" + Common.LoginID + "'" +
                       ");");

                    if (tbl.Rows.Count > 0)
                    {
                        if (tbl.Rows[0][0].ToString() == "1")
                        {
                            result = Common.SuccessMessage(tbl.Rows[0][1].ToString());
                        }
                        else
                        {
                            result = Common.ErrorMessage(tbl.Rows[0][1].ToString());
                        }
                    }
                    else
                    {
                        result = Common.ErrorMessage("Cannot delete invoice.");
                    }
                }
            }
            catch (Exception ex)
            {
                RecordException(ex);
                result = Common.ErrorMessage(ex.Message);
            }
            return result;
        }

        public List<InvoiceListDTO> GetInvoiceList(InvoiceListFilter filter)
        {
            List<InvoiceListDTO> list = new List<InvoiceListDTO>();

            try
            {
                using (SqlDB db = new SqlDB())
                {
                    string filters = JsonConvert.SerializeObject(filter);
                    DataTable tbl = db.GetDataTable("SELECT * FROM finance.get_client_invoice_list('" + Common.HubID + "','" + filters + "','" + Common.LoginID + "');");
                    list = (from DataRow dr in tbl.Rows
                            select new InvoiceListDTO
                            {
                                InvoiceId = new EncryptedData()
                                {
                                    EncryptedValue = Common.Encrypt(Common.ToInt(dr["h_invoiceid"])),
                                    NumericValue = Common.ToInt(dr["h_invoiceid"]),
                                },
                                InvoiceUuid = Common.ToString(dr["h_invoiceuuid"]),
                                InvoiceNo = Common.ToString(dr["h_invoiceno"]),
                                QuotationId = Common.ToInt(dr["h_quotationid"]),
                                IsDirectInvoice = Common.ToBool(dr["h_isdirectinvoice"]),
                                InvoiceDate = FormatConvertor.ToDateFormat(Common.ToDateTime(dr["h_invoicedate"])),
                                DueDate = FormatConvertor.ToDateFormat(Common.ToDateTime(dr["h_duedate"])),
                                AgencyDetailId = Common.ToInt(dr["h_agencydetailid"]),
                                ClientDetailId = Common.ToInt(dr["h_clientdetailid"]),
                                CreatedBy = Common.ToInt(dr["h_createdby"]),
                                CreatedAt = FormatConvertor.ToClientDateTimeFormat(Common.ToDateTime(dr["h_createdat"])),
                                CreatedAtFormat = Display.DisplayClientDateTimeHumanFriendly(Common.ToDateTime(dr["h_createdat"])),
                                Currency = Common.ToString(dr["h_currency"]),
                                SubTotalAmount = Common.ToDecimal(dr["h_subtotal_amount"]),
                                TaxTotal = Common.ToDecimal(dr["h_tax_total"]),
                                GrandTotal = Common.ToDecimal(dr["h_grand_total"]),
                                AgencyName = Common.ToString(dr["agency_name"]),
                                ClientName = Common.ToString(dr["client_name"]),
                                Status = FormatConvertor.ToStatus(Common.ToInt(dr["h_status"]), StatusEnum.Invoice),
                                CreatedByUsername = Common.ToString(dr["createdby_username"]),
                                Remarks = Common.ToString(dr["h_comments"]),
                                TotalNoOfRows = Common.ToInt(dr["total_count"]),
                                RowIndex = Common.ToInt(dr["row_index"])
                            }).ToList();

                    list.ForEach(x =>
                    {
                        x.InvoiceNo = Codes.GetCodes(Common.Decrypt(x.InvoiceId.EncryptedValue), x.CreatedAt.Value, "Invoice", x.InvoiceNo);
                    });
                }
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }
            return list;
        }

        public List<InvoiceStatusCountDTO> GetInvoiceStatusCount(InvoiceListFilter filter)
        {
            List<InvoiceStatusCountDTO> list = new List<InvoiceStatusCountDTO>();
            try
            {
                using (SqlDB db = new SqlDB())
                {
                    string filters = JsonConvert.SerializeObject(filter);
                    DataTable tbl = db.GetDataTable("SELECT * FROM finance.get_invoice_status_count('" + Common.HubID + "','" + filters + "','" + Common.LoginID + "');");
                    list = (from DataRow dr in tbl.Rows
                            select new InvoiceStatusCountDTO
                            {
                                StatusId = Common.ToInt(dr["status_id"]),
                                StatusCount = Common.ToLong(dr["status_count"])

                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                RecordException(ex);
            }
            return list;
        }
    }
}
