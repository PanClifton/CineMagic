using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie
{
    public sealed class MovieAddGenresCommandHandler : IRequestHandler<MovieAddGenresCommand, Result<Unit>>
    {
        private readonly IRepository<MovieEntity> _movieRepository;
        private readonly IRepository<GenreEntity> _genreRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MovieAddGenresCommandHandler(IRepository<MovieEntity> movieRepository, IUnitOfWork unitOfWork, IRepository<GenreEntity> genreRepository)
        {
            _movieRepository = movieRepository;
            _unitOfWork = unitOfWork;
            _genreRepository = genreRepository;
        }

        public async Task<Result<Unit>> Handle(MovieAddGenresCommand request, CancellationToken cancellationToken)
        {
            var movie = await _movieRepository.GetByIdAsync(request.MovieId, cancellationToken);
            if (movie is null)
            {
                return Result.Fail("Movie entiy not found.").WithErrorCode(Models.Error.CinerrorCode.NotFound);
            }

            var genres = await _genreRepository.GetByAsync(g => request.GenreIds.Contains(g.Id), cancellationToken).ToListAsync();
            if (genres.Count > 0)
            {
                movie.Genres.AddRange(genres);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Ok(Unit.Value);
        }
    }
}
