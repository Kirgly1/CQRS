using FastFood.CQRS.Commands;
using FastFood.CQRS.Queries;

var queryService = new OrderQueryService();
var commandHandler = new OrderCommandHandler(queryService);

Console.WriteLine("Ресторан ");

while (true) {
    Console.WriteLine("\nМеню: 1. Создать | 2. Добавить блюдо | 3. Показать отчет | 4. Удалить заказ | 0. Выход");
    var choice = Console.ReadLine();

    if (choice == "1") {
        Console.Write("Введите ID заказа (например, С1): ");
        var id = Console.ReadLine();
        commandHandler.HandleCreate(id);
        Console.WriteLine("Команда 'Создать' отправлена.");
    } 
    else if (choice == "2") {
        Console.Write("ID заказа: ");
        var id = Console.ReadLine();
        Console.Write("Название блюда: ");
        var dish = Console.ReadLine();
        commandHandler.HandleAddDish(id, dish);
        Console.WriteLine("Команда 'Добавить блюдо' отправлена.");
    } 
    else if (choice == "3") {
        Console.WriteLine("\n[ЗАПРОС] Данные из модели чтения:");
        foreach (var order in queryService.GetAllOrders()) {
            Console.WriteLine($"- Заказ {order.OrderId}: {order.SummaryText} (Статус: {order.Status})");
        }
    } else if (choice == "4") {
        Console.Write("Введите ID заказа для удаления: ");
        var id = Console.ReadLine();
        commandHandler.HandleDelete(id);
    }
    else if (choice == "0") break;
}