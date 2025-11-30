using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;

public partial class ManjeetDbContext : DbContext
{
    public ManjeetDbContext()
    {
    }

    public ManjeetDbContext(DbContextOptions<ManjeetDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DetailList> DetailLists { get; set; }
	public DbSet<User> Users { get; set; }

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		if (!optionsBuilder.IsConfigured)
		{
		
		}
	}
	

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<DetailList>(entity =>
		{
			entity.ToTable("detail_list");      // Table name

			entity.HasKey(e => e.SNo);          // Set PRIMARY KEY

			entity.Property(e => e.SNo)
				.HasColumnName("s_no");

			entity.Property(e => e.FirstName)
				.HasMaxLength(255)
				.IsUnicode(false)
				.HasColumnName("first_name");

			entity.Property(e => e.LastName)
				.HasMaxLength(255)
				.IsUnicode(false)
				.HasColumnName("last_name");

			entity.Property(e => e.Email)
				.HasMaxLength(255)
				.IsUnicode(false)
				.HasColumnName("email");

			entity.Property(e => e.DateOfBirth)
				.HasColumnName("date_of_birth");

			entity.Property(e => e.Age)
				.HasColumnName("age");

			entity.Property(e => e.Gender)
				.HasMaxLength(255)
				.IsUnicode(false)
				.HasColumnName("gender");

			entity.Property(e => e.AboutYourself)
				.HasMaxLength(255)
				.IsUnicode(false)
				.HasColumnName("about_yourself");
		});

		OnModelCreatingPartial(modelBuilder);
	}


	partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
