using System.Linq;
using System.Threading.Tasks;

namespace Authoris
{
    public static class OrderStatusService
    {
        public static async void StartPreparationCycle(int orderId)
        {
            try
            {
                await Task.Delay(5000);
                if (!TryChangeStatus(orderId, expectedStatus: "Принят", nextStatus: "Готовится"))
                    return;

                await Task.Delay(5000);
                TryChangeStatus(orderId, expectedStatus: "Готовится", nextStatus: "Передан курьеру");
            }
            catch
            {
            }
        }

        public static async void StartHandoverCycle(int orderId)
        {
            try
            {
                await Task.Delay(5000);
                TryChangeStatus(orderId, expectedStatus: "Готовится", nextStatus: "Передан курьеру");
            }
            catch
            {
            }
        }

        public static async void StartCompletionCycle(int orderId)
        {
            try
            {
                await Task.Delay(5000);
                TryChangeStatus(orderId, expectedStatus: "Доставлен", nextStatus: "Завершён");
            }
            catch
            {
            }
        }

        public static void ResumePendingOrders()
        {
            using var context = new AppDbContext();

            var pendingOrders = context.Orders
                .Where(o => o.OrderStatus.Name == "Принят" ||
                            o.OrderStatus.Name == "Готовится" ||
                            o.OrderStatus.Name == "Доставлен")
                .Select(o => new { o.Id, Status = o.OrderStatus.Name })
                .ToList();

            foreach (var item in pendingOrders)
            {
                if (item.Status == "Принят")
                    StartPreparationCycle(item.Id);
                else if (item.Status == "Готовится")
                    StartHandoverCycle(item.Id);
                else if (item.Status == "Доставлен")
                    StartCompletionCycle(item.Id);
            }
        }

        private static bool TryChangeStatus(int orderId, string expectedStatus, string nextStatus)
        {
            using var context = new AppDbContext();
            var order = context.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                return false;

            string? currentStatusName = context.OrderStatuses
                .Where(s => s.Id == order.OrderStatusId)
                .Select(s => s.Name)
                .FirstOrDefault();

            if (currentStatusName != expectedStatus)
                return false;

            var targetStatus = context.OrderStatuses.FirstOrDefault(s => s.Name == nextStatus);
            if (targetStatus == null)
                return false;

            order.OrderStatusId = targetStatus.Id;
            context.SaveChanges();
            return true;
        }
    }
}
