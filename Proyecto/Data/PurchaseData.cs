using Data.Context;
using Domain.Classes;
using IData;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class PurchaseData : IPurchaseData
    {
        private ECommerceContext eCommerceContext;

        public PurchaseData(ECommerceContext eCommerceContext)
        {
            this.eCommerceContext = eCommerceContext;
        }

        public void AddPurchase(Purchase purchase)
        {
            eCommerceContext.Purchases.Add(purchase);
            eCommerceContext.SaveChanges();
        }

        public void DeletePurchase(Purchase purchase)
        {
            eCommerceContext.Purchases.Remove(purchase);
            eCommerceContext.SaveChanges();
        }

        public Purchase GetPurchaseById(int purchaseId)
        {
            return eCommerceContext.Purchases.Include("Buyer").Where(p => p.Id == purchaseId).AsNoTracking().FirstOrDefault();
        }

        public IEnumerable<Purchase> GetPurchases()
        {
            return eCommerceContext.Purchases.Include("Buyer").ToList();
        }

    }
}
