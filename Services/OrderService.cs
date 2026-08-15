using CicekSepeti.DTOs.Order;
using CicekSepeti.Helpers;
using CicekSepeti.Interfaces.Repositories;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;

namespace CicekSepeti.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly ICartService _cartService;

        public OrderService(IOrderRepository repository, ICartService cartService)
        {
            _repository = repository;
            _cartService = cartService;
        }

        public async Task<List<OrderListDto>> GetAllAsync()
        {
            var orders = await _repository.GetAllAsync();
            return orders.Select(MapToListDto).ToList();
        }

        public async Task<List<OrderListDto>> GetByUserAsync(string userId)
        {
            var orders = await _repository.GetByUserAsync(userId);
            return orders.Select(MapToListDto).ToList();
        }

        // Order -> OrderListDto donusumu (ortak)
        private static OrderListDto MapToListDto(Models.Order o) => new()
        {
            Id = o.Id,
            CustomerName = o.CustomerName,
            CustomerPhone = o.CustomerPhone,
            UserEmail = o.User?.Email,
            OrderDate = o.OrderDate,
            TotalPrice = o.TotalPrice,
            Status = o.Status,
            StatusText = o.Status.GetDisplayName(),
            ItemCount = o.OrderItems.Count,
            Items = o.OrderItems.Select(oi => new OrderItemDto
            {
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name ?? "(silinmis urun)",
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        };

        public async Task<OrderDetailDto?> GetByIdAsync(int id)
        {
            var o = await _repository.GetByIdAsync(id);
            if (o == null) return null;

            return new OrderDetailDto
            {
                Id = o.Id,
                UserId = o.UserId,
                CustomerName = o.CustomerName,
                CustomerPhone = o.CustomerPhone,
                ShippingAddress = o.ShippingAddress,
                UserEmail = o.User?.Email,
                OrderDate = o.OrderDate,
                TotalPrice = o.TotalPrice,
                Status = o.Status,
                StatusText = o.Status.GetDisplayName(),
                Items = o.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name ?? "(silinmis urun)",
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            };
        }

        public async Task<(bool Success, int? OrderId, string? ErrorMessage)> CreateAsync(OrderCreateDto dto, string? userId)
        {
            var cart = dto.CartItems;
            if (cart == null || cart.Count == 0)
                return (false, null, "Sepet bos.");

            var quantities = cart
                .GroupBy(i => i.ProductId)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

            if (quantities.Any(i => i.Value <= 0))
                return (false, null, "Sepette gecersiz adet var.");

            var products = await _repository.GetProductsForOrderAsync(quantities.Keys);
            if (products.Count != quantities.Count)
                return (false, null, "Sepette gecersiz urun var.");

            foreach (var product in products)
            {
                if (!product.IsActive)
                    return (false, null, $"{product.Name} aktif degil.");

                if (product.Stock < quantities[product.Id])
                    return (false, null, $"{product.Name} icin yeterli stok yok.");
            }

            var cartView = await _cartService.BuildCartViewModelAsync();
            if (!cartView.Items.Any())
                return (false, null, "Sepet bos.");

            var productMap = products.ToDictionary(p => p.Id);
            var order = new Order
            {
                CustomerName = dto.CustomerName.Trim(),
                CustomerPhone = dto.CustomerPhone.Trim(),
                ShippingAddress = dto.ShippingAddress.Trim(),
                OrderDate = DateTime.Now,
                TotalPrice = cartView.Total,
                Status = OrderStatus.Beklemede,
                UserId = string.IsNullOrWhiteSpace(userId) ? null : userId
            };

            foreach (var item in cartView.Items)
            {
                if (!productMap.TryGetValue(item.ProductId, out var product))
                    return (false, null, "Sepette gecersiz urun var.");

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            try
            {
                await _repository.AddWithStockUpdateAsync(order, quantities);
            }
            catch (InvalidOperationException ex)
            {
                return (false, null, ex.Message);
            }

            return (true, order.Id, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateStatusAsync(OrderStatusUpdateDto dto)
        {
            var order = await _repository.GetByIdAsync(dto.Id);
            if (order == null)
                return (false, "Siparis bulunamadi.");

            order.Status = dto.Status;
            await _repository.UpdateAsync(order);
            return (true, null);
        }
    }
}
