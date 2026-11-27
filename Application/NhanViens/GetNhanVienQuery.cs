using Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.NhanViens
{
    // Application/NhanViens/GetNhanVienQuery.cs
    public enum NhanVienMode { Gets, Us, Ds }

    public record NhanVienDto(string Id, string MaSo, bool IsPhucVu, bool IsBanKiem, string NgayGioTao);
    public record PagedResult(List<NhanVienDto> Data, int Total, int PageIndex);

    public record GetNhanVienQuery(NhanVienMode Mode, string Ngay, int PageIndex, int PageSize)
        : IRequest<PagedResult?>;          // null = Not Found

    public class GetNhanVienHandler(AppDb db) : IRequestHandler<GetNhanVienQuery, PagedResult?>
    {
        private const string Fmt = "yyyyMMddHHmmss";

        public async Task<PagedResult?> Handle(GetNhanVienQuery q, CancellationToken ct)
        {
            // "Ngay" = "yyyyMMddHHmmss"  hoặc  "xxx=mayCanId,yyyyMMddHHmmss"
            var idx = q.Ngay.IndexOf('=');
            string mNgay = q.Ngay;

            if (idx != -1)
            {
                var parts = q.Ngay[(idx + 1)..].Split(',');
                var mayCanId = parts.FirstOrDefault() ?? "";
                mNgay = parts.LastOrDefault() ?? "";

                if (!await db.MayCans.AnyAsync(x => x.Id == mayCanId, ct))
                    return null;
            }

            if (!DateTime.TryParseExact(mNgay, Fmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return null;

            var query = db.NhanViens.AsNoTracking().Where(x => x.MNgay.Date >= date.Date);
            query = q.Mode == NhanVienMode.Ds ? query.Where(x => x.IsDeleted) : query.Where(x => !x.IsDeleted);

            var total = await query.CountAsync(ct);
            var rows = await query.OrderBy(x => x.MaNhanVien)
                .Skip((Math.Max(q.PageIndex, 1) - 1) * q.PageSize).Take(q.PageSize)
                .ToListAsync(ct);

            var data = rows.Select(x => new NhanVienDto(
                x.MaNhanVien, x.MaHoSo, x.IsPhucVu, x.IsBanKiem, x.MNgay.ToString(Fmt))).ToList();

            return new PagedResult(data, total, q.PageIndex);
        }
    }
}
