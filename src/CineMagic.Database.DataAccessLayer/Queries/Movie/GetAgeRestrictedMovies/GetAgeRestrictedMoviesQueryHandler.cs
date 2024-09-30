using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie.GetAgeRestrictedMovies
{
    public class GetAgeRestrictedMoviesQueryHandler : IRequestHandler<GetAgeRestrictedMoviesQuery, Result<IEnumerable<MovieEntity>>>
    {
        private readonly IRepository<MovieEntity> _movieRepository;

        public GetAgeRestrictedMoviesQueryHandler(IRepository<MovieEntity> movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<Result<IEnumerable<MovieEntity>>> Handle(GetAgeRestrictedMoviesQuery request, CancellationToken cancellationToken)
        {
            var movies = await _movieRepository
                     .Where(m => request.MovieIds.Contains(m.Id) &&
                                 m.AgeRating > request.AgeToCheck)                    
                     .ToListAsync(cancellationToken);

            return Result.Ok(movies.AsEnumerable());
        }
    }
}
