using CineMagic.Database.Entities;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie;

public sealed record GetAllMoviesQuery() : IRequest<IEnumerable<MovieEntity>>;
