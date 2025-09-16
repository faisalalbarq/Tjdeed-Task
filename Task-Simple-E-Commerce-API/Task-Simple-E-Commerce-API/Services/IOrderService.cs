

namespace Task_Simple_E_Commerce_API.Services
{
    public interface IOrderService
    {
        Task<List<OrderResponseDto>> GetUserOrdersAsync(string userId);
        Task<OrderResponseDto> GetOrderByIdAsync(int orderId, string userId);
        Task<OrderResponseDto> CreateOrderAsync(string userId, CreateOrderDto orderDto);
        Task<OrderResponseDto> UpdateOrderStatusAsync(int orderId, string userId, string status);
    }
}