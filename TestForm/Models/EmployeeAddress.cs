using System;
using System.Collections.Generic;

namespace TestForm.Models;

public partial class EmployeeAddress
{
    public int Id { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public int? EmployeeId { get; set; }

    public virtual Employee? Employee { get; set; }
}
