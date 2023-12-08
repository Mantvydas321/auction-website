using System.Reflection;

namespace AuctionWebsite.Database;
public static class Categories
{
	public readonly static Dictionary<int, string> All = new Dictionary<int, string>()
	{
		{1, "Cars"},
		{2, "Furniture"},
		{3, "Equipment for cars"},
		{4, "Boats and motorbikes"},
		{5, "Clothing"},
		{6, "Accessories"},
		{7, "Mobile phones"}
		
	};
}
