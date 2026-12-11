using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelListing.Api.Domain;

public class ApplicationUser : IdentityUser //inherits from IdentityUser class which is the default table for users in Identity framework
{
    //properties //extension of the default table
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } =  string.Empty;

    [NotMapped] //ignored by the database
    public string FullName => $"{LastName} {FirstName}";
}
//public class ApplicationRole : IdentityRole
//{
//    //properties //extension of the default table
//    public string Description { get; set; } = string.Empty;
//}