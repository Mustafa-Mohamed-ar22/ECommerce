namespace ECommerce.Core.Repos
{
    public interface IGuestCartRepo
    {
        List<(int ProductId, int Quantity, decimal UnitPrice)> GetGuestCartItems();
        void SaveGuestCartItem(int productId, int quantity, decimal price);
        void ClearGuestCart();
        bool AddItemToGuestCart(int productId, int quantity, decimal price);
        bool UpdateGuestCartItemQuantity(int productId, int quantity);
        bool RemoveItemFromGuestCart(int productId);
        int GetGuestCartItemCount();
    }
}