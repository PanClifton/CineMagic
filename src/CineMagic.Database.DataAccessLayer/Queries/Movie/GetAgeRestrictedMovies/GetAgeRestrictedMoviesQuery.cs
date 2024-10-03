using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie.GetAgeRestrictedMovies;

public sealed record GetAgeRestrictedMoviesQuery(int AgeToCheck, Guid[] MovieIds) : IQueryRequest<Result<IEnumerable<MovieEntity>>>;

