using AutoMapper;
using MiniPOS.Entities;
using MiniPOS.Models;
using MiniPOS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniPOS.Entities;
using MiniPOS.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/products")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IMiniPOSRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IMiniPOSRepository demoLoadingDataRepository, IMapper mapper, ILogger<ProductsController> logger)
    {
        _repository = demoLoadingDataRepository ?? throw new ArgumentNullException(nameof(demoLoadingDataRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    //// ===========================================
    // 1. GET (Lấy tất cả) - GET /api/products - sử dụng Eager Loading
    // ===========================================
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
    {
        var productEntities = await _repository.GetProductsAsync();
        // Ánh xạ Entity -> DTO
        return Ok(_mapper.Map<IEnumerable<ProductDto>>(productEntities));
    }
    // ===========================================
     //1.1 GET(Lấy tất cả) - GET /api/products - sử dụng Explicit Loading
     //===========================================
    [HttpGet("{productid}/explicit-load")]
    public async Task<IActionResult> DemoExplicitLoading(int productid)
    {
        // 1. Chỉ gọi phương thức trong Repository
        // Repository sẽ thực hiện 2 truy vấn và in log ra Console
        var productEntities = await _repository.LoadItemExplicitlyAsync(productid);

        // 2. Trả về kết quả (vì mục tiêu là in ra Console để demo)
        return Ok(_mapper.Map<IEnumerable<ProductDto>>(productEntities));
    }

    // 1.2 GET (Lấy tất cả) - GET /api/products - sử dụng lazy Loading
    // ===========================================
    //[HttpGet("{productid}/lazy-load")]
    //public async Task<IActionResult> DemoLazyLoading(int productid)
    //{
    //    // 1. Chỉ gọi phương thức trong Repository
    //    // Repository sẽ thực hiện 2 truy vấn và in log ra Console
    //    var productEntities = await _repository.LoadItemLazilyAsync(productid);

    //    // 2. Trả về kết quả (vì mục tiêu là in ra Console để demo)
    //    return Ok(_mapper.Map<IEnumerable<ProductDto>>(productEntities));
    //}

    // ===========================================
    // 2. GET (Lấy theo ID) - GET /api/products/{productid}
    // ===========================================
    [HttpGet("{productid}", Name = "GetProduct")]
    public async Task<IActionResult> GetProduct(int productid)
    {
        var productEntity = await _repository.GetProductAsync(productid);

        if (productEntity == null)
        {
            _logger.LogWarning($"Product ID {productid} requested but not found.");
            return NotFound();
        }

        return Ok(_mapper.Map<ProductDto>(productEntity));
    }

    // ===========================================
    // 3. POST (Tạo mới) - POST /api/products
    // ===========================================
    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] ProductForCreation productRequest)
    {
        // 1. Ánh xạ DTO -> Entity
        var newProductEntity = _mapper.Map<Product>(productRequest);

        // 2. Thêm Entity vào Repository
        _repository.AddProduct(newProductEntity);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError("Failed to save changes when creating a new product.");
            return StatusCode(500, "A problem occurred while saving the product.");
        }

        // 3. Ánh xạ Entity -> DTO trả về (ID đã được gán)
        var newProductDto = _mapper.Map<ProductDto>(newProductEntity);
        _logger.LogInformation($"Product ID {newProductDto.ProductId} created successfully.");

        // Trả về 201 Created
        return CreatedAtRoute(
            "GetProduct",
            new { productid = newProductDto.ProductId },
            newProductDto);
    }

    // ===========================================
    // 4. PUT (Cập nhật toàn bộ) - PUT /api/products/{productid}
    // ===========================================
    [HttpPut("{productid}")]
    public async Task<ActionResult> UpdateProduct(int productid, [FromBody] ProductForUpdate productRequest)
    {
        // 1. Tìm Entity gốc từ DB
        var productEntity = await _repository.GetProductAsync(productid);
        if (productEntity == null)
        {
            _logger.LogWarning($"Attempted PUT update on non-existent Product ID {productid}.");
            return NotFound();
        }

        // 2. Ánh xạ DTO -> Entity (AutoMapper tự động sao chép thuộc tính)
        _mapper.Map(productRequest, productEntity);

        // 3. Lưu thay đổi
        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when updating Product ID {productid}.");
            return StatusCode(500, "A problem occurred while updating the product.");
        }

        _logger.LogInformation($"Product ID {productid} updated successfully.");
        return NoContent(); // 204 No Content
    }

    // ===========================================
    // 5. DELETE (Xóa) - DELETE /api/products/{productid}
    // ===========================================
    [HttpDelete("{productid}")]
    public async Task<ActionResult> DeleteProduct(int productid)
    {
        var productToDelete = await _repository.GetProductAsync(productid);

        if (productToDelete == null)
        {
            _logger.LogInformation($"Attempted to delete non-existent Product ID {productid}.");
            return NoContent(); // Trả về 204 theo chuẩn REST
        }

        _repository.DeleteProduct(productToDelete);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when deleting Product ID {productid}.");
            return StatusCode(500, "A problem occurred while deleting the product.");
        }

        _logger.LogInformation($"Product ID {productid} deleted successfully.");
        return NoContent(); // 204 No Content
    }
    // PHẦN 2: QUẢN LÝ ITEM (LỒNG NHAU) - /api/products/{productid}/items
    // ===========================================

    // GET /api/products/{productid}/items
    [HttpGet("{productid}/items")]
    public async Task<ActionResult<IEnumerable<ItemDto>>> GetItemsForProduct(int productid)
    {
        if (!await _repository.ProductExistsAsync(productid))
        {
            return NotFound("Product not found.");
        }

        var itemEntities = await _repository.GetItemsAsync(productid);

        return Ok(_mapper.Map<IEnumerable<ItemDto>>(itemEntities));
    }

    // GET /api/products/{productid}/items/{itemId}
    [HttpGet("{productid}/items/{itemId}", Name = "GetItem")] // Đặt tên route cho CreatedAtRoute ở POST Item
    public async Task<ActionResult<ItemDto>> GetItem(int productid, int itemId)
    {
        var itemEntity = await _repository.GetItemAsync(productid, itemId);

        if (itemEntity == null)
        {
            _logger.LogWarning($"Item ID {itemId} not found in Product ID {productid}.");
            return NotFound("Item not found in this product.");
        }

        return Ok(_mapper.Map<ItemDto>(itemEntity));
    }

    // POST /api/products/{productid}/items
    [HttpPost("{productid}/items")]
    public async Task<ActionResult<ItemDto>> CreateItem(
        int productid,
        [FromBody] ItemForCreation itemRequest)
    {
        if (!await _repository.ProductExistsAsync(productid))
        {
            return NotFound("Product not found.");
        }

        // Manually create Item entity to avoid relying on DTO fields that may not match entity
        var newItemEntity = new Item
        {
            ProductId = productid,
            UnitPrice = itemRequest.UnitPrice
            // If your Item entity has a quantity property, set it here from itemRequest.OrderQuantity
        };

        _repository.AddItemForProduct(productid, newItemEntity);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when creating item for Product ID {productid}.");
            return StatusCode(500, "Failed to save item creation.");
        }

        var newItemDto = _mapper.Map<ItemDto>(newItemEntity);
        _logger.LogInformation($"Item ID {newItemDto.ItemId} created for Product ID {productid}.");

        return CreatedAtRoute(
            "GetItem",
            new { productid = productid, itemId = newItemDto.ItemId },
            newItemDto);
    }

    // PUT /api/products/{productid}/items/{itemId}
    [HttpPut("{productid}/items/{itemId}")]
    public async Task<ActionResult> UpdateItem(
        int productid,
        int itemId,
        [FromBody] ItemForUpdate itemUpdate)
    {
        var itemEntity = await _repository.GetItemAsync(productid, itemId);

        if (itemEntity == null)
        {
            return NotFound("Item not found in this product.");
        }

        // Update only the properties that exist on the Item entity
        itemEntity.UnitPrice = itemUpdate.UnitPrice;
        // If your Item entity has a quantity field, update it here from itemUpdate.Quantity

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when updating Item ID {itemId} in Product ID {productid}.");
            return StatusCode(500, "A problem occurred while updating the item.");
        }

        _logger.LogInformation($"Item ID {itemId} updated successfully in Product {productid}.");
        return NoContent();
    }

    // DELETE /api/products/{productid}/items/{itemId}
    [HttpDelete("{productid}/items/{itemId}")]
    public async Task<ActionResult> DeleteItem(int productid, int itemId)
    {
        var itemToDelete = await _repository.GetItemAsync(productid, itemId);

        if (itemToDelete == null)
        {
            return NoContent();
        }

        _repository.DeleteItem(itemToDelete);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when deleting Item ID {itemId} from Product ID {productid}.");
            return StatusCode(500, "A problem occurred while deleting the item.");
        }

        _logger.LogInformation($"Item ID {itemId} deleted successfully from Product ID {productid}.");
        return NoContent();
    }
}