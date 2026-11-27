using System.Net.Http.Json;

namespace PMS_Tri_Blazor.Services;

public class NhanVienDaiThanhModel
{
    public string MaNhanVien { get; set; } = string.Empty;
    public string? MaChamCong { get; set; }
    public string? MaHoSo { get; set; }
    public string? Xuong { get; set; }
    public string? Name { get; set; }
    public string? BirthDate { get; set; }
    public string? DeptCode0 { get; set; }
    public string? DeptName0 { get; set; }
    public string? ChucVu { get; set; }
    public string? GenderName { get; set; }
    public string? Tel { get; set; }
}

public class PagedResultModel<T>
{
    public List<T>? Data { get; set; }
    public int Total { get; set; }
}

public class NhanVienDaiThanhService
{
    private readonly HttpClient _http;

    // ĐỔI: khớp với [Route] của NhanVienDaiThanhController trong Swagger
    private const string BaseUrl = "api/NhanVienDaiThanh";

    public NhanVienDaiThanhService(HttpClient http) => _http = http;

    public async Task<PagedResultModel<NhanVienDaiThanhModel>> GetsAsync(
        string? keyword, int pageIndex, int pageSize)
    {
        var url = $"{BaseUrl}/GetsDaiThanh?keyword={Uri.EscapeDataString(keyword ?? "")}" +
                  $"&pageIndex={pageIndex}&pageSize={pageSize}";

        return await _http.GetFromJsonAsync<PagedResultModel<NhanVienDaiThanhModel>>(url)
               ?? new PagedResultModel<NhanVienDaiThanhModel>();
    }

    public async Task<NhanVienDaiThanhModel?> GetByIdAsync(string ma)
    {
        var res = await _http.GetAsync($"{BaseUrl}/{Uri.EscapeDataString(ma)}");
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<NhanVienDaiThanhModel>();
    }

    public async Task<bool> CreateAsync(NhanVienDaiThanhModel model)
    {
        var res = await _http.PostAsJsonAsync(BaseUrl, model);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(NhanVienDaiThanhModel model)
    {
        var res = await _http.PutAsJsonAsync(
            $"{BaseUrl}/{Uri.EscapeDataString(model.MaNhanVien)}", model);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(string ma)
    {
        var res = await _http.DeleteAsync($"{BaseUrl}/{Uri.EscapeDataString(ma)}");
        return res.IsSuccessStatusCode;
    }
}