using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Authoris.ViewModels
{
    public class OrderListItemVM
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;
        public string RestaurantName { get; set; } = string.Empty;
        public string RestaurantAddress { get; set; } = string.Empty;
        public string RestaurantPhone { get; set; } = string.Empty;
        public int CourierId { get; set; }
        public string CourierName { get; set; } = string.Empty;
        public string CourierPhone { get; set; } = string.Empty;
        public string CourierTransport { get; set; } = string.Empty;
        public string PaymentTypeName { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Address { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public List<OrderDishItemVM> Items { get; set; } = new List<OrderDishItemVM>();

        public string OrderNumberText => $"Заказ №{Id}";
        public string CreatedAtText => CreatedAt.ToString("dd.MM.yyyy HH:mm");
        public string TotalAmountText => $"{TotalAmount:N0} ₽";

        public string StatusBackground => StatusName switch
        {
            "Создан" => "#E3F2FD",
            "Принят" => "#E0F7FA",
            "Готовится" => "#FFF3CD",
            "Передан курьеру" => "#EDE7F6",
            "В пути" => "#EDE7F6",
            "Доставлен" => "#FCE000",
            "Завершён" => "#D4EDDA",
            "Отменён" => "#F8D7DA",
            _ => "#EEEEEE"
        };

        public string StatusForeground => StatusName switch
        {
            "Создан" => "#1565C0",
            "Принят" => "#00695C",
            "Готовится" => "#856404",
            "Передан курьеру" => "#4527A0",
            "В пути" => "#4527A0",
            "Доставлен" => "#21201F",
            "Завершён" => "#155724",
            "Отменён" => "#721C24",
            _ => "#333333"
        };
    }

    public class OrderDishItemVM
    {
        public int DishId { get; set; }
        public string DishName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal LineTotal => Quantity * Price;
        public string PriceText => $"{Price:N0} ₽";
        public string LineTotalText => $"{LineTotal:N0} ₽";
    }

    public class DishMenuItemVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }

        public string PriceText => $"{Price:N0} ₽";
        public string AvailabilityText => IsAvailable ? "В наличии" : "Нет в наличии";
        public string AvailabilityColor => IsAvailable ? "#2E7D32" : "#C62828";
    }

    public class CartItemVM : INotifyPropertyChanged
    {
        private int _quantity;

        public int DishId { get; set; }
        public string DishName { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
                OnPropertyChanged(nameof(LineTotalText));
            }
        }

        public decimal LineTotal => Quantity * Price;
        public string PriceText => $"{Price:N0} ₽";
        public string LineTotalText => $"{LineTotal:N0} ₽";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
