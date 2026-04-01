using System;
using System.Collections.Generic;
using EzemKafe.Models;
using Microsoft.EntityFrameworkCore;

namespace EzemKafe.Data;

public partial class DataConnection : DbContext
{
    public DataConnection()
    {
    }

    public DataConnection(DbContextOptions<DataConnection> options)
        : base(options)
    {
    }

    public virtual DbSet<Detail> Details { get; set; }

    public virtual DbSet<Meja> Mejas { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Transaksi> Transaksis { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Caffe;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Detail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__Detail__38E9A2240E8C4DC3");

            entity.ToTable("Detail");

            entity.Property(e => e.DetailId).HasColumnName("detail_id");
            entity.Property(e => e.CreateAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("create_at");
            entity.Property(e => e.Harga)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("harga");
            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.TransaksiId).HasColumnName("transaksi_id");

            entity.HasOne(d => d.Menu).WithMany(p => p.Details)
                .HasForeignKey(d => d.MenuId)
                .HasConstraintName("FK_Detail_menu");

            entity.HasOne(d => d.Transaksi).WithMany(p => p.Details)
                .HasForeignKey(d => d.TransaksiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Detail_Transaksi");
        });

        modelBuilder.Entity<Meja>(entity =>
        {
            entity.HasKey(e => e.MejaId).HasName("PK__Meja__1FECF34A330712DD");

            entity.ToTable("Meja");

            entity.HasIndex(e => e.NoMeja, "UQ__Meja__52053DE62790A776").IsUnique();

            entity.Property(e => e.MejaId).HasColumnName("meja_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Kapasitas)
                .HasDefaultValue(2)
                .HasColumnName("kapasitas");
            entity.Property(e => e.NoMeja).HasColumnName("no_meja");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__Menu__4CA0FADCDE92588C");

            entity.ToTable("Menu");

            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Foto).HasColumnName("foto");
            entity.Property(e => e.Harga)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("harga");
            entity.Property(e => e.NamaMenu)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nama_menu");
            entity.Property(e => e.Stok).HasColumnName("stok");
        });

        modelBuilder.Entity<Transaksi>(entity =>
        {
            entity.HasKey(e => e.TransaksiId).HasName("PK__Transaks__6E0C948672251EE8");

            entity.ToTable("Transaksi");

            entity.Property(e => e.TransaksiId).HasColumnName("transaksi_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Kekurangan)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("kekurangan");
            entity.Property(e => e.KodeBooking)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("kode_booking");
            entity.Property(e => e.MejaId).HasColumnName("meja_id");
            entity.Property(e => e.MetodePembayaranDp)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("metode_pembayaran_dp");
            entity.Property(e => e.MetodePembayaranTrx)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("metode_pembayaran_trx");
            entity.Property(e => e.NominalDp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("nominal_dp");
            entity.Property(e => e.StatusPembayaran)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("status_pembayaran");
            entity.Property(e => e.StatusTransaksi)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("status_transaksi");
            entity.Property(e => e.TanggalReservasi).HasColumnName("tanggal_reservasi");
            entity.Property(e => e.TotalBayar)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_bayar");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Meja).WithMany(p => p.Transaksis)
                .HasForeignKey(d => d.MejaId)
                .HasConstraintName("FK_Transaksi_Meja");

            entity.HasOne(d => d.User).WithMany(p => p.Transaksis)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transaksi_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__B9BE370F1B50A5DC");

            entity.HasIndex(e => e.Email, "UQ__Users__AB6E6164868DC58D").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Alamat)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("alamat");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nama)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nama");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
