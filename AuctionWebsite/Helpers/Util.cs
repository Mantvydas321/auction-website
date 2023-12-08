namespace AuctionWebsite.Helpers;

public static class Util
{
	public static long ToJsTimestamp(DateTime time)
	{
		return (long)time.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local)).TotalMilliseconds;
	}

	public static string AppendActive(string classes, bool active)
	{
		if (active)
		{
			return classes + " active";
		}
		return classes;
	}
}
