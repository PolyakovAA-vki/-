using System.Collections.Generic;

namespace Authoris.Models
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }

        public ICollection<RestaurantDish> RestaurantDishes { get; set; } = new List<RestaurantDish>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}