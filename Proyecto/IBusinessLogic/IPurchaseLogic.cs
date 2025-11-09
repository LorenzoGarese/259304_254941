using Domain.DTO;

namespace IBusinessLogic
{
    public interface IPurchaseLogic
    {
        PurchaseResponseDTO AddPurchase(CreatePurchaseRequestDTO purchaseRequestDTO, string token);
        void DeletePurchaseById(int purchaseId);
        PurchaseResponseDTO GetPurchaseById(int purchaseId);
        IEnumerable<PurchaseResponseDTO> GetPurchases(string token);
    }
}
