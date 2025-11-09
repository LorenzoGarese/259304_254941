using Domain.Classes;

namespace IData
{
    public interface IPurchaseData
    {
        void AddPurchase(Purchase purchase);
        void DeletePurchase(Purchase purchase);
        Purchase GetPurchaseById(int purchaseId);
        IEnumerable<Purchase> GetPurchases();
    }
}
