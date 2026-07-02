using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace _1._Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }

}
