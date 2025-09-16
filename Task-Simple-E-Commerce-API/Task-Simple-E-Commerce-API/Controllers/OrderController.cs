

using Microsoft.EntityFrameworkCore;


namespace Task_Simple_E_Commerce_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
      
        public OrderController(IOrderService orderService, UserManager<User> userManager)
        {
            _orderService = orderService;
           
        }

        private string GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? throw new Exception("User not authenticated");
            return userIdClaim;


        }

        [HttpGet("GetOrdersByUser")]
        public async Task<ActionResult<List<OrderResponseDto>>> GetUserOrders()
        {
            try
            {
                var userId = GetUserId();
                var orders = await _orderService.GetUserOrdersAsync(userId);
                if (orders is null)
                    return BadRequest("This User don't have any orders");

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetOrderBy{id}")]
        public async Task<ActionResult<OrderResponseDto>> GetOrder(int id)
        {
            try
            {
                var userId = GetUserId();
                var order = await _orderService.GetOrderByIdAsync(id, userId);
                return Ok(order);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("CreateOrder")]
        public async Task<ActionResult<OrderResponseDto>> CreateOrder(CreateOrderDto orderDto)
        {
            try
            {
                var userId = GetUserId();
                var order = await _orderService.CreateOrderAsync(userId, orderDto);
               return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
            //    return Ok(order);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<OrderResponseDto>> UpdateOrderStatus(int id, [FromBody] string status)
        {
            try
            {
                var userId = GetUserId();
                var order = await _orderService.UpdateOrderStatusAsync(id, userId, status);
                return Ok(order);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}