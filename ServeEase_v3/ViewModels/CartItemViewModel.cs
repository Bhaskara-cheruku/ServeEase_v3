namespace ServeEase_v3.ViewModels
{
    public class CartItemViewModel
    {
        public int CartId { get; set; }
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public decimal Price { get; set; }
        public DateTime ServiceDate { get; set; }
        public int SlotId {  get; set; }
    }
}
