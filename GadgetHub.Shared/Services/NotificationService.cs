using GadgetHub.Shared.Models;

namespace GadgetHub.Shared.Services
{
    public interface INotificationService
    {
        Task SendOrderConfirmationAsync(Order order);
        Task SendQuotationReceivedAsync(Order order);
        Task SendOrderShippedAsync(Order order);
        Task SendOrderDeliveredAsync(Order order);
    }

    public class NotificationService : INotificationService
    {
        public async Task SendOrderConfirmationAsync(Order order)
        {
            // In a real application, this would send email/SMS notifications
            // For now, we'll just log the notification
            await Task.Run(() =>
            {
                Console.WriteLine($"📧 Order Confirmation sent to {order.Customer?.Email}");
                Console.WriteLine($"   Order: {order.OrderNumber}");
                Console.WriteLine($"   Status: {order.Status}");
                Console.WriteLine($"   Total: ${order.TotalAmount:F2}");
            });
        }

        public async Task SendQuotationReceivedAsync(Order order)
        {
            await Task.Run(() =>
            {
                Console.WriteLine($"📧 Quotation Received notification sent to {order.Customer?.Email}");
                Console.WriteLine($"   Order: {order.OrderNumber}");
                Console.WriteLine($"   Message: We have received quotations from our distributors and are reviewing them.");
            });
        }

        public async Task SendOrderShippedAsync(Order order)
        {
            await Task.Run(() =>
            {
                Console.WriteLine($"📧 Order Shipped notification sent to {order.Customer?.Email}");
                Console.WriteLine($"   Order: {order.OrderNumber}");
                Console.WriteLine($"   Message: Your order has been shipped and is on its way!");
            });
        }

        public async Task SendOrderDeliveredAsync(Order order)
        {
            await Task.Run(() =>
            {
                Console.WriteLine($"📧 Order Delivered notification sent to {order.Customer?.Email}");
                Console.WriteLine($"   Order: {order.OrderNumber}");
                Console.WriteLine($"   Message: Your order has been delivered successfully!");
            });
        }
    }
} 