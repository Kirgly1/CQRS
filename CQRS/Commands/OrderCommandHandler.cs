using FastFood.CQRS.Models;
using FastFood.CQRS.Queries;

namespace FastFood.CQRS.Commands;

public class OrderCommandHandler {
    private readonly Dictionary<string, OrderAggregate> _database = new();
    private readonly OrderQueryService _queryService;

    public OrderCommandHandler(OrderQueryService queryService) {
        _queryService = queryService;
    }

    // Создать 
    public void HandleCreate(string id) {
        var order = new OrderAggregate { Id = id };
        _database[id] = order;
        UpdateReadModel(order); // Синхронизируем с "витриной"
    }

    // Добавить
    public void HandleAddDish(string id, string dish) {
        if (_database.ContainsKey(id)) {
            _database[id].AddDish(dish);
            UpdateReadModel(_database[id]);
        }
    }
    
    // Обновить
    private void UpdateReadModel(OrderAggregate order) {
        _queryService.Sync(new OrderReadDto {
            OrderId = order.Id,
            SummaryText = string.Join(", ", order.Dishes),
            Status = order.Status
        });
    }
    // Удалить
    public void HandleDelete(string id) {
        if (_database.ContainsKey(id)) {
            _database.Remove(id);
            _queryService.RemoveFromReadModel(id);
        
            Console.WriteLine($"[COMMAND] Заказ {id} полностью удален из системы.");
        } else {
            Console.WriteLine($"[ОШИБКА] Заказ {id} не найден.");
        }
    }
}

