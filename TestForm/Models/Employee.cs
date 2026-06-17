using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TestForm.Models;

public partial class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    public string? FirstName { get; set; }

    [Required]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Phone No is required")]
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Enter valid 10 digit number")]
    public string? PhoneNo { get; set; }

    [Required]
    public string? Gender { get; set; }

    [Required ,EmailAddress]
    public string? Email { get; set; }

    public string? ProfilePicture { get; set; }

    [Required]
    public bool? IsActive { get; set; }

    public virtual ICollection<EmployeeAddress> EmployeeAddresses { get; set; } = new List<EmployeeAddress>();
}
