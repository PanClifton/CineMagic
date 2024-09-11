using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Requests;

public record DataRequest<TResponse> : IRequest<TResponse>;

