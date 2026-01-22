
namespace Mission03Assignment
{
    // Represents a single food item in the food bank inventory
    public class FoodItem
    {
        // Basic properties required by the assignment
        public string Name { get; }
        public string Category { get; }
        public int Quantity { get; }
        public DateTime ExpirationDate { get; }

        // Constructor sets all values when the item is created (required)
        public FoodItem(string name, string category, int quantity, DateTime expirationDate)
        {
            Name = name;
            Category = category;
            Quantity = quantity;
            ExpirationDate = expirationDate;
        }
    }
}