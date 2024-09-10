using MediatR;
namespace CineMagic.Database.DataAccessLayer;

public record QueryRequest<TResponse>() : IRequest<TResponse>;

