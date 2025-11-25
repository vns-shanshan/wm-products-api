using WM.Products.Data;

namespace WM.Products.Services
{
    public interface IBuyerService
    {
        bool BuyerExists(string buyerId);
    }

    public class BuyerService : IBuyerService
    {
        public bool BuyerExists(string buyerId)
        {
            return BuyerStore.Buyers.Any((b) => b.Id == buyerId);
        }
    }
}
