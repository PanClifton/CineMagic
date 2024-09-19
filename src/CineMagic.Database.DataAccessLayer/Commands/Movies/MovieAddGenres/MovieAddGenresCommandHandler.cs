using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie
{
    public sealed class MovieAddGenresCommandHandler : IRequestHandler<MovieAddGenresCommand, Result<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<MovieEntity> _movieRepository;
        private readonly IRepository<GenreEntity> _genreRepository;     

        public MovieAddGenresCommandHandler(IUnitOfWork unitOfWork, IRepository<MovieEntity> movieRepository, IRepository<GenreEntity> genreRepository)
        {
            _movieRepository = movieRepository;
            _unitOfWork = unitOfWork;
            _genreRepository = genreRepository;
        }

        public async Task<Result<Unit>> Handle(MovieAddGenresCommand request, CancellationToken cancellationToken)
        {
            var movie = await _movieRepository
                                .GetByAsync(x => x.Id == request.MovieId, cancellationToken)
                                .Include(x => x.Genres)
                                .FirstOrDefaultAsync();

            if (movie is null)
            {
                return Result.Fail("Movie entiy not found.")
                        .WithErrorCode(CinerrorCode.NotFound);
            }

            var genres = await _genreRepository.GetByAsync(g => request.GenreIds.Contains(g.Id), cancellationToken).ToListAsync();
            if (genres.Count > 0)
            {
                movie.Genres.AddRange(genres);
            }

            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
