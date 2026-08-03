using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace _1._Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code, used to pick measurement units (metric/imperial).
    /// </summary>
    public string? Country { get; set; }

}
