
using Application.NhanViens;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace PMS_Tri.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class NhanVienDaiThanhController(ISender sender) : ControllerBase
{
    // ==================================
    // 1. GET ALL + SEARCH + PAGING
    // GET: api/NhanVien/GetsDaiThanh
    // ==================================

    [HttpGet]
    public async Task<IActionResult> GetsDaiThanh(
        [FromQuery] string? keyword = null,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await sender.Send(
            new GetNhanVienDaiThanhQuery(
                keyword,
                pageIndex,
                pageSize
            )
        );

        return Ok(result);
    }

    // ==================================
    // 2. GET BY ID
    // GET: api/NhanVien/GetDaiThanhById?maNhanVien=CBKK00091
    // ==================================

    [HttpGet]
    public async Task<IActionResult> GetDaiThanhById(
        [FromQuery] string maNhanVien)
    {
        if (string.IsNullOrWhiteSpace(maNhanVien))
            return BadRequest("Mã nhân viên không được để trống.");

        var result = await sender.Send(
            new GetNhanVienDaiThanhByIdQuery(maNhanVien)
        );

        if (result == null)
            return NotFound("Không tìm thấy nhân viên.");

        return Ok(result);
    }

    // ==================================
    // 3. CREATE
    // POST: api/NhanVien/CreateDaiThanh
    // ==================================

    [HttpPost]
    public async Task<IActionResult> CreateDaiThanh(
        [FromBody] CreateNhanVienDaiThanhCommand request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await sender.Send(request);

        if (!result)
            return Conflict("Mã nhân viên trống hoặc đã tồn tại.");

        return Ok(new
        {
            Success = true,
            Message = "Thêm nhân viên thành công."
        });
    }

    // ==================================
    // 4. UPDATE
    // PUT: api/NhanVien/UpdateDaiThanh
    // ==================================

    [HttpPut]
    public async Task<IActionResult> UpdateDaiThanh(
        [FromBody] UpdateNhanVienDaiThanhCommand request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await sender.Send(request);

        if (!result)
            return NotFound("Không tìm thấy nhân viên.");

        return Ok(new
        {
            Success = true,
            Message = "Cập nhật nhân viên thành công."
        });
    }

    // ==================================
    // 5. DELETE
    // DELETE: api/NhanVien/DeleteDaiThanh?maNhanVien=CBKK00091
    // ==================================

    [HttpDelete]
    public async Task<IActionResult> DeleteDaiThanh(
        [FromQuery] string maNhanVien)
    {
        if (string.IsNullOrWhiteSpace(maNhanVien))
            return BadRequest("Mã nhân viên không được để trống.");

        var result = await sender.Send(
            new DeleteNhanVienDaiThanhCommand(maNhanVien)
        );

        if (!result)
            return NotFound("Không tìm thấy nhân viên.");

        return Ok(new
        {
            Success = true,
            Message = "Xóa nhân viên thành công."
        });
    }
}
