using System;
using System.Collections.Generic;
using System.Text;

namespace Movies.Contracts.Requests
{
    internal class UpdateMovieRequest
    {
        public required string Title { get; init; }
        public required int YearOfRelease { get; init; }
        public required IEnumerable<string> Genres { get; init; } = Enumerable.Empty<string>();
    }
}
