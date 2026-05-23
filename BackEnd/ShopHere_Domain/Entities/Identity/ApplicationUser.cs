using Microsoft.AspNetCore.Identity;
using ShopHere_DomainLayer.Entities.Cart;
using ShopHere_DomainLayer.Entities.Customer;
using ShopHere_DomainLayer.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopHere_DomainLayer.Entities.Identity
{
    public  class ApplicationUser:IdentityUser
    {
        public required string FullName { get; set; }
        public string? Address { get; set; }

        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ShoppingCart? ShoppingCart { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
        public ICollection<Address> Addresses { get; set; } = new List<Address>();

    }
}
