using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie
{
    public class GetAllMoviesQueryHandler : IRequestHandler<GetAllMoviesQuery, Result<IEnumerable<MovieEntity>>>
    {
        private readonly IRepository<MovieEntity> _movieRepository;

        public GetAllMoviesQueryHandler(IRepository<MovieEntity> movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<Result<IEnumerable<MovieEntity>>> Handle(GetAllMoviesQuery request, CancellationToken cancellationToken)
        {
            var movies = _movieRepository.GetByAsync(x => 1 == 1, cancellationToken).AsEnumerable();
            return Result.Ok(movies);
        }
    }
}
