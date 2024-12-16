namespace ServeEase_v3.ViewModels
{
    public class CartViewModel
    {
        public List<CartItemViewModel> CartItems { get; set; }
        public List<UserAddress> Addresses { get; set; }
        public List<Slot> slots { get; set; }
    }
}
