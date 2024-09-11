using FluentResults;
using MediatR;
namespace CineMagic.Database.DataAccessLayer;

public record CommandRequest() : IRequest<Result<Unit>>;

