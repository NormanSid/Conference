using System;
using System.Collections.Generic;

namespace Conference;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Organization { get; set; } = null!;

    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
