using System;
using System.Collections.Generic;
using System.Text;

namespace Movies.Contracts.Responses
{
    public class MoviesResponse
    {
        public IEnumerable<MoviesResponse> Items { get; init; } = Enumerable.Empty<MoviesResponse>();
    }
}
