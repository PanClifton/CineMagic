using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById;

public sealed record GetMovieByIdQuery(Guid MovieId) : IQueryRequest<Result<MovieEntity>>;
