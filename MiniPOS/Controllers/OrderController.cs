using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MiniPOS.Entities;
using MiniPOS.Models; // Giả định DTOs nằm ở đây
using MiniPOS.Services;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/orders")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly IMiniPOSRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IMiniPOSRepository repository, IMapper mapper, ILogger<OrdersController> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // ===========================================
    // PHẦN 1: QUẢN LÝ ORDER CHÍNH (GET/POST/DELETE)
    // ===========================================

    // GET /api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
    {
        var orderEntities = await _repository.GetOrdersAsync();
        return Ok(_mapper.Map<IEnumerable<OrderDto>>(orderEntities));
    }

    // GET /api/orders/{orderid}
    [HttpGet("{orderid}", Name = "GetOrder")]
    public async Task<IActionResult> GetOrder(int orderid, bool includeItems = false)
    {
        var orderEntity = await _repository.GetOrderAsync(orderid, includeItems);

        if (orderEntity == null)
        {
            _logger.LogWarning($"Order ID {orderid} not found.");
            return NotFound();
        }

        return Ok(_mapper.Map<OrderDto>(orderEntity));
    }

    // POST /api/orders
    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] OrderForCreation orderRequest)
    {
        // 1. Ánh xạ DTO -> Entity (AutoMapper xử lý cả Items lồng nhau)
        var newOrderEntity = _mapper.Map<Order>(orderRequest);
        _repository.CreateOrderAndManageStockAsync(newOrderEntity);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError("Failed to save changes when creating a new order.");
            return StatusCode(500, "A problem occurred while saving the order.");
        }

        // 2. Ánh xạ Entity -> DTO trả về (ID đã được gán sau SaveChangesAsync)
        var newOrderDto = _mapper.Map<OrderDto>(newOrderEntity);
        _logger.LogInformation($"Order ID {newOrderDto.OrderId} created successfully.");

        return CreatedAtRoute(
            "GetOrder",
            new { orderid = newOrderDto.OrderId },
            newOrderDto);
    }

    // DELETE /api/orders/{orderid}
    [HttpDelete("{orderid}")]
    public async Task<ActionResult> DeleteOrder(int orderid)
    {
        var orderToDelete = await _repository.GetOrderAsync(orderid);

        if (orderToDelete == null)
        {
            _logger.LogInformation($"Attempted to delete non-existent Order ID {orderid}.");
            return NoContent();
        }

        _repository.DeleteOrder(orderToDelete);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when deleting Order ID {orderid}.");
            return StatusCode(500, "A problem occurred while deleting the order.");
        }

        _logger.LogInformation($"Order ID {orderid} deleted successfully.");
        return NoContent();
    }
    
}