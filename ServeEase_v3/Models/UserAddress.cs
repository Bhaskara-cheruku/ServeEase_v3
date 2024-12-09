namespace ServeEase_v3.Models
{
    public class UserAddress
    {
        public int Id { get; set; }
        public string UserId { get; set; }  // Foreign key to AspNetUsers
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public bool IsPrimary { get; set; }  // Optionally mark one address as the default

        public virtual User User { get; set; }
    }

}
