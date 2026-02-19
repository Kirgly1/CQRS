namespace FastFood.CQRS.Models;

public class OrderAggregate {
    public string Id { get; set; }
    public List<string> Dishes { get; set; } = new();
    public string Status { get; set; } = "Новый";
    
    public void AddDish(string dish) {
        Dishes.Add(dish);
    }
}