using FastFood.CQRS.Models;

namespace FastFood.CQRS.Queries;

public class OrderQueryService {
    private readonly List<OrderReadDto> _cache = new();
    
    public void Sync(OrderReadDto dto) {
        var existing = _cache.FirstOrDefault(x => x.OrderId == dto.OrderId);
        if (existing != null) _cache.Remove(existing);
        _cache.Add(dto);
    }
    public void RemoveFromReadModel(string id) {
        var existing = _cache.FirstOrDefault(x => x.OrderId == id);
        if (existing != null) {
            _cache.Remove(existing);
        }
    }
    public OrderReadDto GetOrderDetails(string id) => _cache.FirstOrDefault(x => x.OrderId == id);
    public IEnumerable<OrderReadDto> GetAllOrders() => _cache;
}