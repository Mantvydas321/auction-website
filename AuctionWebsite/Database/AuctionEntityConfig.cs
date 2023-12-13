using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionWebsite.Database;

public class AuctionEntityConfig : IEntityTypeConfiguration<AuctionEntity>
{
    public void Configure(EntityTypeBuilder<AuctionEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .UseIdentityColumn();

        builder.Property(x => x.Title)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Description)
            .IsRequired();

        builder.Property(x => x.EndTime)
            .IsRequired();

        builder.Property(x => x.ReservePrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder
            .HasOne<UserEntity>(e => e.User)
            .WithMany(e => e.Auctions)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasMany<BidEntity>(e => e.Bids)
            .WithOne(e => e.Auction)
            .HasForeignKey(e => e.AuctionId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder
            .HasOne<UserEntity>(e => e.Winner)
            .WithMany(e => e.WonAuctions)
            .HasForeignKey(e => e.WinnerId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

		builder
	        .HasOne<CategoryEntity>(e => e.Category)
	        .WithMany(e => e.Auctions)
	        .HasForeignKey(e => e.CategoryId)
	        .OnDelete(DeleteBehavior.Restrict)
	        .IsRequired(true);
	}
}