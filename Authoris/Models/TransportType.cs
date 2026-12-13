using System.Collections.Generic;

namespace Authoris.Models
{
    public class TransportType
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Courier> Couriers { get; set; } = new List<Courier>();
    }
}