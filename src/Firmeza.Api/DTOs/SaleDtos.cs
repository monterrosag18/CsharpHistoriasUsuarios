using System.ComponentModel.DataAnnotations;

namespace Firmeza.Api.DTOs;

public record SaleDetailDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public record SaleDto(int Id, string Number, DateTime Date, int CustomerId, string CustomerName, decimal Subtotal, decimal Tax, decimal Total, string? ReceiptPath, List<SaleDetailDto> Details);

public record SaleCreateDto([Required] int CustomerId, [Required] List<SaleItemCreateDto> Items);

public record SaleItemCreateDto([Range(1, int.MaxValue)] int ProductId, [Range(1, 9999)] int Quantity);
