using GadgetHub.Shared.DTOs;

namespace GadgetHub.Customer.Services
{
    public class CartItem
    {
        public ProductDto Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal TotalPrice => Product.BasePrice * Quantity;
    }

    public class CartService
    {
        private readonly List<CartItem> _items = new();

        public event Action? OnCartChanged;

        public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

        private void NotifyCartChanged()
        {
            OnCartChanged?.Invoke();
        }

        public int ItemCount => _items.Sum(i => i.Quantity);

        public decimal TotalAmount => _items.Sum(i => i.TotalPrice);

        public void AddItem(ProductDto product, int quantity = 1)
        {
            var existingItem = _items.FirstOrDefault(i => i.Product.Id == product.Id);
            
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _items.Add(new CartItem { Product = product, Quantity = quantity });
            }

            NotifyCartChanged();
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var item = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    _items.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                NotifyCartChanged();
            }
        }

        public void RemoveItem(int productId)
        {
            var item = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (item != null)
            {
                _items.Remove(item);
                NotifyCartChanged();
            }
        }

        public void ClearCart()
        {
            _items.Clear();
            NotifyCartChanged();
        }

        public CreateOrderDto CreateOrderDto(int customerId)
        {
            return new CreateOrderDto
            {
                CustomerId = customerId,
                TotalAmount = TotalAmount,
                OrderItems = _items.Select(i => new CreateOrderItemDto
                {
                    ProductId = i.Product.Id,
                    Quantity = i.Quantity,
                    UnitPrice = i.Product.BasePrice,
                    TotalPrice = i.TotalPrice
                }).ToList()
            };
        }
    }
}