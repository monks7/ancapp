using AncestralApp.Models;
using Supabase;
using static Supabase.Postgrest.Constants;

namespace AncestralApp.Services;

public class TipoPrecioService
{
    private readonly Client _client;
    public TipoPrecioService(Client client) => _client = client;

    public async Task<List<TipoPrecio>> GetAllAsync(CancellationToken ct = default)
    {
        var resp = await _client
            .From<TipoPrecio>()
            .Select("*")
            .Where(y => y.Activo == true)
            .Order(x => x.IdTipoPrecio, Ordering.Ascending)
            .Get(ct);

        return resp.Models;
    }
}
