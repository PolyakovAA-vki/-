using System.Collections.Generic;
using System.Net;
using System.Windows.Controls;

namespace Authoris.Models
{
    public class Courier
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public int TransportTypeId { get; set; }

        public TransportType TransportType { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}