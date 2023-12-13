namespace AuctionWebsite.Database;

public static class Categories
{
    public static readonly Dictionary<int, string> All = new()
    {
        { 1, "Cars" },
        { 2, "Furniture" },
        { 3, "Equipment for cars" },
        { 4, "Boats and motorbikes" },
        { 5, "Clothing" },
        { 6, "Accessories" },
        { 7, "Mobile phones" }
    };
}