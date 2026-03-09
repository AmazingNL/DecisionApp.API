using System;
using System.Collections.Generic;

namespace DecisionApp.API.Data;

public partial class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int Age { get; set; }

    public int IsStudent { get; set; }

    public virtual ICollection<UserChoice> UserChoices { get; set; } = new List<UserChoice>();
}
