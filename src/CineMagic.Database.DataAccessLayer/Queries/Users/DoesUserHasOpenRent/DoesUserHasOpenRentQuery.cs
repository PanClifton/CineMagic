using CineMagic.Common.StrongTypes;
using CineMagic.Database.DataAccessLayer.Requests;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer.Queries.Users.DoesUserHasOpenRent;

public record DoesUserHasOpenRentQuery(Email Email)  : IQueryRequest<Result<bool>>;

