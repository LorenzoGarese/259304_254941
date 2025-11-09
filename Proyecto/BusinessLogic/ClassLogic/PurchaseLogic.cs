using BusinessLogic.PromotionLogic;
using Domain.Classes;
using Domain.DTO;
using Domain.Enum;
using Exceptions;
using IBusinessLogic;
using IData;

namespace BusinessLogic.ClassLogic
{
    public class PurchaseLogic : IPurchaseLogic
    {
        private readonly IPurchaseData iPurchaseData;
        private readonly IUserSessionData iUserSessionData;
        private readonly IUserData iUserData;

        public PurchaseLogic(IPurchaseData iPurchaseData, IUserSessionData iUserSessionData, IUserData iUserData)
        {
            this.iPurchaseData = iPurchaseData;
            this.iUserSessionData = iUserSessionData;
            this.iUserData = iUserData;
        }

        public PurchaseResponseDTO AddPurchase(CreatePurchaseRequestDTO purchaseRequestDTO, string token)
        {
            UserSession actualUserSession = iUserSessionData.GetSessionByToken(token);
            if (iUserData.GetUserById(actualUserSession.UserId).Role != ERole.Client && iUserData.GetUserById(actualUserSession.UserId).Role != ERole.Both)
            {
                throw new PurchaseLogicException("You must be a Client to buy products");
            }
            Purchase purchase = purchaseRequestDTO.ToEntityPurchase();
            purchase.PurchaseDate = DateTime.Now;
            iPurchaseData.AddPurchase(purchase);

            PurchaseResponseDTO purchaseResponse = purchase.ToPurchaseResponse();
            purchaseResponse.Id = purchase.Id;
            return purchaseResponse;
        }



        public void DeletePurchaseById(int purchaseId)
        {
            Purchase purchase = iPurchaseData.GetPurchaseById(purchaseId);
            if (purchase == null)
            {
                throw new NotFoundException("Purchase does not exist");
            }
            iPurchaseData.DeletePurchase(purchase);
        }

        public PurchaseResponseDTO GetPurchaseById(int purchaseId)
        {
            Purchase purchase = iPurchaseData.GetPurchaseById(purchaseId);
            if (purchase == null)
            {
                throw new NotFoundException("Purchase does not exist");
            }
            PurchaseResponseDTO purchaseResponseDTO = purchase.ToPurchaseResponse();
            return purchaseResponseDTO;
        }

        public IEnumerable<PurchaseResponseDTO> GetPurchases(string token)
        {
            UserSession actualUserSession = iUserSessionData.GetSessionByToken(token);
            if (iUserData.GetUserById(actualUserSession.UserId).Role != ERole.Administrator && iUserData.GetUserById(actualUserSession.UserId).Role != ERole.Both)
            {
                throw new PurchaseLogicException("You must be an Administrator to view purchases history");
            }
            IEnumerable<Purchase>? purchases = iPurchaseData.GetPurchases();
            List<PurchaseResponseDTO> purchaseResponses = new List<PurchaseResponseDTO>();

            foreach (Purchase purchase in purchases)
            {
                purchaseResponses.Add(purchase.ToPurchaseResponse());
            }

            return purchaseResponses;
        }

        public int GetDiscountedPrice(int priceAfterPromotion, string paymentMethod)
        {
            if (paymentMethod.Equals("Paganza"))
            {
                return (int)(priceAfterPromotion * 0.90);
            }
            return priceAfterPromotion;
        }

        public int GetMaxDiscount(List<Product> products)
        {
            int maxDiscount = 0;
            if (hasTwoProducts(products))
            {
                maxDiscount = Math.Max(maxDiscount, applyPromotion(products, new TwentyPercentOff()));
            }

            if (has3ProductsWithSameColor(products))
            {
                maxDiscount = Math.Max(maxDiscount, applyPromotion(products, new TotalLook()));
            }

            if (has3ProductsWithSameCategory(products))
            {
                maxDiscount = Math.Max(maxDiscount, applyPromotion(products, new Three4Two()));
            }

            return maxDiscount;
        }

        private int applyPromotion(List<Product> products, IPromotion promotion)
        {
            return promotion.GetDiscount(products);
        }

        private bool hasTwoProducts(List<Product> products)
        {
            return products.Count >= 2;
        }

        private bool has3ProductsWithSameColor(List<Product> products)
        {
            if (products == null || products.Count < 3)
            {
                return false;
            }
            Dictionary<string, int> colorCounts = new Dictionary<string, int>();
            foreach (Product product in products)
            {
                if (product.Colors != null)
                {
                    foreach (ProductColor color in product.Colors)
                    {
                        string colorName = color.Name;

                        if (colorCounts.ContainsKey(colorName))
                        {
                            colorCounts[colorName]++;
                            if (colorCounts[colorName] >= 3)
                            {
                                return true;
                            }
                        }
                        else
                        {
                            colorCounts.Add(colorName, 1);
                        }
                    }
                }
            }
            return false;
        }

        private bool has3ProductsWithSameCategory(List<Product> products)
        {
            if (products == null || products.Count < 3)
            {
                return false;
            }

            Dictionary<string, int> categoryCounts = new Dictionary<string, int>();
            foreach (Product product in products)
            {
                Category productCategory = product.Category;

                if (productCategory != null)
                {
                    string categoryName = productCategory.Name;

                    if (categoryCounts.ContainsKey(categoryName))
                    {
                        categoryCounts[categoryName]++;
                        if (categoryCounts[categoryName] >= 3)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        categoryCounts.Add(categoryName, 1);
                    }
                }
            }
            return false;
        }

    }
}

