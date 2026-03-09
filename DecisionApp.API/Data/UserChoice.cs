using System;
using System.Collections.Generic;

namespace DecisionApp.API.Data;

public partial class UserChoice
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public double Budget { get; set; }

    public string Weather { get; set; } = null!;

    public string Mood { get; set; } = null!;

    public int DecisionId { get; set; }

    public virtual Decision Decision { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
