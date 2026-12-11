using HotelListing.Api.Application.Contracts;
using HotelListing.Api.Application.DTOs.Hotel;
using HotelListing.Api.Application.Services;
using HotelListing.Api.Common.Constants;
using HotelListing.Api.Common.Models.Filtering;
using HotelListing.Api.Common.Models.Paging;
using HotelListing.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HotelListing.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[EnableRateLimiting("perUsr")]
public class HotelsController(IHotelsServices hotelsServices) : BaseApiController
{
    // GET: api/Hotels
    [HttpGet]
    public async Task<ActionResult<PagedResult<GetHotelsDto>>> GetHotels([FromQuery]PaginationParameteres paginationParameteres, [FromQuery] HotelFilterParameters filters)
    {
        var result = await hotelsServices.GetHotelsAsync(paginationParameteres, filters);
        return ToActionResult(result);
    }

    // GET: api/Hotels/5
    [HttpGet("{id}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<GetHotelDto?>> GetHotel(int id)
    {
        var result = await hotelsServices.GetHotelAsync(id);

        return ToActionResult(result);
    }

    // PUT: api/Hotels/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> PutHotel(int id, UpdateHotelDto hotelDto)
    {
        var result = await hotelsServices.UpdateHotelAsync(id, hotelDto);

        return ToActionResult(result);
    }

    // POST: api/Hotels
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Hotel>> PostHotel(CreateHotelDto hotelDto)
    {
        var result = await hotelsServices.CreateHotelAsync(hotelDto);
        if (!result.IsSuccess) return MapErrorsToResponse(result.Errors);

        return CreatedAtAction(nameof(GetHotel), new { id = result.Value!.Id }, result.Value);
    }

    // DELETE: api/Hotels/5
    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> DeleteHotel(int id)
    {
        var result = await hotelsServices.DeleteHotelAsync(id);

        return ToActionResult(result);
    }

}
