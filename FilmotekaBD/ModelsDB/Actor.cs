using System;
using System.Collections.Generic;

namespace FilmotekaBD.ModelsDB;

public partial class Actor
{
    public int ActorId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly? BirthDate { get; set; }

    public string? Country { get; set; }
    public string FullName => $"{FirstName} {LastName}";

    public virtual ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}
