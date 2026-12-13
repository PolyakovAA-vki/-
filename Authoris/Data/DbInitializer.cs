using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Authoris.Models;
using Authoris.Patterns;

namespace Authoris
{
    public static class DbInitializer
    {
        public static string CurrentServerName { get; private set; } = @"DBSRV\ZH2026";

        public static void Initialize()
        {
            string[] servers =
            {
                @"DBSRV\ZH2026",
                "localhost",
                @"(localdb)\mssqllocaldb",
                @".\SQLEXPRESS"
            };

            Exception? lastError = null;

            foreach (string server in servers)
            {
                try
                {
                    AppDbContext.ConnectionString =
                        $"Server={server};Database=DeliveryDB;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3;";

                    using var context = new AppDbContext();
                    context.Database.Migrate();
                    Seed(context);

                    AppDbContext.ConnectionString =
                        $"Server={server};Database=DeliveryDB;Trusted_Connection=True;TrustServerCertificate=True;";
                    CurrentServerName = $"{server} (DeliveryDB)";
                    OrderStatusService.ResumePendingOrders();
                    return;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                }
            }

            if (lastError != null)
                throw lastError;
        }

        private static void Seed(AppDbContext context)
        {
            string[] statuses = { "Создан", "Принят", "Готовится", "Передан курьеру", "Доставлен", "Завершён", "Отменён" };
            foreach (var name in statuses)
            {
                if (!context.OrderStatuses.Any(s => s.Name == name))
                    context.OrderStatuses.Add(new OrderStatus { Name = name });
            }
            context.SaveChanges();

            string[] payments = { "Картой онлайн", "Наличными курьеру", "СБП" };
            foreach (var name in payments)
            {
                if (!context.PaymentTypes.Any(p => p.Name == name))
                    context.PaymentTypes.Add(new PaymentType { Name = name });
            }
            context.SaveChanges();

            string[] transports = { "Пеший", "Велосипед", "Самокат", "Автомобиль" };
            foreach (var name in transports)
            {
                if (!context.TransportTypes.Any(t => t.Name == name))
                    context.TransportTypes.Add(new TransportType { Name = name });
            }
            context.SaveChanges();

            if (!context.Restaurants.Any())
            {
                var r1 = new Restaurant { Name = "Вкусно — и точка", Address = "ул. Ленина, 15", Phone = "+7 (495) 111-22-33", Rating = 4.7m };
                var r2 = new Restaurant { Name = "Додо Пицца", Address = "пр. Мира, 42", Phone = "+7 (495) 222-33-44", Rating = 4.9m };
                var r3 = new Restaurant { Name = "Якитория", Address = "ул. Пушкина, 8", Phone = "+7 (495) 333-44-55", Rating = 4.6m };
                var r4 = new Restaurant { Name = "Теремок", Address = "ул. Советская, 21", Phone = "+7 (495) 444-55-66", Rating = 4.8m };

                context.Restaurants.AddRange(r1, r2, r3, r4);
                context.SaveChanges();

                if (!context.Dishes.Any())
                {
                    context.RestaurantDishes.AddRange(
                        new RestaurantDish { RestaurantId = r1.Id, Dish = new Dish { Name = "Гранд Бургер", Description = "Говяжья котлета, сыр чеддер, огурцы", Price = 249m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r1.Id, Dish = new Dish { Name = "Картофель Фри", Description = "Хрустящий картофель с солью", Price = 129m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r1.Id, Dish = new Dish { Name = "Куриные наггетсы (9 шт.)", Description = "Куриное филе в панировке", Price = 189m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r1.Id, Dish = new Dish { Name = "Шейк Клубничный", Description = "Молочный коктейль", Price = 149m, IsAvailable = false } },

                        new RestaurantDish { RestaurantId = r2.Id, Dish = new Dish { Name = "Пицца Пепперони 30 см", Description = "Пепперони, моцарелла, томатный соус", Price = 589m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r2.Id, Dish = new Dish { Name = "Пицца Четыре сыра 30 см", Description = "Моцарелла, чеддер, пармезан, блю чиз", Price = 649m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r2.Id, Dish = new Dish { Name = "Додстер классический", Description = "Пшеничная лепёшка с цыплёнком", Price = 219m, IsAvailable = true } },

                        new RestaurantDish { RestaurantId = r3.Id, Dish = new Dish { Name = "Ролл Филадельфия", Description = "Лосось, сливочный сыр, огурец", Price = 490m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r3.Id, Dish = new Dish { Name = "Ролл Калифорния", Description = "Краб-микс, авокадо, икра тобико", Price = 420m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r3.Id, Dish = new Dish { Name = "Суп Том Ям", Description = "Острый суп с креветками и рисом", Price = 540m, IsAvailable = true } },

                        new RestaurantDish { RestaurantId = r4.Id, Dish = new Dish { Name = "Блин Илья Муромец", Description = "С ветчиной, сыром и грибами", Price = 295m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r4.Id, Dish = new Dish { Name = "Блин со сгущёнкой", Description = "Горячий блин со сгущёнкой", Price = 175m, IsAvailable = true } },
                        new RestaurantDish { RestaurantId = r4.Id, Dish = new Dish { Name = "Борщ со сметаной", Description = "Борщ со сметаной и гренками", Price = 260m, IsAvailable = true } }
                    );
                    context.SaveChanges();
                }
            }

            if (!context.Couriers.Any())
            {
                var bike = context.TransportTypes.First(t => t.Name == "Велосипед");
                var scooter = context.TransportTypes.First(t => t.Name == "Самокат");
                var car = context.TransportTypes.First(t => t.Name == "Автомобиль");

                context.Couriers.AddRange(
                    new Courier { Login = "courier1", Password = "1234", FullName = "Алексей Смирнов", Phone = "+79001112233", TransportTypeId = bike.Id },
                    new Courier { Login = "courier2", Password = "1234", FullName = "Дмитрий Козлов", Phone = "+79002223344", TransportTypeId = scooter.Id },
                    new Courier { Login = "courier3", Password = "1234", FullName = "Сергей Волков", Phone = "+79003334455", TransportTypeId = car.Id }
                );
                context.SaveChanges();
            }

            if (!context.Clients.Any())
            {
                context.Clients.AddRange(
                    new Client { Name = "Иван Петров", Phone = "+79991112233", Email = "ivan@mail.ru", Password = "1234" },
                    new Client { Name = "Анна Соколова", Phone = "+79994445566", Email = "anna@mail.ru", Password = "1234" }
                );
                context.SaveChanges();
            }

            if (!context.Orders.Any())
            {
                var client1 = context.Clients.FirstOrDefault();
                var client2 = context.Clients.Skip(1).FirstOrDefault() ?? client1;
                var courier1 = context.Couriers.FirstOrDefault();
                var courier2 = context.Couriers.Skip(1).FirstOrDefault() ?? courier1;
                var payCard = context.PaymentTypes.FirstOrDefault();
                var stHanded = context.OrderStatuses.FirstOrDefault(s => s.Name == "Передан курьеру") ?? context.OrderStatuses.First();
                var stCreated = context.OrderStatuses.FirstOrDefault(s => s.Name == "Создан") ?? stHanded;
                var stFinished = context.OrderStatuses.FirstOrDefault(s => s.Name == "Завершён") ?? stHanded;

                var firstRest = context.Restaurants.FirstOrDefault();
                if (client1 == null || courier1 == null || payCard == null || firstRest == null)
                    return;

                var dishes = context.RestaurantDishes
                    .Where(rd => rd.RestaurantId == firstRest.Id && rd.Dish.IsAvailable)
                    .Select(rd => rd.Dish)
                    .Take(2)
                    .ToList();

                if (dishes.Count > 0)
                {
                    var order1 = new OrderBuilder()
                        .SetClient(client1.Id)
                        .SetRestaurant(firstRest.Id)
                        .SetCourier(courier1.Id)
                        .SetPaymentType(payCard.Id)
                        .SetStatus(stHanded.Id)
                        .SetCreatedAt(DateTime.Now.AddMinutes(-25))
                        .SetAddress("ул. Гагарина, д. 12, кв. 45")
                        .Build();

                    context.Orders.Add(order1);
                    context.SaveChanges();

                    foreach (var d in dishes)
                    {
                        context.OrderItems.Add(new OrderItem
                        {
                            OrderId = order1.Id,
                            DishId = d.Id,
                            Quantity = 1,
                            Price = d.Price
                        });
                    }
                    context.SaveChanges();

                    var order2 = new OrderBuilder()
                        .SetClient(client1.Id)
                        .SetRestaurant(firstRest.Id)
                        .SetCourier(courier1.Id)
                        .SetPaymentType(payCard.Id)
                        .SetStatus(stCreated.Id)
                        .SetCreatedAt(DateTime.Now.AddMinutes(-5))
                        .SetAddress("ул. Гагарина, д. 12, кв. 45")
                        .Build();

                    context.Orders.Add(order2);
                    context.SaveChanges();

                    context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order2.Id,
                        DishId = dishes[0].Id,
                        Quantity = 2,
                        Price = dishes[0].Price
                    });
                    context.SaveChanges();

                    if (client2 != null && courier2 != null)
                    {
                        var order3 = new OrderBuilder()
                            .SetClient(client2.Id)
                            .SetRestaurant(firstRest.Id)
                            .SetCourier(courier2.Id)
                            .SetPaymentType(payCard.Id)
                            .SetStatus(stFinished.Id)
                            .SetCreatedAt(DateTime.Now.AddDays(-1))
                            .SetAddress("пр. Победы, д. 7, кв. 19")
                            .Build();

                        context.Orders.Add(order3);
                        context.SaveChanges();

                        context.OrderItems.Add(new OrderItem
                        {
                            OrderId = order3.Id,
                            DishId = dishes[0].Id,
                            Quantity = 1,
                            Price = dishes[0].Price
                        });
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}
