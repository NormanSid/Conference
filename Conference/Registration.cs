using System;
using System.Collections.Generic;

namespace Conference;

public partial class Registration
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ConferenceId { get; set; }

    public DateTime RegisteredAt { get; set; }

    public virtual Conference1 Conference { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
