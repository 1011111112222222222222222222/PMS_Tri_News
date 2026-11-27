using System.Security.Principal;

namespace Application.PhieuCans;

public class HQ_PhieuCan
{
    public string Id { get; set; } = string.Empty;
    public int STT { get; set; }

    public DateTime Ngay { get; set; }
    public DateTime NgayGio { get; set; }

    public string MayCan { get; set; } = string.Empty;
    public string MaLo { get; set; } = string.Empty;
    public string MaSize { get; set; } = string.Empty;
    public string MaThanhPham { get; set; } = string.Empty;
    public string MaLoaiNguyenLieu { get; set; } = string.Empty;
    public string MaNhanVien { get; set; } = string.Empty;

    public string? MaNhanVienPhucVu { get; set; }
    public string? MaNhanVienBanKiem { get; set; }

    public decimal TrongLuong { get; set; }
    public decimal TrongLuongTare { get; set; }

    public bool ChiSanLuong { get; set; }
    public int Status { get; set; }

    public string TheId { get; set; } = string.Empty;
    public string TheIdNhanVien { get; set; } = string.Empty;

    public string? GhiChu { get; set; }

    public string MaXuong { get; set; } = string.Empty;
}