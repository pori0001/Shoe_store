using System;
using System.Collections.Generic;

namespace ShoeStoreApp.Models;

public partial class User
{
    public int IdUser { get; set; }

    public int IdRoleFk { get; set; }

    public string SecondName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? Surname { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual Role IdRoleFkNavigation { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
