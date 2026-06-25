using MassTransit;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Common.Interfaces.Persistence;
using StudentManagement.Domain.Common;
using StudentManagement.Infrastructure.Persistence;

namespace StudentManagement.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly IPublishEndpoint _publishEndpoint;

    public UnitOfWork(AppDbContext context, IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = _context.ChangeTracker
            .Entries<BaseEntity>()
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();

        await _context.SaveChangesAsync(cancellationToken);

        foreach (var domainEvent in domainEvents)
        {
            await _publishEndpoint.Publish(domainEvent, domainEvent.GetType(), cancellationToken);
        }

        foreach (var entityEntry in _context.ChangeTracker.Entries<BaseEntity>())
        {
            entityEntry.Entity.ClearDomainEvents();
        }
    }
}