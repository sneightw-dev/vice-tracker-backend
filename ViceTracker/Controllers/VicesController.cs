using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using ViceTracker.Dtos;
using ViceTracker.Models;

[ApiController]
[Route("api/[controller]")]
public class VicesController : ControllerBase
{
    private readonly AppDb _db;
    private string UserId => User.FindFirstValue("userId") ?? string.Empty;
    public VicesController(AppDb db)
    {
        _db = db;
    }

    [HttpGet("vices")]
    public async Task<IActionResult> GetVices()
    {
        if (!IsUserAuthenticated()) return Unauthorized("User is not authenticated.");

        var vices = await _db.UserVices
            .Where(v => v.UserId == UserId)
            .Include(v => v.relapses)
            .ToListAsync();

        return Ok(vices);
    }

    [HttpPost("vices")]
    public async Task<IActionResult> AddViceTrack([FromBody] CreateUserViceDto createUserViceDto)
    {
        if (!IsUserAuthenticated()) return Unauthorized("User is not authenticated.");

        var existingVice = await _db.UserVices
            .FirstOrDefaultAsync(v => v.UserId == UserId && v.Type == createUserViceDto.Type);

        if (existingVice != null)
            return BadRequest("Vice already added");

        var newViceTrack = new UserVice(UserId, createUserViceDto.Type, createUserViceDto.StartedAt, createUserViceDto.OtherName);

        _db.Add(newViceTrack);
        await _db.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("vices/restart")]
    public async Task<IActionResult> RestartViceTrack([FromBody] RestartViceDto restartDto)
    {
        if (!IsUserAuthenticated()) return Unauthorized("User is not authenticated.");

        var userVice = await _db.UserVices.Where(v => v.UserId == UserId
            && v.Type == restartDto.Type)
            .FirstOrDefaultAsync();

        if (userVice == null) { return BadRequest("Couldn't find userVice"); };

        userVice.TrackingStart = DateTime.Now;

        await _db.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("vices/{viceType}")]
    public async Task<IActionResult> DeleteViceTrack(string viceType)
    {
        if (!IsUserAuthenticated()) return Unauthorized("User is not authenticated.");

        var userVice = await _db.UserVices.Where(v => v.UserId == UserId
            && v.Type.ToString("g") == viceType)
            .FirstOrDefaultAsync();
        if (userVice == null) { return NotFound(); }

        _db.Remove(userVice);

        await _db.SaveChangesAsync();

        return Ok();
    }

    [HttpGet("relapses")]
    public async Task<IActionResult> GetRelapses()
    {
        if (!IsUserAuthenticated()) return Unauthorized("User is not authenticated.");

        var relapses = await _db.UserVices
            .Where(v => v.UserId == UserId)
            .Include(v => v.relapses)
            .SelectMany(v => v.relapses)
            .ToListAsync();

        return Ok(relapses);
    }

    [HttpPost("relapses")]
    public async Task<IActionResult> AddRelapse([FromBody] RelapseDto relapseDto)
    {
        if (!IsUserAuthenticated()) return Unauthorized("User is not authenticated.");

        var viceTracked = await _db.UserVices
            .Where(v => v.UserId == UserId && v.Type == relapseDto.Type)
            .Include(v => v.relapses)
            .FirstOrDefaultAsync();

        if(viceTracked == null) { return BadRequest("Couldn't find userVice."); };

        viceTracked.relapses.Add(new RelapseRecord(viceTracked, relapseDto.Motive));

        await _db.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("relapses/{relapseId}")]
    public async Task<IActionResult> RemoveRelapse(string relapseId)
    {
        if (!IsUserAuthenticated()) return Unauthorized("User is not authenticated.");

        var relapse = await _db.Relapses
            .Include(r => r.UserVice)
            .Where(r => r.Id == relapseId && r.UserVice.UserId == UserId)
            .FirstOrDefaultAsync();

        if (relapse == null) { return BadRequest("Couldn't find relapse."); };

        _db.Relapses.Remove(relapse);

        await _db.SaveChangesAsync();

        return Ok();
    }

    bool IsUserAuthenticated() => !string.IsNullOrEmpty(UserId);
}