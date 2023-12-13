using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionWebsite.Database
{
	public class BidEntityConfig : IEntityTypeConfiguration<BidEntity>
	{
		public void Configure(EntityTypeBuilder<BidEntity> builder)
		{
			builder.HasKey(x => x.Id);

			builder.Property(x => x.Id)
				.ValueGeneratedOnAdd()
				.UseIdentityColumn();

			builder.Property(x => x.Amount).IsRequired().HasPrecision(18, 2);

			builder
				.HasOne<AuctionEntity>(e => e.Auction)
				.WithMany(e => e.Bids)
				.HasForeignKey(e => e.AuctionId)
				.IsRequired();
			builder
				.HasOne<UserEntity>(e => e.User)
				.WithMany(e => e.Bids)
				.HasForeignKey(e => e.UserId)
				.IsRequired();

		}
	}
}
