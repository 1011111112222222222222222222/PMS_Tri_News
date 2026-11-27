using System.ComponentModel.DataAnnotations;

namespace PMS_Tri_Blazor.Models;

public class NhanVienDaiThanh
{
    [Required(ErrorMessage = "Mã nhân viên không được để trống")]
    public string MaNhanVien { get; set; } = string.Empty;

    public string? MaChamCong { get; set; }
    public string? MaHoSo { get; set; }
    public string? Name { get; set; }
    public string? Xuong { get; set; }
    public string? BirthDate { get; set; }
    public string? DeptCode0 { get; set; }
    public string? DeptName0 { get; set; }
    public string? ChucVu { get; set; }
    public string? GenderName { get; set; }
    public string? Tel { get; set; }
    public string? Address { get; set; }
}

public class NhanVienDaiThanhPagedResult
{
    public List<NhanVienDaiThanh> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }

    // Dùng nếu API trả về tên property khác.
    public int TotalPages =>
        PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
}
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
}