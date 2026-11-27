using Application.PhieuCans;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace PMS_Tri.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HqPhieuCanController : ControllerBase
{
    private readonly IMediator _mediator;
    public HqPhieuCanController(IMediator mediator) => _mediator = mediator;

    // GET api/HqPhieuCan/GetsPhieuCan?keyword=&tuNgay=&denNgay=&pageIndex=1&pageSize=20
    [HttpGet("GetsPhieuCan")]
    public async Task<IActionResult> Gets(
        string? keyword, DateTime? tuNgay, DateTime? denNgay,
        int pageIndex = 1, int pageSize = 20)
    {
        var result = await _mediator.Send(
            new GetPhieuCanQuery(keyword, tuNgay, denNgay, pageIndex, pageSize));
        return Ok(result);
    }

    
    [HttpGet("GetById")]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        var dto = await _mediator.Send(new GetPhieuCanByIdQuery(id));
        return dto == null ? NotFound() : Ok(dto);
    }

    // POST api/HqPhieuCan
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PhieuCanDto dto)
    {
        var ok = await _mediator.Send(new CreatePhieuCanCommand(dto));
        return ok ? Ok() : BadRequest("Id trống hoặc đã tồn tại.");
    }

    // PUT api/HqPhieuCan
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] PhieuCanDto dto)
    {
        var ok = await _mediator.Send(new UpdatePhieuCanCommand(dto));
        return ok ? Ok() : NotFound();
    }

    // DELETE api/HqPhieuCan?id=...
    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] string id)
    {
        var ok = await _mediator.Send(new DeletePhieuCanCommand(id));
        return ok ? Ok() : NotFound();
    }
}