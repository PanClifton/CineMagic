using FluentResults;
using MediatR;
namespace CineMagic.Database.DataAccessLayer.Requests;

public record CommandRequest : DataRequest<Result<Unit>>;

