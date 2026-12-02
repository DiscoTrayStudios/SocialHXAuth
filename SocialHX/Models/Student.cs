using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SocialHX.Models;

public class Student
{
    [Key]
    [Required]
    public required string Email { get; set; }
    [Required]
    [Display(Name = "First name")]
    public required string FirstName { get; set; }
    [Required]
    [Display(Name = "Last name")]
    public required string LastName { get; set; }
    [Required]
    public required int Year { get; set; }
}
