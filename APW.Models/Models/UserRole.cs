using APW.Models.Entities;
using System;
using System.Collections.Generic;

namespace APW.Models;

public partial class UserRole : IEntity
{
    public decimal? Id { get; set; }

    public decimal? RoldId { get; set; }

    public decimal? UserId { get; set; }
}
