using AncestralApp.Models;
using Supabase;
using static Supabase.Postgrest.Constants;

namespace AncestralApp.Services;

public class ClienteService
{
    private readonly Client _client;

    public ClienteService(Client client)
    {
        _client = client;
    }

    public async Task<List<Cliente>> GetAllAsync(CancellationToken ct = default)
    {
        var resp = await _client.From<Cliente>()
            .Select("*")
            //.Where(c => c.Active == true)
            .Order(x => x.NombreCliente, Ordering.Ascending)
            .Get(ct);

        return resp.Models;
    }

    public async Task<List<Cliente>> GetActiveAsync(CancellationToken ct = default)
    {
        var resp = await _client
            .From<Cliente>()
            .Select("*")
            .Where(c => c.Active == true)
            .Order(c => c.NombreCliente!, Ordering.Ascending) // orden por nombre
            .Get(ct);

        return resp.Models ?? new List<Cliente>();
    }
    public async Task<Cliente> InsertAsync(Cliente c, CancellationToken ct = default)
    {
        var resp = await _client
            .From<Cliente>()
            .Insert(c, cancellationToken: ct);

        return resp.Models.First();
    }

    public async Task<Cliente> UpdateAsync(Cliente c, CancellationToken ct = default)
    {
        var resp = await _client
            .From<Cliente>()
            .Update(c, cancellationToken: ct);

        return resp.Models.First();
    }
}
