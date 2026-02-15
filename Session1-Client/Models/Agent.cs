using System;
using System.Collections.Generic;

namespace Session1_Client.Models;

public partial class Agent
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string MiddleName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? DealShare { get; set; }
}
