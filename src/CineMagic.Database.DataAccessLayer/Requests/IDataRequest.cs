using MediatR;

namespace CineMagic.Database.DataAccessLayer.Requests;

public interface IDataRequest<TResponse> : IRequest<TResponse>;

