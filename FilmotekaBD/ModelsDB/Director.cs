using System;
using System.Collections.Generic;

namespace FilmotekaBD.ModelsDB;

public partial class Director
{
    public int DirectorId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly? BirthDate { get; set; }

    public string? Country { get; set; }
    public string FullName => $"{FirstName} {LastName}";

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
