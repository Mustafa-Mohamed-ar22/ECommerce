using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Core.Entities
{
    public class ApplicationUser : IdentityUser
	{
		public string FullName { get; set; }
		public string FullAddress { get; set; }
		public bool isActive { get; set; }
		public DateTime? LastLogin { get; set; }
		public DateTime? CreatedAt { get; set; }

		public Cart? Cart { get; set; }
		public List<Order> Orders { get; set; }	= new List<Order>();

        public ICollection<Review> Reviews { get; set; } = new List<Review>(); 
        public Wishlist? Wishlist { get; set; } 

    }
}
