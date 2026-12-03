using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ComputahUsahs.Models;

/// <summary>
/// Class for users; Identity user provides properties for id (string not int), username, email, password hash, phone #, etc.
/// </summary>
public class User : IdentityUser
{
    /// <summary>
    /// First name of the user
    /// </summary>
    [Required, StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Last name of the user
    /// </summary>
    [Required, StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// User's full name; FirstName + LastName
    /// </summary>
    [NotMapped]
    public string FullName =>
    string.IsNullOrWhiteSpace(FirstName) && string.IsNullOrWhiteSpace(LastName)
        ? UserName ?? string.Empty
        : $"{FirstName} {LastName}".Trim();
}