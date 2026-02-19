namespace FastFood.CQRS.Models;

public class OrderReadDto {
    public string OrderId { get; set; }
    public string SummaryText { get; set; }
    public string Status { get; set; }
}