
using System.Data;
using GuardOps.Web.Data;
using GuardOps.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Services.Clients;

public interface IClientCreationService
{
    Task<Client> CreateAsync(
        Guid companyId,
        Client client,
        CancellationToken cancellationToken = default);
}

public sealed class ClientCreationService : IClientCreationService
{
    private readonly ApplicationDbContext _dbContext;

    public ClientCreationService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Client> CreateAsync(
        Guid companyId,
        Client client,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);

        if (companyId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid company is required.",
                nameof(companyId));
        }

        if (string.IsNullOrWhiteSpace(client.Name))
        {
            throw new ArgumentException(
                "Client name is required.",
                nameof(client));
        }

        // Serializable transaction protects sequence allocation.
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var sequence = await _dbContext.CompanyClientSequences
            .SingleOrDefaultAsync(
                x => x.CompanyId == companyId,
                cancellationToken);

        long allocatedNumber;
        string prefix;

        if (sequence is null)
        {
            // First client for this company.
            prefix = "CL";
            allocatedNumber = 1;

            sequence = new CompanyClientSequence
            {
                CompanyId = companyId,
                Prefix = prefix,
                NextNumber = 2,
                UpdatedAtUtc = DateTime.UtcNow
            };

            _dbContext.CompanyClientSequences.Add(sequence);
        }
        else
        {
            prefix = sequence.Prefix;
            allocatedNumber = sequence.NextNumber;

            sequence.NextNumber++;
            sequence.UpdatedAtUtc = DateTime.UtcNow;
        }

        if (string.IsNullOrWhiteSpace(prefix))
        {
            throw new InvalidOperationException(
                "The company client-number prefix is not configured.");
        }

        // Generate the company-specific client number.
        client.Id = Guid.NewGuid();
        client.CompanyId = companyId;
        client.Company = null!;
        client.ClientNumber = $"{prefix}-{allocatedNumber:D6}";
        client.CreatedAtUtc = DateTime.UtcNow;
        client.UpdatedAtUtc = null;

        // Contacts, locations, documents, and notes are managed separately.
        client.Contacts.Clear();
        client.Locations.Clear();
        client.Documents.Clear();
        client.Notes.Clear();

        _dbContext.Clients.Add(client);

        // Save the sequence update and client together.
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return client;
    }
}
