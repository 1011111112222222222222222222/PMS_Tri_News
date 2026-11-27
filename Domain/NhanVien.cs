// Domain/NhanVien.cs  (xóa hết phần AppDb trong file này)
namespace Domain;

public class NhanVien
{
    public string MaNhanVien { get; set; } = "";
    public string MaChamCong { get; set; } = "";
    public string MaHoSo { get; set; } = "";
    public string Xuong { get; set; } = "";
    public bool IsPhucVu { get; set; }
    public bool IsBanKiem { get; set; }
    public DateTime MNgay { get; set; }
    public bool IsDeleted { get; set; }
}