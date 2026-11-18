using HotelListing.Api.Constants;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using HotelListing.Api.Results;
using HotelListing.Api.Contracts;

namespace HotelListing.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous] // AllowAnonymous attribute allows unauthenticated users to access this endpoint. This is important for registration and login endpoints, as users will not be authenticated yet.
public class AuthController(IUsersService usersService) : BaseApiController
{
    
    [HttpPost("register")] // POST api/auth/register
    public async Task<ActionResult<RegisteredUserDto>> Register(RegisterUserDto registerUserDto)
    {
        #region Old method when using userManager instead of IUsersService
        //var user = new ApplicationUser
        //{
        //    Email = registerUserDto.Email,
        //    FirstName = registerUserDto.FirstName,
        //    LastName = registerUserDto.LastName,
        //    UserName = registerUserDto.Email
        //};

        //var result = await userManager.CreateAsync(user, registerUserDto.Password); // CreateAsync method creates a new user in the database with the specified password. It returns an IdentityResult object that indicates whether the operation was successful or not.
        //if (!result.Succeeded)
        //{
        //    var errors = result.Errors.Select(e => new Error(ErrorCodes.BadRequest, e.Description)).ToArray();
        //    return MapErrorsToResponse(errors); // MapErrorsToResponse method maps the IdentityResult errors to a proper HTTP response. It returns a BadRequest response with the error descriptions.
        //}
        ////Maybe: send confirmation email here
        //return Ok( new {message = "User registered successfully"});
        #endregion

        var result = await usersService.RegisterAsync(registerUserDto);
        return ToActionResult(result);
    }

    [HttpPost("login")] // POST api/auth/login
    public async Task<ActionResult<string>> Login(LoginUserDto loginUserDto)
    {
        #region Old method when using userManager instead of IUsersService

        //var user = await userManager.FindByEmailAsync(loginUserDto.Email); // FindByEmailAsync method finds a user by their email address. It returns the user if found, or null if not found.
        //if (user == null)
        //{
        //    return Unauthorized( new { message = "Invalid credentials" });
        //}

        //var isPasswordValid = await userManager.CheckPasswordAsync(user, loginUserDto.Password); // CheckPasswordAsync method checks if the provided password is valid for the specified user. It returns true if the password is valid, or false if not.
        //if(!isPasswordValid)
        //{
        //    return Unauthorized(new { message = "Invalid credentials" });
        //}
        //return Ok(new { message = "Login successful" });

        #endregion

        var result = await usersService.LoignAsync(loginUserDto);
        return ToActionResult(result);
    }
}
