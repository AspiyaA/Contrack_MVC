using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contrack
{
    public class ApprovalService : CustomException, IApprovalService
    {
        public Result result = new Result();
        private readonly IApprovalRepository _repo;
        private readonly InvoiceService _invoiceService;
        public ApprovalService(IApprovalRepository repo, InvoiceService invoiceService)
        {
            _repo = repo;
            _invoiceService = invoiceService;
        }

        public ProcessApproval BuildInvoiceProcessApproval(string uuid)
        {
            ProcessApproval processApproval = new ProcessApproval();
            try
            {
                if (!string.IsNullOrWhiteSpace(uuid))
                {
                    var invoice = _invoiceService.GetInvoiceByUUID(uuid);
                    processApproval.Status = invoice.Invoicemodel.Status.Value;
                    processApproval.Uuid = invoice.Invoicemodel.InvoiceUUID;
                    processApproval.Id = invoice.Invoicemodel.InvoiceID;
                    processApproval.AgencyDetailId = invoice.Invoicemodel.AgencyDetailID;
                    return processApproval;
                }
            }
            catch (Exception ex)
            {
                result = Common.ErrorMessage(ex.ToString());
                RecordException(ex);
            }
            return processApproval;
        }

        public string IsInvoiceAutoApproveEligible(ProcessApproval processApproval)
        {
            string comments = "";
            if ((processApproval.Status == InvoiceStatus.Draft || processApproval.Status == InvoiceStatus.HOD_Rejected)
                    && Common.RoleID == UserRols.Approver_HOD)
            {
                comments = "Auto-approved by HOD Approver (" + Common.LoginName + ")";
            }
            else
            {
                if (processApproval.Amount > 0 && processApproval.TemplatePrice > 0 && processApproval.Amount == processApproval.TemplatePrice)
                {
                    comments = "Auto-approved since pricing matches the template with no changes";
                }
            }
            return comments;
        }

        public void SendInvoiceForApproval(SendApproval approval)
        {
            try
            {
                result = _repo.SendInvoiceForApproval(approval);
            }
            catch (Exception ex)
            {
                result = Common.ErrorMessage(ex.ToString());
                RecordException(ex);
            }
        }

        public SendApproval BuildInvoiceProcessApprovalReject(string uuid, int approvalstatus, int approvalmodule)
        {
            SendApproval approval = new SendApproval();
            try
            {
                if (!string.IsNullOrWhiteSpace(uuid))
                {
                    var invoice = _invoiceService.GetInvoiceByUUID(uuid);
                    approval.UUID = invoice.Invoicemodel.InvoiceUUID;
                    approval.ID = invoice.Invoicemodel.InvoiceID;
                    approval.ApprovalType = "HOD Approval";
                    approval.ApproveOrder = 1;
                    approval.ApproveStatus = approvalstatus;
                    approval.ApprovalModule = approvalmodule;
                    return approval;
                }
            }
            catch (Exception ex)
            {
                result = Common.ErrorMessage(ex.ToString());
                RecordException(ex);
            }
            return approval;
        }
    }
}
