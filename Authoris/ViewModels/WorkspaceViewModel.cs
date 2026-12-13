using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Authoris.Commands;
using Authoris.Models;
using Authoris.Patterns;

namespace Authoris.ViewModels
{
    public class WorkspaceViewModel : IScreenViewModel
    {
        private readonly MainViewModel _mainViewModel;
        private readonly DispatcherTimer _autoRefreshTimer;
        private int? _cartRestaurantId;
        private string _lastDbSignature = string.Empty;

        private int _selectedTabIndex;
        private OrderListItemVM? _selectedOrder;
        private string _selectedStatusFilter = "Все";
        private string _searchText = string.Empty;
        private string _statusMessage = string.Empty;

        private Restaurant? _selectedRestaurant;
        private DishMenuItemVM? _selectedDish;
        private PaymentType? _selectedPaymentType;
        private string _deliveryAddress = "ул. Гагарина, д. 12, кв. 45";

        public string ScreenTitle => "Яндекс Еда — Личный кабинет клиента";
        public string UserHeader { get; }
        public string UserContactInfo { get; }

        public ObservableCollection<OrderListItemVM> Orders { get; } = new ObservableCollection<OrderListItemVM>();
        public ObservableCollection<OrderDishItemVM> SelectedOrderItems { get; } = new ObservableCollection<OrderDishItemVM>();

        public ObservableCollection<string> StatusFilters { get; } = new ObservableCollection<string>
        {
            "Все", "Активные", "Создан", "Принят", "Готовится", "Передан курьеру", "Доставлен", "Завершён", "Отменён"
        };

        public ObservableCollection<Restaurant> Restaurants { get; } = new ObservableCollection<Restaurant>();
        public ObservableCollection<DishMenuItemVM> RestaurantDishes { get; } = new ObservableCollection<DishMenuItemVM>();
        public ObservableCollection<CartItemVM> CartItems { get; } = new ObservableCollection<CartItemVM>();
        public ObservableCollection<PaymentType> PaymentTypes { get; } = new ObservableCollection<PaymentType>();

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set { _selectedTabIndex = value; OnPropertyChanged(); }
        }

