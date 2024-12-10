namespace ServeEase_v3.ViewModels
{
    public class PaymentViewModel
    {
        public List<CartItemViewModel> cartItems {  get; set; }
        public int AddressId {  get; set; }
        public UserAddress Address {  get; set; }
        public List<Slot> slots { get; set; }
        public User User { get; set; }
        public String PaymentMode {  get; set; }
    }
}
