using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.PhieuCans
{

    public interface IHQ_PhieuCanRepository
    {
        Task<(List<HQ_PhieuCan> Items, int Total)> GetPagedAsync(
            string? keyword, int pageIndex, int pageSize, CancellationToken ct);

        Task<HQ_PhieuCan?> GetByIdAsync(string maNhanVien, CancellationToken ct);
        Task<bool> ExistsAsync(string maNhanVien, CancellationToken ct);
        Task AddAsync(HQ_PhieuCan entity, CancellationToken ct);
        Task UpdateAsync(HQ_PhieuCan entity, CancellationToken ct);
        Task DeleteAsync(HQ_PhieuCan entity, CancellationToken ct);
    }
}
