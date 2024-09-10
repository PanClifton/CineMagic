using CineMagic.Database.Entities;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Queries.Movie
{
    public class GetAllMoviesQueryHandler : IRequestHandler<GetAllMoviesQuery, IEnumerable<MovieEntity>>
    {
        public Task<IEnumerable<MovieEntity>> Handle(GetAllMoviesQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
