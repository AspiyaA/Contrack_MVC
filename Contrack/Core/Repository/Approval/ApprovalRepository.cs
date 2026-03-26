using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contrack
{
    public class ApprovalRepository : CustomException, IApprovalRepository
    {
        public Result SendInvoiceForApproval(SendApproval approval)
        {
            Result result = new Result();
            try
            {
                using (SqlDB Db = new SqlDB())
                {
                    string query = @"SELECT * FROM finance.invoice_approve(
                             p_invoiceuuid := '" + approval.UUID + @"',
                             p_hubid := '" + Common.HubID + @"',
                             p_approvestatus := '" + approval.ApproveStatus + @"',
                             p_assignedto := '" + Common.Decrypt(approval.AssignedTo.EncryptedValue) + @"',
                             p_approveorder := '" + approval.ApproveOrder + @"',
                             p_approvaltype := '" + approval.ApprovalType + @"',
                             p_comments := '" + Common.Escape(approval.Comments) + @"',
                             p_userid := '" + Common.LoginID + @"');";

                    DataTable tbl = Db.GetDataTable(query);
                    if (tbl != null && tbl.Rows.Count > 0)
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
                        result = Common.ErrorMessage("Cannot Approve invoice.");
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
    }
}
