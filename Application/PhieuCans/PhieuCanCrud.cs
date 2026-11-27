
using Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.PhieuCans;

// =====================================================
// DTO
// =====================================================
public class PhieuCanDto
{
    public string Id { get; set; } = "";
    public int STT { get; set; }
    public DateTime Ngay { get; set; }
    public DateTime NgayGio { get; set; }
    public string MayCan { get; set; } = "";
    public string MaLo { get; set; } = "";
    public string MaSize { get; set; } = "";
    public string MaThanhPham { get; set; } = "";
    public string MaLoaiNguyenLieu { get; set; } = "";
    public string MaNhanVien { get; set; } = "";
    public string? MaNhanVienPhucVu { get; set; }
    public string? MaNhanVienBanKiem { get; set; }
    public decimal TrongLuong { get; set; }
    public decimal TrongLuongTare { get; set; }
    public bool ChiSanLuong { get; set; }
    public int Status { get; set; }
    public string TheId { get; set; } = "";
    public string TheIdNhanVien { get; set; } = "";
    public string? GhiChu { get; set; }
    public string MaXuong { get; set; } = "";
}

// =====================================================
// PAGINATION
// =====================================================
public class PagedList<T>
{
    public List<T> Data { get; set; } = new();
    public int Total { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalPages =>
        PageSize <= 0 ? 0 : (int)Math.Ceiling((double)Total / PageSize);
}

// =====================================================
// QUERY / COMMAND
// =====================================================
public record GetPhieuCanQuery(
    string? Keyword,
    DateTime? TuNgay,
    DateTime? DenNgay,
    int PageIndex,
    int PageSize
) : IRequest<PagedList<PhieuCanDto>>;

public record GetPhieuCanByIdQuery(string Id)
    : IRequest<PhieuCanDto?>;

public record CreatePhieuCanCommand(PhieuCanDto Dto)
    : IRequest<bool>;

public record UpdatePhieuCanCommand(PhieuCanDto Dto)
    : IRequest<bool>;

public record DeletePhieuCanCommand(string Id)
    : IRequest<bool>;

// =====================================================
// MAPPER
// =====================================================
internal static class PhieuCanMapper
{
    public static PhieuCanDto ToDto(HQ_PhieuCan e)
    {
        return new PhieuCanDto
        {
            Id = e.Id,
            STT = e.STT,
            Ngay = e.Ngay,
            NgayGio = e.NgayGio,
            MayCan = e.MayCan,
            MaLo = e.MaLo,
            MaSize = e.MaSize,
            MaThanhPham = e.MaThanhPham,
            MaLoaiNguyenLieu = e.MaLoaiNguyenLieu,
            MaNhanVien = e.MaNhanVien,
            MaNhanVienPhucVu = e.MaNhanVienPhucVu,
            MaNhanVienBanKiem = e.MaNhanVienBanKiem,
            TrongLuong = e.TrongLuong,
            TrongLuongTare = e.TrongLuongTare,
            ChiSanLuong = e.ChiSanLuong,
            Status = e.Status,
            TheId = e.TheId,
            TheIdNhanVien = e.TheIdNhanVien,
            GhiChu = e.GhiChu,
            MaXuong = e.MaXuong
        };
    }

    public static void Apply(HQ_PhieuCan e, PhieuCanDto d)
    {
        e.STT = d.STT;
        e.Ngay = d.Ngay.Date;
        e.NgayGio = d.NgayGio;

        e.MayCan = d.MayCan ?? "";
        e.MaLo = d.MaLo ?? "";
        e.MaSize = d.MaSize ?? "";
        e.MaThanhPham = d.MaThanhPham ?? "";
        e.MaLoaiNguyenLieu = d.MaLoaiNguyenLieu ?? "";
        e.MaNhanVien = d.MaNhanVien ?? "";

        e.MaNhanVienPhucVu = d.MaNhanVienPhucVu;
        e.MaNhanVienBanKiem = d.MaNhanVienBanKiem;

        e.TrongLuong = d.TrongLuong;
        e.TrongLuongTare = d.TrongLuongTare;

        e.ChiSanLuong = d.ChiSanLuong;
        e.Status = d.Status;

        e.TheId = d.TheId ?? "";
        e.TheIdNhanVien = d.TheIdNhanVien ?? "";

        e.GhiChu = d.GhiChu;
        e.MaXuong = d.MaXuong ?? "";
    }
}

// =====================================================
// GET LIST + SEARCH + FILTER + PAGINATION
// =====================================================
public class GetPhieuCanHandler
    : IRequestHandler<GetPhieuCanQuery, PagedList<PhieuCanDto>>
{
    private readonly AppDb _db;

    public GetPhieuCanHandler(AppDb db)
    {
        _db = db;
    }

    public async Task<PagedList<PhieuCanDto>> Handle(
        GetPhieuCanQuery q,
        CancellationToken ct)
    {
        int pageIndex = Math.Max(1, q.PageIndex);
        int pageSize = Math.Clamp(q.PageSize, 1, 200);

        IQueryable<HQ_PhieuCan> query =
            _db.HqPhieuCans.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Keyword))
        {
            string keyword = q.Keyword.Trim();

            query = query.Where(x =>
                x.Id.Contains(keyword) ||
                x.MayCan.Contains(keyword) ||
                x.MaLo.Contains(keyword) ||
                x.MaThanhPham.Contains(keyword) ||
                x.MaLoaiNguyenLieu.Contains(keyword) ||
                x.MaNhanVien.Contains(keyword) ||
                x.MaXuong.Contains(keyword) ||
                x.TheId.Contains(keyword));
        }

