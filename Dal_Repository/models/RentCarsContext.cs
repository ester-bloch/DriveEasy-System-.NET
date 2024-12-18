using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository.models;

public partial class RentCarsContext : DbContext
{
    public RentCarsContext()
    {
    }

    public RentCarsContext(DbContextOptions<RentCarsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Car> Cars { get; set; }

    public virtual DbSet<CarModel> CarModels { get; set; }

    public virtual DbSet<CarType> CarTypes { get; set; }

    public virtual DbSet<EngineType> EngineTypes { get; set; }

    public virtual DbSet<Lend> Lends { get; set; }

    public virtual DbSet<Return> Returns { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UsersType> UsersTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148.
#warning For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server= DESKTOP-L9S4R74;Database= RentCars;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cars__3213E83F35B942BD");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AutoGir).HasColumnName("autoGir");
            entity.Property(e => e.CarModel).HasColumnName("carModel");
            entity.Property(e => e.City)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.Empty).HasColumnName("empty");
            entity.Property(e => e.EngineType).HasColumnName("engineType");
            entity.Property(e => e.GasPerHour).HasColumnName("gasPerHour");
            entity.Property(e => e.NumPlaces).HasColumnName("numPlaces");
            entity.Property(e => e.PassNum).HasColumnName("passNum");
            entity.Property(e => e.Pic)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("pic");
            entity.Property(e => e.PricePerHour).HasColumnName("pricePerHour");
            entity.Property(e => e.Street)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("street");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.CarModelNavigation).WithMany(p => p.Cars)
                .HasForeignKey(d => d.CarModel)
                .HasConstraintName("FK__Cars__carModel__5070F446");

            entity.HasOne(d => d.EngineTypeNavigation).WithMany(p => p.Cars)
                .HasForeignKey(d => d.EngineType)
                .HasConstraintName("FK__Cars__engineType__5165187F");
        });

        modelBuilder.Entity<CarModel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CarModel__3213E83F682D1AC8");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CarType).HasColumnName("carType");
            entity.Property(e => e.Company)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("company");
            entity.Property(e => e.Model)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("model");

            entity.HasOne(d => d.CarTypeNavigation).WithMany(p => p.CarModels)
                .HasForeignKey(d => d.CarType)
                .HasConstraintName("FK__CarModels__carTy__4BAC3F29");
        });

        modelBuilder.Entity<CarType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CarTypes__3213E83F5A59EE6C");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("description");
        });

        modelBuilder.Entity<EngineType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EngineTy__3213E83F84B186EB");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Price).HasColumnName("price");
        });

        modelBuilder.Entity<Lend>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Lends__3213E83F3DD94342");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CarId).HasColumnName("carId");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Hour).HasColumnName("hour");
            entity.Property(e => e.Retuned).HasColumnName("retuned");
            entity.Property(e => e.UserId).HasColumnName("userId");

            entity.HasOne(d => d.Car).WithMany(p => p.Lends)
                .HasForeignKey(d => d.CarId)
                .HasConstraintName("FK__Lends__carId__03F0984C");

            entity.HasOne(d => d.User).WithMany(p => p.Lends)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Lends__userId__02FC7413");
        });

        modelBuilder.Entity<Return>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Returns__3213E83F54CE5C15");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Hour).HasColumnName("hour");
            entity.Property(e => e.LeftToPay).HasColumnName("leftToPay");
            entity.Property(e => e.LendId).HasColumnName("lendId");
            entity.Property(e => e.Retuned).HasColumnName("retuned");
            entity.Property(e => e.SumToPay).HasColumnName("sumToPay");

            entity.HasOne(d => d.Lend).WithMany(p => p.Returns)
                .HasForeignKey(d => d.LendId)
                .HasConstraintName("FK__Returns__lendId__06CD04F7");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3213E83FE89CA43A");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreditNumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("creditNumber");
            entity.Property(e => e.Cvv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cvv");
            entity.Property(e => e.ExpireDate).HasColumnName("expireDate");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("phonenumber");
            entity.Property(e => e.Tz)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("tz");
            entity.Property(e => e.UserTypesId).HasColumnName("userTypesId");

            entity.HasOne(d => d.UserTypes).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserTypesId)
                .HasConstraintName("FK__Users__userTypes__5629CD9C");
        });

        modelBuilder.Entity<UsersType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UsersTyp__3213E83F11B5F290");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.IsManager).HasColumnName("isManager");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
