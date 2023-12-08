using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionWebsite.Database;

public class ImageEntityConfig : IEntityTypeConfiguration<ImageEntity>
{
	public void Configure(EntityTypeBuilder<ImageEntity> builder)
	{
		builder.HasKey(e => e.Id);

		builder.Property(e => e.Id).ValueGeneratedOnAdd().UseIdentityColumn();

		builder
			.HasOne<UserEntity>(e => e.User)
			.WithMany(e => e.Images)
			.HasForeignKey(e => e.UserId)
			.IsRequired();

		builder
			.HasOne<AuctionEntity>(e => e.Auction)
			.WithMany(e => e.Images)
			.HasForeignKey(e => e.AuctionId)
			.IsRequired();
	}
}
