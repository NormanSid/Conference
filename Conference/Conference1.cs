using System;
using System.Collections.Generic;

namespace Conference;

public partial class Conference1
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Location { get; set; } = null!;

    public int MaxParticipants { get; set; }

    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
