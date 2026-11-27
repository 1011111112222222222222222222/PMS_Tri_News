using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.NhanViens
{

    public interface IHQ_PhieuCanRepository
    {
        Task<(List<NhanVienDaiThanh> Items, int Total)> GetPagedAsync(
            string? keyword, int pageIndex, int pageSize, CancellationToken ct);

        Task<NhanVienDaiThanh?> GetByIdAsync(string maNhanVien, CancellationToken ct);
        Task<bool> ExistsAsync(string maNhanVien, CancellationToken ct);
        Task AddAsync(NhanVienDaiThanh entity, CancellationToken ct);
        Task UpdateAsync(NhanVienDaiThanh entity, CancellationToken ct);
        Task DeleteAsync(NhanVienDaiThanh entity, CancellationToken ct);
    }
}
