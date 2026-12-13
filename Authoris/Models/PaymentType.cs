using System.Collections.Generic;
using System.Windows.Controls;

namespace Authoris.Models
{
    public class PaymentType
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}