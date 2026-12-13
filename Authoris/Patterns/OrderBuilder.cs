using System;
using Authoris.Models;

namespace Authoris.Patterns
{
    public class OrderBuilder
    {
        private Order _order = new Order();

        public OrderBuilder SetClient(int clientId)
        {
            _order.ClientId = clientId;
            return this;
        }

        public OrderBuilder SetRestaurant(int restaurantId)
        {
            _order.RestaurantId = restaurantId;
            return this;
        }

        public OrderBuilder SetCourier(int courierId)
        {
            _order.CourierId = courierId;
            return this;
        }

        public OrderBuilder SetPaymentType(int paymentTypeId)
        {
            _order.PaymentTypeId = paymentTypeId;
            return this;
        }

        public OrderBuilder SetStatus(int orderStatusId)
        {
            _order.OrderStatusId = orderStatusId;
            return this;
        }

        public OrderBuilder SetCreatedAt(DateTime createdAt)
        {
            _order.CreatedAt = createdAt;
            return this;
        }

        public OrderBuilder SetAddress(string address)
        {
            _order.Address = address;
            return this;
        }

        public Order Build()
        {
            return _order;
        }
    }
}
