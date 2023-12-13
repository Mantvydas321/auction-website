using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionWebsite.Database;

public class CategoryEntityConfig : IEntityTypeConfiguration<CategoryEntity>
{
	public void Configure(EntityTypeBuilder<CategoryEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.Id)
			.ValueGeneratedOnAdd()
			.UseIdentityColumn();

		builder.Property(x => x.Name)
			.HasMaxLength(100)
			.IsRequired();

		builder
			.HasMany<AuctionEntity>(e => e.Auctions)
			.WithOne(e => e.Category)
			.HasForeignKey(e => e.CategoryId)
			.OnDelete(DeleteBehavior.Restrict)
			.IsRequired();
	}
}
