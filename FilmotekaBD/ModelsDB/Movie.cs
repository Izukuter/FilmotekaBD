using System;
using System.Collections.Generic;

namespace FilmotekaBD.ModelsDB;

public partial class Movie
{
    public int MovieId { get; set; }

    public string Title { get; set; } = null!;

    public int? ReleaseYear { get; set; }

    public int? DurationMinutes { get; set; }

    public string? Description { get; set; }

    public int? DirectorId { get; set; }

    public decimal? Rating { get; set; }

    public virtual Director? Director { get; set; }

    public virtual ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
