using Application.Persistence;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.NhanViens;

// ==========================================
// DTO
// ==========================================

public record NhanVienDaiThanhDto(
    string MaNhanVien,
    string? MaChamCong,
    string? MaHoSo,
    string? Xuong,
    string? Name,
    string? BirthDate,
    string? DeptCode0,
    string? DeptName0,
    string? ChucVu,
    string? GenderName,
    string? Tel
);

// Bản generic, cùng tồn tại được với PagedResult (không generic) cũ của GetNhanVienQuery
public class PagedResult<T>
{
    public List<T>? Data { get; set; } = new();
    public int Total { get; set; }
}

// ==========================================
// 1. GET ALL + SEARCH + PAGING
// ==========================================

public record GetNhanVienDaiThanhQuery(
    string? Keyword,
    int PageIndex,
    int PageSize
) : IRequest<PagedResult<NhanVienDaiThanhDto>>;

public class GetNhanVienDaiThanhHandler(AppDb db)
    : IRequestHandler<GetNhanVienDaiThanhQuery, PagedResult<NhanVienDaiThanhDto>>
{
    public async Task<PagedResult<NhanVienDaiThanhDto>> Handle(
        GetNhanVienDaiThanhQuery q,
        CancellationToken ct)
    {
        int pageIndex = Math.Max(q.PageIndex, 1);
        int pageSize = Math.Clamp(q.PageSize, 1, 100);

        IQueryable<NhanVienDaiThanh> query =
            db.NhanVienDaiThanhs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Keyword))
        {
            string keyword = q.Keyword.Trim();

            query = query.Where(x =>
                x.MaNhanVien.Contains(keyword) ||
                (x.MaChamCong != null && x.MaChamCong.Contains(keyword)) ||
                (x.MaHoSo != null && x.MaHoSo.Contains(keyword)) ||
                (x.Name != null && x.Name.Contains(keyword)) ||
                (x.Tel != null && x.Tel.Contains(keyword)) ||
                (x.DeptName0 != null && x.DeptName0.Contains(keyword)) ||
                (x.Xuong != null && x.Xuong.Contains(keyword))
            );
        }

        int total = await query.CountAsync(ct);

        var data = await query
            .OrderBy(x => x.MaNhanVien)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new NhanVienDaiThanhDto(
                x.MaNhanVien,
                x.MaChamCong,
                x.MaHoSo,
                x.Xuong,
                x.Name,
                x.BirthDate,
                x.DeptCode0,
                x.DeptName0,
                x.ChucVu,
                x.GenderName,
                x.Tel
            ))
            .ToListAsync(ct);

        return new PagedResult<NhanVienDaiThanhDto>
        {
            Data = data,
            Total = total
        };
    }
}

// ==========================================
// 2. GET BY ID
// ==========================================

public record GetNhanVienDaiThanhByIdQuery(string MaNhanVien)
    : IRequest<NhanVienDaiThanhDto?>;

public class GetNhanVienDaiThanhByIdHandler(AppDb db)
    : IRequestHandler<GetNhanVienDaiThanhByIdQuery, NhanVienDaiThanhDto?>
{
    public async Task<NhanVienDaiThanhDto?> Handle(
        GetNhanVienDaiThanhByIdQuery q,
        CancellationToken ct)
    {
        return await db.NhanVienDaiThanhs
            .AsNoTracking()
            .Where(x => x.MaNhanVien == q.MaNhanVien)
            .Select(x => new NhanVienDaiThanhDto(
                x.MaNhanVien,
                x.MaChamCong,
                x.MaHoSo,
                x.Xuong,
                x.Name,
                x.BirthDate,
                x.DeptCode0,
                x.DeptName0,
                x.ChucVu,
                x.GenderName,
                x.Tel
            ))
            .FirstOrDefaultAsync(ct);
    }
}

// ==========================================
// 3. CREATE
// ==========================================

public record CreateNhanVienDaiThanhCommand(
    string MaNhanVien,
    string? MaChamCong,
    string? MaHoSo,
    string? Xuong,
    string? Name,
    string? BirthDate,
    string? DeptCode0,
    string? DeptName0,
    string? ChucVu,
    string? GenderName,
    string? Tel
) : IRequest<bool>;

public class CreateNhanVienDaiThanhHandler(AppDb db)
    : IRequestHandler<CreateNhanVienDaiThanhCommand, bool>
{
    public async Task<bool> Handle(
        CreateNhanVienDaiThanhCommand q,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q.MaNhanVien))
            return false;

        string maNhanVien = q.MaNhanVien.Trim();

        bool exists = await db.NhanVienDaiThanhs
            .AnyAsync(x => x.MaNhanVien == maNhanVien, ct);

        if (exists)
            return false;

        var entity = new NhanVienDaiThanh
        {
            MaNhanVien = maNhanVien,
            MaChamCong = q.MaChamCong,
            MaHoSo = q.MaHoSo,
            Xuong = q.Xuong,
            Name = q.Name,
            BirthDate = q.BirthDate,
            DeptCode0 = q.DeptCode0,
            DeptName0 = q.DeptName0,
            ChucVu = q.ChucVu,
            GenderName = q.GenderName,
            Tel = q.Tel
        };

        db.NhanVienDaiThanhs.Add(entity);

        await db.SaveChangesAsync(ct);

        return true;
    }
}

// ==========================================
// 4. UPDATE
// ==========================================

public record UpdateNhanVienDaiThanhCommand(
    string MaNhanVien,
    string? MaChamCong,
    string? MaHoSo,
    string? Xuong,
    string? Name,
    string? BirthDate,
    string? DeptCode0,
    string? DeptName0,
    string? ChucVu,
    string? GenderName,
    string? Tel
) : IRequest<bool>;

public class UpdateNhanVienDaiThanhHandler(AppDb db)
    : IRequestHandler<UpdateNhanVienDaiThanhCommand, bool>
{
    public async Task<bool> Handle(
        UpdateNhanVienDaiThanhCommand q,
        CancellationToken ct)
    {
        var entity = await db.NhanVienDaiThanhs
            .FirstOrDefaultAsync(
                x => x.MaNhanVien == q.MaNhanVien,
                ct
            );

        if (entity == null)
            return false;

        entity.MaChamCong = q.MaChamCong;
        entity.MaHoSo = q.MaHoSo;
        entity.Xuong = q.Xuong;
        entity.Name = q.Name;
        entity.BirthDate = q.BirthDate;
        entity.DeptCode0 = q.DeptCode0;
        entity.DeptName0 = q.DeptName0;
        entity.ChucVu = q.ChucVu;
        entity.GenderName = q.GenderName;
        entity.Tel = q.Tel;

        await db.SaveChangesAsync(ct);

        return true;
    }
}

// ==========================================
// 5. DELETE
// ==========================================

public record DeleteNhanVienDaiThanhCommand(string MaNhanVien)
    : IRequest<bool>;

public class DeleteNhanVienDaiThanhHandler(AppDb db)
    : IRequestHandler<DeleteNhanVienDaiThanhCommand, bool>
{
    public async Task<bool> Handle(
        DeleteNhanVienDaiThanhCommand q,
        CancellationToken ct)
    {
        var entity = await db.NhanVienDaiThanhs
            .FirstOrDefaultAsync(
                x => x.MaNhanVien == q.MaNhanVien,
                ct
            );

        if (entity == null)
            return false;

        db.NhanVienDaiThanhs.Remove(entity);

        await db.SaveChangesAsync(ct);

        return true;
    }
}