using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MiniPOS.Entities;
using MiniPOS.Models; 
using MiniPOS.Services;
using Microsoft.Extensions.Logging;
using System.Linq; 

[Route("api/bills")]
[ApiController]
public class BillsController : ControllerBase
{
    private readonly IMiniPOSRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<BillsController> _logger;

    public BillsController(IMiniPOSRepository miniPOSRepository, IMapper mapper, ILogger<BillsController> logger)
    {
        _repository = miniPOSRepository ?? throw new ArgumentNullException(nameof(miniPOSRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // ===========================================
    // PHẦN 1: QUẢN LÝ BILL CHÍNH (CRUD)
    // ===========================================

    // GET /api/bills
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BillDto>>> GetBills()
    {
        var billEntities = await _repository.GetBillsAsync();
        return Ok(_mapper.Map<IEnumerable<BillDto>>(billEntities));
    }

    // GET /api/bills/{billid}
    [HttpGet("{billid}", Name = "GetBill")]
    public async Task<IActionResult> GetBill(int billid, bool includeInvoice = false)
    {
        var billEntity = await _repository.GetBillAsync(billid, includeInvoice);

        if (billEntity == null)
        {
            _logger.LogWarning($"Bill ID {billid} not found.");
            return NotFound();
        }

        return Ok(_mapper.Map<BillDto>(billEntity));
    }

    // POST /api/bills
    [HttpPost]
    public async Task<ActionResult<BillDto>> CreateBill([FromBody] BillForCreation billRequest)
    {
        var order = await _repository.GetOrderAsync(billRequest.OrderId);
        if (order == null)
        {
            _logger.LogWarning($"Attempted to create bill for non-existent Order ID {billRequest.OrderId}.");
            return NotFound($"Related Order ID {billRequest.OrderId} not found.");
        }

        var newBillEntity = _mapper.Map<Bill>(billRequest);
        _repository.AddBill(newBillEntity);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError("Failed to save changes when creating a new bill.");
            return StatusCode(500, "A problem occurred while saving the bill.");
        }

        var newBillDto = _mapper.Map<BillDto>(newBillEntity);
        _logger.LogInformation($"Bill ID {newBillDto.BillId} created successfully for Order ID {newBillEntity.OrderId}.");

        return CreatedAtRoute(
            "GetBill",
            new { billid = newBillDto.BillId },
            newBillDto);
    }

    // DELETE /api/bills/{billid}
    [HttpDelete("{billid}")]
    public async Task<ActionResult> DeleteBill(int billid)
    {
        var billToDelete = await _repository.GetBillAsync(billid);

        if (billToDelete == null)
        {
            return NoContent();
        }

        _repository.DeleteBill(billToDelete);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when deleting Bill ID {billid}.");
            return StatusCode(500, "A problem occurred while deleting the bill.");
        }

        _logger.LogInformation($"Bill ID {billid} deleted successfully.");
        return NoContent();
    }

    // ===========================================
    // PHẦN 2: QUẢN LÝ INVOICE (LỒNG NHAU) - /api/bills/{billid}/invoices
    // ===========================================


    // GET /api/bills/{billid}/invoices (Trả về Invoice đơn lẻ, vì Invoice thường là 1:1 với Bill)
    [HttpGet("{billid}/invoices")]
    public async Task<ActionResult<InvoiceDto>> GetInvoiceForBill(int billid)
    {
        var invoiceEntity = await _repository.GetInvoiceForBillAsync(billid);

        if (invoiceEntity == null)
        {
            return NotFound("Invoice is not found for this Bill.");
        }

        return Ok(_mapper.Map<InvoiceDto>(invoiceEntity));
    }


    // GET /api/bills/{billid}/invoices/{invoiceid}
    [HttpGet("{billid}/invoices/{invoiceid}", Name = "GetInvoice")]
    public async Task<ActionResult<InvoiceDto>> GetInvoice(int billid, int invoiceid)
    {
        // Ta dùng GetBillAsync(includeInvoice: true) để tải Invoice
        var billEntity = await _repository.GetBillAsync(billid, includeInvoice: true);

        if (billEntity == null) return NotFound("Bill is not found.");

        // Invoice Entity được tải vào Bill, giờ ta tìm trong Collection Invoice (số nhiều)
        var invoice = billEntity.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceid);

        if (invoice == null)
        {
            return NotFound("Invoice is not found.");
        }

        return Ok(_mapper.Map<InvoiceDto>(invoice));
    }


