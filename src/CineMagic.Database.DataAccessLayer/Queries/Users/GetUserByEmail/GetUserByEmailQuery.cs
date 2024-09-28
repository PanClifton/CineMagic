using CineMagic.Common.StrongTypes;
using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer.Queries.Users.GetUserByEmail;

public sealed record GetUserByEmailQuery(Email Email) : IQueryRequest<Result<UserEntity>>;