        if (q.TuNgay.HasValue)
        {
            DateTime tuNgay = q.TuNgay.Value.Date;
            query = query.Where(x => x.Ngay >= tuNgay);
        }

        if (q.DenNgay.HasValue)
        {
            DateTime denNgay = q.DenNgay.Value.Date.AddDays(1);
            query = query.Where(x => x.Ngay < denNgay);
        }

        int total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.NgayGio)
            .ThenBy(x => x.Id)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedList<PhieuCanDto>
        {
            Data = items.Select(PhieuCanMapper.ToDto).ToList(),
            Total = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }
}

// =====================================================
// GET BY ID
// =====================================================
public class GetPhieuCanByIdHandler
    : IRequestHandler<GetPhieuCanByIdQuery, PhieuCanDto?>
{
    private readonly AppDb _db;

    public GetPhieuCanByIdHandler(AppDb db)
    {
        _db = db;
    }

    public async Task<PhieuCanDto?> Handle(
        GetPhieuCanByIdQuery request,
        CancellationToken ct)
    {
        var entity = await _db.HqPhieuCans
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        return entity == null
            ? null
            : PhieuCanMapper.ToDto(entity);
    }
}

// =====================================================
// CREATE
// =====================================================
public class CreatePhieuCanHandler
    : IRequestHandler<CreatePhieuCanCommand, bool>
{
    private readonly AppDb _db;

    public CreatePhieuCanHandler(AppDb db)
    {
        _db = db;
    }

    public async Task<bool> Handle(
        CreatePhieuCanCommand request,
        CancellationToken ct)
    {
        var dto = request.Dto;

        if (dto == null || string.IsNullOrWhiteSpace(dto.Id))
            return false;

        string id = dto.Id.Trim();

        bool exists = await _db.HqPhieuCans
            .AnyAsync(x => x.Id == id, ct);

        if (exists)
            return false;

        var entity = new HQ_PhieuCan
        {
            Id = id
        };

        PhieuCanMapper.Apply(entity, dto);

        _db.HqPhieuCans.Add(entity);

        await _db.SaveChangesAsync(ct);

        return true;
    }
}

// =====================================================
// UPDATE
// =====================================================
public class UpdatePhieuCanHandler
    : IRequestHandler<UpdatePhieuCanCommand, bool>
{
    private readonly AppDb _db;

    public UpdatePhieuCanHandler(AppDb db)
    {
        _db = db;
    }

    public async Task<bool> Handle(
        UpdatePhieuCanCommand request,
        CancellationToken ct)
    {
        if (request.Dto == null ||
            string.IsNullOrWhiteSpace(request.Dto.Id))
            return false;

        var entity = await _db.HqPhieuCans
            .FirstOrDefaultAsync(
                x => x.Id == request.Dto.Id,
                ct);

        if (entity == null)
            return false;

        PhieuCanMapper.Apply(entity, request.Dto);

        await _db.SaveChangesAsync(ct);

        return true;
    }
}

// =====================================================
// DELETE
// =====================================================
public class DeletePhieuCanHandler
    : IRequestHandler<DeletePhieuCanCommand, bool>
{
    private readonly AppDb _db;

    public DeletePhieuCanHandler(AppDb db)
    {
        _db = db;
    }

    public async Task<bool> Handle(
        DeletePhieuCanCommand request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Id))
            return false;

        var entity = await _db.HqPhieuCans
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                ct);

        if (entity == null)
            return false;

        _db.HqPhieuCans.Remove(entity);

        await _db.SaveChangesAsync(ct);

        return true;
    }
}
