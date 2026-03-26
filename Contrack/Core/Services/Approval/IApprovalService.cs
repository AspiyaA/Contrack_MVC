using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contrack
{
    public interface IApprovalService
    {
        ProcessApproval BuildInvoiceProcessApproval(string uuid);
        string IsInvoiceAutoApproveEligible(ProcessApproval processApproval);
        void SendInvoiceForApproval(SendApproval approval);
        SendApproval BuildInvoiceProcessApprovalReject(string uuid, int approvalstatus, int approvalmodule);
    }
}
