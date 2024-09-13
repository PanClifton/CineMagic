using FluentResults;
using MediatR;

namespace CineMagic.Api.Application;

public interface IApiRequest<TResponseContent> : IRequest<Result<TResponseContent>>
{
}
