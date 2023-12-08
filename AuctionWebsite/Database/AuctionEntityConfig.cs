using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionWebsite.Database
{
	public class AuctionEntityConfig : IEntityTypeConfiguration<AuctionEntity>
	{
		public void Configure(EntityTypeBuilder<AuctionEntity> builder)
		{
			builder.HasKey(x => x.Id);

			builder.Property(x => x.Id).ValueGeneratedOnAdd().UseIdentityColumn();

			builder.Property(x => x.Title).IsRequired();

			builder.Property(x => x.Category).IsRequired();

			builder.Property(x => x.Description).IsRequired();

			builder.Property(x => x.EndTime).IsRequired();

			builder.Property(x => x.ReservePrice).IsRequired().HasPrecision(18, 2);

		}
	}
}
