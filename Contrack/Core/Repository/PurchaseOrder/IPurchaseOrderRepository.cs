using System.Collections.Generic;

namespace Contrack
{
    public interface IPurchaseOrderRepository
    {
        Result SaveDirectPurchaseOrder(PurchaseOrderDTO po);
        PurchaseOrderDTO GetPurchaseOrderByID(string poid);
        PurchaseOrderDTO GetPurchaseOrderByUUID(string pouuid);
        List<PurchaseOrderListDTO> GetPurchaseOrderList(PurchaseOrderFilterPage filter);
        List<PurchaseOrderStatusCountDTO> GetPurchaseOrderStatusCount(PurchaseOrderFilterPage filter);
        Result SaveAdditionalData(string pouuid, PurchaseOrderExtendedDTO extended);
        PurchaseOrderExtendedDTO GetAdditionalData(string pouuid);
        List<PurchaseOrderListDTO> GetPurchaseOrderListByBookingUUID(string bookinguuid);
    }
}