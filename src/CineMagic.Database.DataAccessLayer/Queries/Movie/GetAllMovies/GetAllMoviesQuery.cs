using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie;

public sealed record GetAllMoviesQuery() : QueryRequest<Result<IEnumerable<MovieEntity>>>;