    // POST /api/bills/{billid}/invoices (Tạo/In Invoice - CÓ LOGIC TÍNH TOTAL)
    [HttpPost("{billid}/invoices")]
    public async Task<ActionResult<InvoiceDto>> CreateInvoice(
        int billid,
        [FromBody] InvoiceForCreation invoiceRequest)
    {
        _logger.LogInformation($"[Invoice] Starting creation for Bill ID: {billid}.");

        
        var billEntity = await _repository.GetBillAsync(billid);
        if (billEntity == null) return NotFound("Bill is not found");
        if (billEntity.OrderId <= 0) return StatusCode(500, "Bill must be linked to an Order.");

        var orderEntity = await _repository.GetOrderAsync(billEntity.OrderId, includeItems: true);
        if (orderEntity == null)
        {
            _logger.LogError($"Related Order ID {billEntity.OrderId} not found.");
            return StatusCode(500, "Related Order not found.");
        }

       
        decimal totalItemsAmount = orderEntity.Items.Sum(item => item.OrderQuantity * item.UnitPrice);
        decimal finalTotal = totalItemsAmount + totalItemsAmount*invoiceRequest.Tax;

        
        var newInvoiceEntity = _mapper.Map<Invoice>(invoiceRequest);
        newInvoiceEntity.Total = finalTotal;

        
        _repository.AddInvoiceForBill(billid, newInvoiceEntity);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes for Invoice creation for Bill ID {billid}.");
            return StatusCode(500, "Failed to create invoice.");
        }

        var newInvoiceDto = _mapper.Map<InvoiceDto>(newInvoiceEntity);

        return CreatedAtRoute(
            "GetInvoice",
            new { billid = billid, invoiceid = newInvoiceDto.InvoiceId },
            newInvoiceDto);
    }


    // PUT /api/bills/{billid}/invoices/{invoiceid} (Cập nhật Invoice)
    [HttpPut("{billid}/invoices/{invoiceid}")]
    public async Task<ActionResult> UpdateInvoice(int billid, int invoiceid,
        [FromBody] InvoiceForUpdate invoiceUpdate)
    {
        var billEntity = await _repository.GetBillAsync(billid, includeInvoice: true);
        if (billEntity == null) return NotFound("Bill is not found.");

        var invoiceEntity = billEntity.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceid);
        if (invoiceEntity == null) return NotFound("Invoice is not found.");

        // Ánh xạ DTO -> Entity (AutoMapper cập nhật các thuộc tính)
        _mapper.Map(invoiceUpdate, invoiceEntity);

        if (!await _repository.SaveChangesAsync())
        {
            _logger.LogError($"Failed to save changes when updating Invoice ID {invoiceid} in Bill ID {billid}.");
            return StatusCode(500, "A problem occurred while updating the invoice.");
        }

        _logger.LogInformation($"Invoice ID {invoiceid} updated successfully.");
        return NoContent();
    }


    // DELETE /api/bills/{billid}/invoices/{invoiceid} (Xóa Invoice)
    [HttpDelete("{billid}/invoices/{invoiceid}")]
    public async Task<ActionResult> DeleteInvoice(int billid, int invoiceid)
    {
        var billEntity = await _repository.GetBillAsync(billid, includeInvoice: true);
        if (billEntity == null) return NoContent();

        var invoiceToDelete = billEntity.Invoices.FirstOrDefault(i => i.InvoiceId == invoiceid);

        if (invoiceToDelete != null)
        {
            _repository.DeleteInvoice(invoiceToDelete);

            if (!await _repository.SaveChangesAsync())
            {
                _logger.LogError($"Failed to save changes when deleting Invoice ID {invoiceid} from Bill ID {billid}.");
                return StatusCode(500, "A problem occurred while deleting the invoice.");
            }
        }

        _logger.LogInformation($"Invoice ID {invoiceid} deleted successfully.");
        return NoContent();
    }
}