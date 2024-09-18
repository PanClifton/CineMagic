using CineMagic.Database.Context;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CineMagic.Database.UnitOfWork
{
    internal sealed class UnitOfWork : IUnitOfWork
    {
        private readonly CineMagicContext _context;
        private readonly ILogger<UnitOfWork> _logger;

        public UnitOfWork(CineMagicContext context, ILogger<UnitOfWork> logger = null)
        {
            _context = context;
            _logger = logger;
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken)
        {
            await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken)
        {
            await _context.Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken)
        {
            await _context.Database.RollbackTransactionAsync(cancellationToken);
        }

        public async Task<Result<Unit>> SaveChangesAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Exception thrown on save changes.");
                return Result
                        .Fail("Exception thrown on save changes.")
                        .WithErrorCode(CinerrorCode.InternalError);
            }

            return Result.Ok(Unit.Value);
        }
    }
}
