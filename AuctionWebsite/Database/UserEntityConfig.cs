using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionWebsite.Database;

public class UserEntityConfig : IEntityTypeConfiguration<UserEntity>
{
	public void Configure(EntityTypeBuilder<UserEntity> builder)
	{
		builder.HasKey(e => e.Id);
		builder.Property(e => e.Id)
			.ValueGeneratedOnAdd()
			.UseIdentityColumn();

		builder.Property(e => e.Username)
			.HasMaxLength(20)
			.IsRequired();

		builder.HasIndex(e => e.Username)
			.IsUnique();

		builder
			.Property(e => e.Hash)
			.HasMaxLength(70)
			.IsRequired();

		builder.Property(e => e.Salt)
			.HasMaxLength(40)
			.IsRequired();

		builder.Property(e => e.Name)
			.HasMaxLength(60)
			.IsRequired();

		builder.Property(e => e.Email)
			.HasMaxLength(100)
			.IsRequired();

		builder.Property(e => e.PhoneNumber)
			.HasMaxLength(9)
			.IsRequired();

		builder
			.HasMany<AuctionEntity>(e => e.Auctions)
			.WithOne(e => e.User)
			.HasForeignKey(e => e.UserId)
			.OnDelete(DeleteBehavior.Restrict)
			.IsRequired();

		builder
			.HasMany<AuctionEntity>(e => e.WonAuctions)
			.WithOne(e => e.Winner)
			.HasForeignKey(e => e.WinnerId)
			.OnDelete(DeleteBehavior.Restrict)
			.IsRequired(false);

		builder
			.HasMany<BidEntity>(e => e.Bids)
			.WithOne(e => e.User)
			.HasForeignKey(e => e.UserId)
			.OnDelete(DeleteBehavior.Restrict)
			.IsRequired();
	}
}