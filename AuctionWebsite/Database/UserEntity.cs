using System.Security.Cryptography;
using System.Text;

namespace AuctionWebsite.Database;

public class UserEntity
{
	public int? Id { get; set; }
	public string Username {	get; set; }
	public string Hash { get; set; }
	public string Salt { get; set; }
	public string Name { get; set; }
	public string Email { get; set; }
	public string PhoneNumber { get; set; }
	public List<AuctionEntity> WonAuctions { get; set; } = new List<AuctionEntity>();
	public List<AuctionEntity> Auctions { get; set; } = new List<AuctionEntity>();
	public List<BidEntity> Bids { get; set; } = new List<BidEntity>();
	public List<ImageEntity> Images { get; set; } = new List<ImageEntity>();

	public UserEntity()
	{
	}

	public UserEntity(string username, string password, string pepper, string name, string email, string phoneNumber)
	{
		Salt = GenerateSalt();
		Hash = Convert.ToHexString(HashPassword(password, Salt, pepper));
		Username = username;
		Name = name;
		Email = email;
		PhoneNumber = phoneNumber;
	}

	public bool ComparePassword(string password, string pepper)
	{
		byte[] hashBytes = Convert.FromHexString(Hash!);
		byte[] tempHash = HashPassword(password, Salt!, pepper);
		return CryptographicOperations.FixedTimeEquals(hashBytes.AsSpan(), tempHash.AsSpan());
	}

	private static string GenerateSalt()
	{
		byte[] bytes = new byte[16];
		RandomNumberGenerator.Fill(bytes.AsSpan());
		return Convert.ToBase64String(bytes);
	}

	private static byte[] HashPassword(string password, string salt, string pepper)
	{
		using SHA256 digest = SHA256.Create();

		byte[] pepperBytes = Encoding.UTF8.GetBytes(pepper);
		digest.TransformBlock(pepperBytes, 0, pepperBytes.Length, null, 0);

		byte[] saltBytes = Encoding.UTF8.GetBytes(salt);
		digest.TransformBlock(saltBytes, 0, saltBytes.Length, null, 0);

		byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
		digest.TransformFinalBlock(passwordBytes, 0, passwordBytes.Length);

		return digest.Hash!;
	}
}
