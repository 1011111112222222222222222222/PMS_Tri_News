
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Application.PhieuCans;

public class HQ_PhieuCanConfiguration
    : IEntityTypeConfiguration<HQ_PhieuCan>
{
    public void Configure(EntityTypeBuilder<HQ_PhieuCan> builder)
    {
        builder.ToTable("HQ_PhieuCan", "dbo");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id")
            .IsRequired();

        builder.Property(x => x.STT)
            .HasColumnName("STT");

        builder.Property(x => x.Ngay)
            .HasColumnName("Ngay");

        builder.Property(x => x.NgayGio)
            .HasColumnName("NgayGio");

        builder.Property(x => x.MayCan)
            .HasColumnName("MayCan");

        builder.Property(x => x.MaLo)
            .HasColumnName("MaLo");

        builder.Property(x => x.MaSize)
            .HasColumnName("MaSize");

        builder.Property(x => x.MaThanhPham)
            .HasColumnName("MaThanhPham");

        builder.Property(x => x.MaLoaiNguyenLieu)
            .HasColumnName("MaLoaiNguyenLieu");

        builder.Property(x => x.MaNhanVien)
            .HasColumnName("MaNhanVien");

        builder.Property(x => x.MaNhanVienPhucVu)
            .HasColumnName("MaNhanVienPhucVu");

        builder.Property(x => x.MaNhanVienBanKiem)
            .HasColumnName("MaNhanVienBanKiem");

        builder.Property(x => x.TrongLuong)
            .HasColumnName("TrongLuong")
            .HasPrecision(18, 2);

        builder.Property(x => x.TrongLuongTare)
            .HasColumnName("TrongLuongTare")
            .HasPrecision(18, 2);

        builder.Property(x => x.ChiSanLuong)
            .HasColumnName("ChiSanLuong");

        builder.Property(x => x.Status)
            .HasColumnName("Status");

        builder.Property(x => x.TheId)
            .HasColumnName("TheId");

        builder.Property(x => x.TheIdNhanVien)
            .HasColumnName("TheIdNhanVien");

        builder.Property(x => x.GhiChu)
            .HasColumnName("GhiChu");

        builder.Property(x => x.MaXuong)
            .HasColumnName("MaXuong");
    }
}
