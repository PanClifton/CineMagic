using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer.Queries.Users.DoesUserHasOpenRent;

public record DoesUserHasOpenRentQuery(Guid UserId)  : IQueryRequest<Result<bool>>;

