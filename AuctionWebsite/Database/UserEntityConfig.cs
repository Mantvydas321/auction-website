using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionWebsite.Database
{
	public class UserEntityConfig : IEntityTypeConfiguration<UserEntity>
	{
		public void Configure(EntityTypeBuilder<UserEntity> builder)
		{
			builder.HasKey(e => e.Id);

			builder.Property(e => e.Id).ValueGeneratedOnAdd().UseIdentityColumn();

			builder.Property(e => e.Username).IsRequired();

			builder.HasIndex(e => e.Username).IsUnique();

			builder.Property(e => e.Hash).IsRequired();

			builder.Property(e => e.Salt).IsRequired();

			builder.Property(e => e.Name).IsRequired();

			builder.Property(e => e.Email).IsRequired();

			builder.Property(e => e.PhoneNumber).IsRequired();
		}
	}
}
