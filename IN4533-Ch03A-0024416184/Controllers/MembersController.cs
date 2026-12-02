using System.ComponentModel.DataAnnotations;
using EduHub.Api.Dtos;
using EduHub.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _members;
    public MembersController(IMemberService members) => _members = members;

    /// <summary>Lấy danh sách thành viên theo trang.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MemberDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<MemberDto>>> GetAll(
        [FromQuery, Range(1, 10_000)] int page = 1,
        [FromQuery, Range(1, 100)] int size = 10)
        => Ok(await _members.GetAllAsync(page, size));

    /// <summary>Lấy thông tin một thành viên theo mã.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<MemberDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MemberDto>> GetById(int id)
    {
        var dto = await _members.GetAsync(id);
        return dto is null
            ? Problem(title: "Not Found", detail: $"Không tìm thấy thành viên có mã {id}.", statusCode: StatusCodes.Status404NotFound)
            : Ok(dto);
    }

    /// <summary>Tạo mới một thành viên.</summary>
    [HttpPost]
    [ProducesResponseType<MemberDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateMemberRequest request)
        => this.ToActionResult(await _members.CreateAsync(request),
            dto => CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
}
