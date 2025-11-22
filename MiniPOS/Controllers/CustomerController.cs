using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniPOS.Entities; 
using MiniPOS.Models;    
using MiniPOS.Services; 
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;


[Route("api/customers")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly IMiniPOSRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(IMiniPOSRepository miniPOSRepository, IMapper mapper, ILogger<CustomersController> logger)
    {
        // Sử dụng toán tử null-coalescing để kiểm tra null (Mặc dù DI thường đảm bảo điều này)
        _repository = miniPOSRepository ?? throw new ArgumentNullException(nameof(miniPOSRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // =========================================== 
    // 1. GET (Lấy tất cả) - GET /api/customers
    // ===========================================
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomers(string? FullName, string? searchQuery, int pageNumber = 1 , int pageSize = 10)
    {
        _logger.LogInformation("Fetching all customers from repository.");
        var (customerEntities, paginationMetadata) = await _repository.GetCustomersAsync(
        FullName, searchQuery, pageNumber, pageSize);

        var customerDtos = _mapper.Map<IEnumerable<CustomerDto>>(customerEntities);
         
        var response = new PaginatedResponse<CustomerDto>(customerDtos, paginationMetadata);

        return Ok(response); 
       
    }

    // ===========================================
    // 2. GET (Lấy theo ID) - GET /api/customers/{customerid}
    // ===========================================
    [HttpGet("{customerid}", Name = "GetCustomer")]
    public async Task<IActionResult> GetCustomer(int customerid)
    {
        var customerEntity = await _repository.GetCustomerAsync(customerid);

        if (customerEntity == null)
        {
            _logger.LogWarning($"Customer ID {customerid} requested but not found.");
            return NotFound();
        }

        
        return Ok(_mapper.Map<CustomerDto>(customerEntity));
    }

    // ===========================================
    // 3. POST (Tạo mới) - POST /api/customers
    // ===========================================
    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer([FromBody] CustomerForCreation customerRequest)
    {
        // 1. Ánh xạ DTO -> Entity
        var newCustomerEntity = _mapper.Map<Customer>(customerRequest);

        // 2. Thêm Entity vào Repository (chưa lưu)
        _repository.AddCustomer(newCustomerEntity);

        // 3. Lưu thay đổi và xử lý lỗi
        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError("Failed to save changes when creating a new customer.");
            return StatusCode(500, "A problem occurred while saving the customer.");
        }

        // 4. Ánh xạ Entity -> DTO trả về (Entity giờ đã có ID)
        var newCustomerDto = _mapper.Map<CustomerDto>(newCustomerEntity);
        _logger.LogInformation($"Customer ID {newCustomerDto.CustomerId} created successfully.");

        // Trả về 201 Created
        return CreatedAtRoute(
            "GetCustomer",
            new { customerId = newCustomerDto.CustomerId }, // Tham số route phải là customerId
            newCustomerDto);
    }

    // ===========================================
    // 4. PUT (Cập nhật toàn bộ) - PUT /api/customers/{customerid}
    // ===========================================
    [HttpPut("{customerid}")]
    public async Task<ActionResult> UpdateCustomer(int customerid, [FromBody] CustomerForUpdate customerRequest)
    {
        // 1. Tìm Entity gốc từ DB
        var customerEntity = await _repository.GetCustomerAsync(customerid);
        if (customerEntity == null)
        {
            return NotFound();
        }

        // 2. Ánh xạ DTO -> Entity (AutoMapper cập nhật các thuộc tính của customerEntity)
        _mapper.Map(customerRequest, customerEntity);

        // 3. Lưu thay đổi
        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when updating Customer ID {customerid}.");
            return StatusCode(500, "A problem occurred while updating the customer.");
        }

        _logger.LogInformation($"Customer ID {customerid} updated successfully.");
        return NoContent(); // 204 No Content
    }

    // ===========================================
    // 5. DELETE (Xóa) - DELETE /api/customers/{customerid}
    // ===========================================
    [HttpDelete("{customerid}")]
    public async Task<ActionResult> DeleteCustomer(int customerid)
    {
        var customerToDelete = await _repository.GetCustomerAsync(customerid);

        if (customerToDelete == null)
        {
            _logger.LogInformation($"Attempted to delete non-existent Customer ID {customerid}.");
            return NoContent(); // Trả về 204 theo chuẩn REST
        }

        _repository.DeleteCustomer(customerToDelete);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when deleting Customer ID {customerid}.");
            // Cần xử lý DbUpdateException nếu có ràng buộc khóa ngoại
            return StatusCode(500, "A problem occurred while deleting the customer.");
        }

        _logger.LogInformation($"Customer ID {customerid} deleted successfully.");
        return NoContent();
    }
}