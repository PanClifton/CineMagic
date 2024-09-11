using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer;

public record DataRequest<TResponse> : IRequest<TResponse>;

