using System.Collections.Generic;

namespace Contrack
{
    public interface IPurchaseOrderService
    {
        void SaveDirectPurchaseOrder(PurchaseOrderModel model);
        PurchaseOrderModel GetPurchaseOrderByUUID(string pouuid, string bookingref = "");
        List<PurchaseOrderListDTO> GetPurchaseOrderList(PurchaseOrderFilterPage filter);
        void PopulateStatusCounts(PurchaseOrderFilterPage filter);
        List<PurchaseOrderListDTO> GetPurchaseOrderListByBookingUUID(string bookinguuid);
    }
}