using FluentResults;
using MediatR;
namespace CineMagic.Database.DataAccessLayer.Requests;

public record ICommandRequest : IDataRequest<Result<Unit>>;