        public OrderListItemVM? SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                OnPropertyChanged();
                UpdateSelectedOrderDetails();
                OnPropertyChanged(nameof(HasSelectedOrder));
                OnPropertyChanged(nameof(HasNoSelectedOrder));
                OnPropertyChanged(nameof(TrackingStepValue));
                OnPropertyChanged(nameof(TrackingStepText));
                OnPropertyChanged(nameof(IsOrderCancelled));
            }
        }

        public bool HasSelectedOrder => SelectedOrder != null;
        public bool HasNoSelectedOrder => SelectedOrder == null;
        public bool IsOrderCancelled => SelectedOrder?.StatusName == "Отменён";

        public int TrackingStepValue => SelectedOrder?.StatusName switch
        {
            "Создан" => 1,
            "Принят" => 2,
            "Готовится" => 3,
            "Передан курьеру" => 4,
            "В пути" => 4,
            "Доставлен" => 5,
            "Завершён" => 6,
            _ => 0
        };

        public string TrackingStepText
        {
            get
            {
                if (SelectedOrder == null) return string.Empty;
                if (SelectedOrder.StatusName == "Отменён") return "Заказ отменён";
                return $"Этап {TrackingStepValue} из 6: {SelectedOrder.StatusName}";
            }
        }

        public string SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                _selectedStatusFilter = value;
                OnPropertyChanged();
                LoadClientOrders(SelectedOrder?.Id);
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                LoadClientOrders(SelectedOrder?.Id);
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public Restaurant? SelectedRestaurant
        {
            get => _selectedRestaurant;
            set
            {
                _selectedRestaurant = value;
                OnPropertyChanged();
                LoadDishesForRestaurant();
            }
        }

        public DishMenuItemVM? SelectedDish
        {
            get => _selectedDish;
            set { _selectedDish = value; OnPropertyChanged(); }
        }

        public PaymentType? SelectedPaymentType
        {
            get => _selectedPaymentType;
            set { _selectedPaymentType = value; OnPropertyChanged(); }
        }

        public string DeliveryAddress
        {
            get => _deliveryAddress;
            set { _deliveryAddress = value; OnPropertyChanged(); }
        }

        public string CartTotalText => $"{CartItems.Sum(i => i.LineTotal):N0} ₽";

        public ICommand RefreshOrdersCommand { get; }
        public ICommand CancelOrderCommand { get; }
        public ICommand AddToCartCommand { get; }
        public ICommand IncreaseCartQtyCommand { get; }
        public ICommand DecreaseCartQtyCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand ClearCartCommand { get; }
        public ICommand PlaceOrderCommand { get; }
        public ICommand LogoutCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public WorkspaceViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;

            var client = _mainViewModel.CurrentClient;
            UserHeader = $"Клиент: {client?.Name ?? "Пользователь"}";
            UserContactInfo = client != null ? $"{client.Email} • {client.Phone}" : string.Empty;

            RefreshOrdersCommand = new RelayCommand(_ =>
            {
                LoadClientOrders(SelectedOrder?.Id);
                StatusMessage = $"Заказы обновлены ({DateTime.Now:HH:mm:ss})";
            });

            CancelOrderCommand = new RelayCommand(
                _ => CancelSelectedOrder(),
                _ => SelectedOrder != null &&
                     (SelectedOrder.StatusName == "Создан" ||
                      SelectedOrder.StatusName == "Принят" ||
                      SelectedOrder.StatusName == "Готовится"));

            AddToCartCommand = new RelayCommand(
                _ => AddSelectedDishToCart(),
                _ => SelectedDish != null && SelectedDish.IsAvailable);

            IncreaseCartQtyCommand = new RelayCommand(
                param => ChangeCartQty(param as CartItemVM, +1),
                param => param is CartItemVM);

            DecreaseCartQtyCommand = new RelayCommand(
                param => ChangeCartQty(param as CartItemVM, -1),
                param => param is CartItemVM);

            RemoveFromCartCommand = new RelayCommand(
                param => RemoveCartItem(param as CartItemVM),
                param => param is CartItemVM);

            ClearCartCommand = new RelayCommand(
                _ => ClearCart(),
                _ => CartItems.Count > 0);

            PlaceOrderCommand = new RelayCommand(
                _ => PlaceOrder(),
                _ => CartItems.Count > 0 &&
                     SelectedRestaurant != null &&
                     SelectedPaymentType != null &&
                     !string.IsNullOrWhiteSpace(DeliveryAddress));

            LogoutCommand = new RelayCommand(_ =>
            {
                _autoRefreshTimer!.Stop();
                _mainViewModel.Logout();
            });

            LoadCatalogData();
            LoadClientOrders();

            _autoRefreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _autoRefreshTimer.Tick += (_, _) => CheckOrdersStatusUpdates();
            _autoRefreshTimer.Start();
        }

        private void CheckOrdersStatusUpdates()
        {
            var currentClient = _mainViewModel.CurrentClient;
            if (currentClient == null)
                return;

            using var context = new AppDbContext();
            var states = context.Orders
                .Where(o => o.ClientId == currentClient.Id)
                .OrderByDescending(o => o.Id)
                .Select(o => new { o.Id, Status = o.OrderStatus.Name, o.CourierId })
                .ToList();

            string currentSignature = string.Join("|", states.Select(s => $"{s.Id}:{s.Status}:{s.CourierId}"));
            if (currentSignature != _lastDbSignature)
            {
                LoadClientOrders(SelectedOrder?.Id);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private void LoadCatalogData()
        {
            using var context = new AppDbContext();

            var restaurants = context.Restaurants
                .OrderByDescending(r => r.Rating)
                .ToList();

            Restaurants.Clear();
            foreach (var r in restaurants)
                Restaurants.Add(r);

            var paymentTypes = context.PaymentTypes
                .OrderBy(p => p.Id)
                .ToList();

            PaymentTypes.Clear();
            foreach (var p in paymentTypes)
                PaymentTypes.Add(p);

            SelectedPaymentType = PaymentTypes.FirstOrDefault();
            SelectedRestaurant = Restaurants.FirstOrDefault();
        }

        private void LoadDishesForRestaurant()
        {
            RestaurantDishes.Clear();
            SelectedDish = null;

            if (SelectedRestaurant == null)
                return;

            using var context = new AppDbContext();

            var dishes = context.RestaurantDishes
                .Where(rd => rd.RestaurantId == SelectedRestaurant.Id)
                .OrderByDescending(rd => rd.Dish.IsAvailable)
                .ThenBy(rd => rd.Dish.Name)
                .Select(rd => new DishMenuItemVM
                {
                    Id = rd.Dish.Id,
                    Name = rd.Dish.Name,
                    Description = rd.Dish.Description,
                    Price = rd.Dish.Price,
                    IsAvailable = rd.Dish.IsAvailable
                })
                .ToList();

            foreach (var d in dishes)
                RestaurantDishes.Add(d);

            SelectedDish = RestaurantDishes.FirstOrDefault(d => d.IsAvailable);
        }

        private void LoadClientOrders(int? preferredOrderId = null)
        {
            var currentClient = _mainViewModel.CurrentClient;
            if (currentClient == null)
                return;

            using var context = new AppDbContext();

            var allStates = context.Orders
                .Where(o => o.ClientId == currentClient.Id)
                .OrderByDescending(o => o.Id)
                .Select(o => new { o.Id, Status = o.OrderStatus.Name, o.CourierId })
                .ToList();
            _lastDbSignature = string.Join("|", allStates.Select(s => $"{s.Id}:{s.Status}:{s.CourierId}"));

            var query = context.Orders
                .Where(o => o.ClientId == currentClient.Id);

            if (SelectedStatusFilter == "Активные")
            {
                query = query.Where(o => o.OrderStatus.Name != "Завершён" && o.OrderStatus.Name != "Отменён");
            }
            else if (SelectedStatusFilter != "Все")
            {
                query = query.Where(o => o.OrderStatus.Name == SelectedStatusFilter);
            }

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string search = SearchText.Trim();
                query = query.Where(o =>
                    o.Id.ToString().Contains(search) ||
                    o.Restaurant.Name.Contains(search) ||
                    o.Address.Contains(search));
            }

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

            if (Orders.Count > 0 && DeliveryAddress == "ул. Гагарина, д. 12, кв. 45")
                DeliveryAddress = Orders[0].Address;

            SelectedOrder = (preferredOrderId.HasValue
                    ? Orders.FirstOrDefault(o => o.Id == preferredOrderId.Value)
                    : null)
                ?? Orders.FirstOrDefault();
        }

        private void UpdateSelectedOrderDetails()
        {
            SelectedOrderItems.Clear();
            if (SelectedOrder == null)
                return;

            foreach (var item in SelectedOrder.Items)
                SelectedOrderItems.Add(item);
        }

        private void CancelSelectedOrder()
        {
            if (SelectedOrder == null)
                return;

            var confirm = MessageBox.Show(
                $"Отменить заказ №{SelectedOrder.Id}?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
                return;

            using var context = new AppDbContext();
            var order = context.Orders.FirstOrDefault(o => o.Id == SelectedOrder.Id);
            var cancelledStatus = context.OrderStatuses.FirstOrDefault(s => s.Name == "Отменён");

            if (order != null && cancelledStatus != null)
            {
                order.OrderStatusId = cancelledStatus.Id;
                context.SaveChanges();
                LoadClientOrders(order.Id);
                StatusMessage = $"Заказ №{order.Id} отменён";
            }
        }

        private void AddSelectedDishToCart()
        {
            if (SelectedDish == null || !SelectedDish.IsAvailable || SelectedRestaurant == null)
                return;

            if (CartItems.Count > 0 && _cartRestaurantId.HasValue && _cartRestaurantId.Value != SelectedRestaurant.Id)
            {
                var answer = MessageBox.Show(
                    "В корзине уже есть блюда из другого ресторана. Очистить корзину?",
                    "Смена ресторана",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (answer != MessageBoxResult.Yes)
                    return;

                CartItems.Clear();
            }

            _cartRestaurantId = SelectedRestaurant.Id;

            var existing = CartItems.FirstOrDefault(c => c.DishId == SelectedDish.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                CartItems.Add(new CartItemVM
                {
                    DishId = SelectedDish.Id,
                    DishName = SelectedDish.Name,
                    Price = SelectedDish.Price,
                    Quantity = 1
                });
            }

            OnPropertyChanged(nameof(CartTotalText));
            StatusMessage = $"Добавлено в корзину: {SelectedDish.Name}";
        }

        private void ChangeCartQty(CartItemVM? item, int delta)
        {
            if (item == null)
                return;

            int nextQty = item.Quantity + delta;
            if (nextQty <= 0)
            {
                CartItems.Remove(item);
                if (CartItems.Count == 0)
                    _cartRestaurantId = null;
            }
            else
            {
                item.Quantity = nextQty;
            }

            OnPropertyChanged(nameof(CartTotalText));
        }

        private void RemoveCartItem(CartItemVM? item)
        {
            if (item == null)
                return;

            CartItems.Remove(item);
            if (CartItems.Count == 0)
                _cartRestaurantId = null;

            OnPropertyChanged(nameof(CartTotalText));
        }

        private void ClearCart()
        {
            CartItems.Clear();
            _cartRestaurantId = null;
            OnPropertyChanged(nameof(CartTotalText));
        }

        private void PlaceOrder()
        {
            var currentClient = _mainViewModel.CurrentClient;
            if (currentClient == null || CartItems.Count == 0 || SelectedPaymentType == null)
                return;

            int restaurantId = _cartRestaurantId ?? SelectedRestaurant?.Id ?? 0;
            if (restaurantId == 0)
                return;

            using var context = new AppDbContext();

            var createdStatus = context.OrderStatuses.FirstOrDefault(s => s.Name == "Создан")
                                ?? context.OrderStatuses.First();

            var assignedCourier = context.Couriers
                .OrderBy(c => c.Orders.Count(o => o.OrderStatus.Name != "Завершён" && o.OrderStatus.Name != "Отменён"))
                .ThenBy(c => c.Id)
                .FirstOrDefault();

            if (assignedCourier == null)
            {
                MessageBox.Show("В БД нет курьеров для назначения заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newOrder = new OrderBuilder()
                .SetClient(currentClient.Id)
                .SetRestaurant(restaurantId)
                .SetCourier(assignedCourier.Id)
                .SetPaymentType(SelectedPaymentType.Id)
                .SetStatus(createdStatus.Id)
                .SetCreatedAt(DateTime.Now)
                .SetAddress(DeliveryAddress.Trim())
                .Build();

            context.Orders.Add(newOrder);
            context.SaveChanges();

            foreach (var item in CartItems)
            {
                context.OrderItems.Add(new OrderItem
                {
                    OrderId = newOrder.Id,
                    DishId = item.DishId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }
            context.SaveChanges();

            ClearCart();
            SelectedStatusFilter = "Все";
            LoadClientOrders(newOrder.Id);
            SelectedTabIndex = 1;
            StatusMessage = $"Заказ №{newOrder.Id} создан! Курьер: {assignedCourier.FullName} (логин: {assignedCourier.Login})";
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
