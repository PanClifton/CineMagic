using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById
{
    public sealed class GetMovieByIdQueryHandler : IRequestHandler<GetMovieByIdQuery, Result<MovieEntity>>
    {
        private readonly IRepository<MovieEntity> _movieRepository;

        public GetMovieByIdQueryHandler(IRepository<MovieEntity> movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<Result<MovieEntity>> Handle(GetMovieByIdQuery request, CancellationToken cancellationToken)
        {
            var movie = await _movieRepository
                                .Where(m => m.Id == request.MovieId, cancellationToken)
                                .Include(x => x.Genres)
                                .FirstOrDefaultAsync();

            if (movie is null)
            {
                return Result.Fail("Movie not found.")
                             .WithErrorCode(CinerrorCode.NotFound);
            }

            return Result.Ok(movie);
        }
    }
}
