namespace AuctionWebsite.Helpers;

public class IndexedEntry<T>
{
	public required T Value { get; set; }
	public required int Index { get; set; }

	public static List<IndexedEntry<T>> IndexList<T>(List<T> elements)
	{
		var list = new List<IndexedEntry<T>>();
		for (int i = 0; i < elements.Count; i++)
		{
			var entry = new IndexedEntry<T>()
			{
				Index = i,
				Value = elements[i]
			};
			list.Add(entry);
		}
		return list;
	}
}
