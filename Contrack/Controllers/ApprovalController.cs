using NPOI.HSSF.Util;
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

    public class ApprovalController : Controller
    {
        public readonly AgencyService _agencyService;
        public readonly ChatService _chatService;
        public readonly ApprovalService _approvalService;
        private readonly InvoiceService _invoiceService;

        public ApprovalController()
        {
            IAgencyRepository agencyRepository = new AgencyRepository();
            _agencyService = new AgencyService(agencyRepository);
            IChatRepository chatRepository = new ChatRepository();
            _chatService = new ChatService(chatRepository);
            IDocumentRepository docRepo = new DocumentRepository();
            IInvoiceRepository repo = new InvoiceRepository(docRepo);
            _invoiceService = new InvoiceService(repo);
            IApprovalRepository approvalRepository = new ApprovalRepository();
            _approvalService = new ApprovalService(approvalRepository, _invoiceService);
        }
        public Result result = new Result();

        [HttpPost]
        public ActionResult ProcessApproval(string uuid, int approvalmodule)
        {
            switch (approvalmodule)
            {
                case ApprovalModule.Invoice:
                    var processApproval = _approvalService.BuildInvoiceProcessApproval(uuid);
                    return SendApproval(processApproval, approvalmodule);
                default:
                    return Json(new { ResultId = 0, ResultMessage = "Invalid Approval Type" });
            }
        }

        private ActionResult SendApproval(ProcessApproval processApproval, int approvalmodule)
        {
            string comments = IsAutoApproveEligible(processApproval, approvalmodule);
            if (comments == "")
            {
                SendApproval approval = new SendApproval();
                approval.UUID = processApproval.Uuid;
                approval.ID = processApproval.Id;
                approval.ApproveStatus = ApproveStatus.SendForApproval;
                approval.ApprovalType = "HOD Approval";
                approval.ApproveOrder = 1;
                approval.ApprovalModule = approvalmodule;

                AgencyDTO agency = _agencyService.GetAgencyByDetailID(Common.Decrypt(processApproval.AgencyDetailId.EncryptedValue));

                ViewBag.ApprovalUserDropdown = Dropdowns.GetLoginUsersByRole(Common.Encrypt(UserRols.Approver_HOD), agency.agencyid.EncryptedValue);
                return PartialView("_ModalSendApproval", approval);
            }
            else
            {
                var result = AutoApprove(processApproval, approvalmodule, comments);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        private string IsAutoApproveEligible(ProcessApproval processApproval, int approvalmodule)
        {
            switch (approvalmodule)
            {
                case ApprovalModule.Invoice:
                    return _approvalService.IsInvoiceAutoApproveEligible(processApproval);

                default:
                    return "";
            }
        }

        private Result AutoApprove(ProcessApproval processApproval, int approvalmodule, string comments)
        {
            SendApproval approval = new SendApproval();
            approval.UUID = processApproval.Uuid;
            approval.ID = processApproval.Id;
            approval.ApproveStatus = ApproveStatus.AutoApproved;
            approval.ApprovalType = "HOD Approval";
            approval.ApproveOrder = 1;

            switch (approvalmodule)
            {
                case ApprovalModule.Invoice:
                    _approvalService.SendInvoiceForApproval(approval);
                    break;
            }

            if (!string.IsNullOrEmpty(comments))
            {
                if (_approvalService.result.ResultId == 1)
                {
                    ChatDTO chat = new ChatDTO();
                    chat.target_id = approval.ID.EncryptedValue;
                    chat.type = ChatType.Quotation;
                    chat.message_text = comments;
                    chat.autoapprove = true;
                    _chatService.SaveMessage(chat);
                    _approvalService.result = _chatService.result;
                }
            }
            if (_approvalService.result.ResultId == 1)
            {
                _approvalService.result.ResultMessage = NavigationStackManager.GetListURL(ChatType.Quotation);
            }
            return _approvalService.result;
        }

        [HttpPost]
        public ActionResult SaveApprovalAction(SendApproval approval)
        {
            switch (approval.ApprovalModule)
            {
                case ApprovalModule.Invoice:
                    _approvalService.SendInvoiceForApproval(approval);
                    break;
            }
            if (!string.IsNullOrEmpty(approval.Comments))
            {
                if (_approvalService.result.ResultId == 1)
                {
                    ChatDTO chat = new ChatDTO();
                    chat.target_id = approval.ID.EncryptedValue;
                    chat.type = ChatType.Quotation;
                    chat.message_text = approval.Comments;
                    _chatService.SaveMessage(chat);
                    _approvalService.result = _chatService.result;
                }
            }
            if (_approvalService.result.ResultId == 1)
            {
                _approvalService.result.ResultMessage = NavigationStackManager.GetListURL(ChatType.Quotation);
            }
            return Json(_approvalService.result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetApproveReject(string uuid, int approvalstatus, int approvalmodule)
        {
            switch (approvalmodule)
            {
                case ApprovalModule.Invoice:
                    var approval = _approvalService.BuildInvoiceProcessApprovalReject(uuid, approvalstatus, approvalmodule);
                    return PartialView("_ModalInvoiceApproveReject", approval);

                default:
                    return Json(new { ResultId = 0, ResultMessage = "Invalid Approval Type" });
            }
        }
    }
}