using System.Collections.Generic;
using System.Windows.Controls;

namespace Authoris.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public decimal Rating { get; set; }

        public ICollection<RestaurantDish> RestaurantDishes { get; set; } = new List<RestaurantDish>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}