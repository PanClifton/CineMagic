using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById
{
    public class GetMovieByIdQueryHandler : IRequestHandler<GetMovieByIdQuery, Result<MovieEntity>>
    {
        private readonly IRepository<MovieEntity> _movieRepository;

        public GetMovieByIdQueryHandler(IRepository<MovieEntity> movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<Result<MovieEntity>> Handle(GetMovieByIdQuery request, CancellationToken cancellationToken)
        {
            var movies = await _movieRepository.GetByIdAsync(request.MovieId, cancellationToken);
            return Result.Ok(movies);
        }
    }
}
