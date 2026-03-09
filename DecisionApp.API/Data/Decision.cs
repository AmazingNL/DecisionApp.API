using System;
using System.Collections.Generic;

namespace DecisionApp.API.Data;

public partial class Decision
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal MinBudget { get; set; }

    public int RequiresSunnyWeather { get; set; }

    public virtual ICollection<UserChoice> UserChoices { get; set; } = new List<UserChoice>();
}
