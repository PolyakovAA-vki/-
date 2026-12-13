using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;
using Authoris.Commands;
using Authoris.Patterns;

namespace Authoris.ViewModels
{
    public class CourierViewModel : IScreenViewModel
    {
        private readonly MainViewModel _mainViewModel;
        private readonly DispatcherTimer _autoRefreshTimer;
        private string _lastDbSignature = string.Empty;
        private OrderListItemVM? _selectedOrder;
        private string _selectedFilter = "Мои активные";
        private string _statusMessage = string.Empty;

        public string ScreenTitle => "Яндекс Еда — Кабинет курьера";
        public string CourierHeader { get; }
        public string CourierSubHeader { get; }

        public ObservableCollection<string> Filters { get; } = new ObservableCollection<string>
        {
            "Мои активные",
            "Все мои заказы",
            "Завершённые (мои)"
        };

        public ObservableCollection<OrderListItemVM> Orders { get; } = new ObservableCollection<OrderListItemVM>();
        public ObservableCollection<OrderDishItemVM> SelectedOrderItems { get; } = new ObservableCollection<OrderDishItemVM>();

        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                _selectedFilter = value;
                OnPropertyChanged();
                LoadOrders(SelectedOrder?.Id);
            }
        }

        public OrderListItemVM? SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                OnPropertyChanged();

                SelectedOrderItems.Clear();
                if (_selectedOrder != null)
                {
                    foreach (var item in _selectedOrder.Items)
                        SelectedOrderItems.Add(item);
                }

                OnPropertyChanged(nameof(HasSelectedOrder));
                OnPropertyChanged(nameof(HasNoSelectedOrder));
            }
        }

        public bool HasSelectedOrder => SelectedOrder != null;
        public bool HasNoSelectedOrder => SelectedOrder == null;

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public ICommand RefreshCommand { get; }
        public ICommand AcceptOrderCommand { get; }
        public ICommand MarkDeliveredCommand { get; }
        public ICommand LogoutCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public CourierViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;

            var courier = _mainViewModel.CurrentCourier;
            string transportName = "-";
            if (courier != null)
            {
                using var context = new AppDbContext();
                transportName = context.TransportTypes
                    .Where(t => t.Id == courier.TransportTypeId)
                    .Select(t => t.Name)
                    .FirstOrDefault() ?? "-";
            }

            CourierHeader = $"Курьер: {courier?.FullName ?? "Неизвестно"}";
            CourierSubHeader = courier != null
                ? $"Логин: {courier.Login} • Транспорт: {transportName} • {courier.Phone}"
                : string.Empty;

            RefreshCommand = new RelayCommand(_ =>
            {
                LoadOrders(SelectedOrder?.Id);
                StatusMessage = $"Заказы обновлены ({DateTime.Now:HH:mm:ss})";
            });

            AcceptOrderCommand = new RelayCommand(
                _ => AcceptOrder(),
                _ => CanChangeStatus("Создан"));

            MarkDeliveredCommand = new RelayCommand(
                _ => MarkOrderDelivered(),
                _ => CanChangeStatus("Передан курьеру") || CanChangeStatus("В пути"));

            LogoutCommand = new RelayCommand(_ =>
            {
                _autoRefreshTimer!.Stop();
                _mainViewModel.Logout();
            });

            LoadOrders();

            _autoRefreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _autoRefreshTimer.Tick += (_, _) => CheckOrdersStatusUpdates();
            _autoRefreshTimer.Start();
        }

        private bool CanChangeStatus(string requiredCurrentStatus)
        {
            var courier = _mainViewModel.CurrentCourier;
            return courier != null &&
                   SelectedOrder != null &&
                   SelectedOrder.CourierId == courier.Id &&
                   SelectedOrder.StatusName == requiredCurrentStatus;
        }

        private void CheckOrdersStatusUpdates()
        {
            var courier = _mainViewModel.CurrentCourier;
            if (courier == null)
                return;

            using var context = new AppDbContext();
            var states = context.Orders
                .OrderByDescending(o => o.Id)
                .Select(o => new { o.Id, Status = o.OrderStatus.Name, o.CourierId })
                .ToList();

            string currentSignature = string.Join("|", states.Select(s => $"{s.Id}:{s.Status}:{s.CourierId}"));
            if (currentSignature != _lastDbSignature)
            {
                LoadOrders(SelectedOrder?.Id);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private void LoadOrders(int? preferredOrderId = null)
        {
            var courier = _mainViewModel.CurrentCourier;
            if (courier == null)
                return;

            using var context = new AppDbContext();

            var allStates = context.Orders
                .OrderByDescending(o => o.Id)
                .Select(o => new { o.Id, Status = o.OrderStatus.Name, o.CourierId })
                .ToList();
            _lastDbSignature = string.Join("|", allStates.Select(s => $"{s.Id}:{s.Status}:{s.CourierId}"));

            var query = context.Orders.AsQueryable();

            query = SelectedFilter switch
            {
                "Мои активные" => query.Where(o =>
                    o.CourierId == courier.Id &&
                    o.OrderStatus.Name != "Завершён" &&
                    o.OrderStatus.Name != "Отменён"),
                "Все мои заказы" => query.Where(o => o.CourierId == courier.Id),
                "Завершённые (мои)" => query.Where(o =>
                    o.CourierId == courier.Id &&
                    o.OrderStatus.Name == "Завершён"),
                _ => query.Where(o => o.CourierId == courier.Id)
            };

            var list = query
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListItemVM
                {
                    Id = o.Id,
                    ClientName = o.Client.Name,
                    ClientPhone = o.Client.Phone,
                    RestaurantName = o.Restaurant.Name,
                    RestaurantAddress = o.Restaurant.Address,
                    RestaurantPhone = o.Restaurant.Phone,
                    CourierId = o.CourierId,
                    CourierName = o.Courier.FullName,
                    CourierPhone = o.Courier.Phone,
                    CourierTransport = o.Courier.TransportType.Name,
                    PaymentTypeName = o.PaymentType.Name,
                    StatusName = o.OrderStatus.Name,
                    CreatedAt = o.CreatedAt,
                    Address = o.Address,
                    TotalAmount = o.OrderItems.Sum(oi => oi.Quantity * oi.Price),
                    Items = o.OrderItems.Select(oi => new OrderDishItemVM
                    {
                        DishId = oi.DishId,
                        DishName = oi.Dish.Name,
                        Quantity = oi.Quantity,
                        Price = oi.Price
                    }).ToList()
                })
                .ToList();

            Orders.Clear();
            foreach (var item in list)
                Orders.Add(item);

            SelectedOrder = (preferredOrderId.HasValue
                    ? Orders.FirstOrDefault(o => o.Id == preferredOrderId.Value)
                    : null)
                ?? Orders.FirstOrDefault();
        }

        private void AcceptOrder()
        {
            if (SelectedOrder == null)
                return;

            using var context = new AppDbContext();
            var order = context.Orders.FirstOrDefault(o => o.Id == SelectedOrder.Id);
            var acceptedStatus = context.OrderStatuses.FirstOrDefault(s => s.Name == "Принят");

            if (order == null || acceptedStatus == null)
                return;

            order.OrderStatusId = acceptedStatus.Id;
            context.SaveChanges();

            int orderId = order.Id;
            LoadOrders(orderId);
            OrderStatusService.StartPreparationCycle(orderId);
            StatusMessage = $"Заказ №{orderId} принят! Через 5 сек. перейдёт в «Готовится», ещё через 5 сек. — «Передан курьеру».";
        }

        private void MarkOrderDelivered()
        {
            if (SelectedOrder == null)
                return;

            using var context = new AppDbContext();
            var order = context.Orders.FirstOrDefault(o => o.Id == SelectedOrder.Id);
            var deliveredStatus = context.OrderStatuses.FirstOrDefault(s => s.Name == "Доставлен");

            if (order == null || deliveredStatus == null)
                return;

            order.OrderStatusId = deliveredStatus.Id;
            context.SaveChanges();

            int orderId = order.Id;
            LoadOrders(orderId);
            OrderStatusService.StartCompletionCycle(orderId);
            StatusMessage = $"Заказ №{orderId} отмечен как «Доставлен»! Через 5 сек. статус станет «Завершён».";
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
