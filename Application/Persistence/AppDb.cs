
using Application.PhieuCans;
using Domain;
using Microsoft.EntityFrameworkCore;

using HQ_PhieuCan = Application.PhieuCans.HQ_PhieuCan;

namespace Application.Persistence;

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options)
        : base(options)
    {
    }

    // =========================================
    // DBSET
    // =========================================

    public DbSet<NhanVien> NhanViens => Set<NhanVien>();

    public DbSet<MayCan> MayCans => Set<MayCan>();

    public DbSet<NhanVienDaiThanh> NhanVienDaiThanhs
        => Set<NhanVienDaiThanh>();

    public DbSet<HQ_PhieuCan> HqPhieuCans
        => Set<HQ_PhieuCan>();

    // =========================================
    // MODEL CREATING
    // =========================================

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =====================================
        // NHAN VIEN
        // =====================================

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(x => x.MaNhanVien);

            entity.HasIndex(x => x.MNgay);
        });

        // =====================================
        // MAY CAN
        // =====================================

        modelBuilder.Entity<MayCan>(entity =>
        {
            entity.HasKey(x => x.Id);
        });

        // =====================================
        // NHAN VIEN DAI THANH
        // =====================================

        modelBuilder.Entity<NhanVienDaiThanh>(entity =>
        {
            entity.HasKey(x => x.MaNhanVien);
        });

        // =====================================
        // HQ PHIEU CAN
        // =====================================

        modelBuilder.Entity<HQ_PhieuCan>(entity =>
        {
            // Table và schema
            entity.ToTable("HQ_PhieuCan", "dbo");

            // Primary Key
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("Id");

            entity.Property(x => x.STT)
                .HasColumnName("STT");

            entity.Property(x => x.Ngay)
                .HasColumnName("Ngay");

            entity.Property(x => x.NgayGio)
                .HasColumnName("NgayGio");

            entity.Property(x => x.MayCan)
                .HasColumnName("MayCan");

            entity.Property(x => x.MaLo)
                .HasColumnName("MaLo");

            entity.Property(x => x.MaSize)
                .HasColumnName("MaSize");

            entity.Property(x => x.MaThanhPham)
                .HasColumnName("MaThanhPham");

            entity.Property(x => x.MaLoaiNguyenLieu)
                .HasColumnName("MaLoaiNguyenLieu");

            entity.Property(x => x.MaNhanVien)
                .HasColumnName("MaNhanVien");

            entity.Property(x => x.MaNhanVienPhucVu)
                .HasColumnName("MaNhanVienPhucVu");

            entity.Property(x => x.MaNhanVienBanKiem)
                .HasColumnName("MaNhanVienBanKiem");

            entity.Property(x => x.TrongLuong)
                .HasColumnName("TrongLuong");

            entity.Property(x => x.TrongLuongTare)
                .HasColumnName("TrongLuongTare");

            entity.Property(x => x.ChiSanLuong)
                .HasColumnName("ChiSanLuong");

            entity.Property(x => x.Status)
                .HasColumnName("Status");

            entity.Property(x => x.TheId)
                .HasColumnName("TheId");

            entity.Property(x => x.TheIdNhanVien)
                .HasColumnName("TheIdNhanVien");

            entity.Property(x => x.GhiChu)
                .HasColumnName("GhiChu");

            entity.Property(x => x.MaXuong)
                .HasColumnName("MaXuong");
        });
    }
}
