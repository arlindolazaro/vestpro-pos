// VestPro.Infrastructure/Data/MarcaSeeder.cs
using Microsoft.EntityFrameworkCore;
using VestPro.Domain.Entities;
using VestPro.Domain.Enums;

namespace VestPro.Infrastructure.Data;

public static class MarcaSeeder
{
    public static async Task SeedAsync(VestProDbContext context)
    {
        var jaTemSeed = await context.Marcas
            .AnyAsync(m => m.TipoProduto != null);

        if (jaTemSeed) return;

        var marcasSeed = new List<(string Nome, TipoProduto? Tipo)>
        {
            // ── Vestuário ──────────────────────────────────────────────
            ("Abercrombie & Fitch",  TipoProduto.Vestuario),
            ("Aéropostale",          TipoProduto.Vestuario),
            ("American Eagle",       TipoProduto.Vestuario),
            ("Armani Exchange",      TipoProduto.Vestuario),
            ("Asics",                TipoProduto.Vestuario),
            ("Balenciaga",           TipoProduto.Vestuario),
            ("Balmain",              TipoProduto.Vestuario),
            ("Bershka",              TipoProduto.Vestuario),
            ("Billabong",            TipoProduto.Vestuario),
            ("Boss",                 TipoProduto.Vestuario),
            ("Burberry",             TipoProduto.Vestuario),
            ("Calzedonia",           TipoProduto.Vestuario),
            ("Carhartt",             TipoProduto.Vestuario),
            ("Champion",             TipoProduto.Vestuario),
            ("Columbia",             TipoProduto.Vestuario),
            ("Cropp",                TipoProduto.Vestuario),
            ("Decathlon",            TipoProduto.Vestuario),
            ("Desigual",             TipoProduto.Vestuario),
            ("Dickies",              TipoProduto.Vestuario),
            ("Dockers",              TipoProduto.Vestuario),
            ("Ellesse",              TipoProduto.Vestuario),
            ("Emporio Armani",       TipoProduto.Vestuario),
            ("Esprit",               TipoProduto.Vestuario),
            ("Everlast",             TipoProduto.Vestuario),
            ("Fendi",                TipoProduto.Vestuario),
            ("Fila",                 TipoProduto.Vestuario),
            ("Fred Perry",           TipoProduto.Vestuario),
            ("Gant",                 TipoProduto.Vestuario),
            ("Gap",                  TipoProduto.Vestuario),
            ("Giorgio Armani",       TipoProduto.Vestuario),
            ("Gucci",                TipoProduto.Vestuario),
            ("H&M",                  TipoProduto.Vestuario),
            ("Hollister",            TipoProduto.Vestuario),
            ("Jack & Jones",         TipoProduto.Vestuario),
            ("Jordan",               TipoProduto.Vestuario),
            ("Kappa",                TipoProduto.Vestuario),
            ("Lee",                  TipoProduto.Vestuario),
            ("Levi's",               TipoProduto.Vestuario),
            ("Lonsdale",             TipoProduto.Vestuario),
            ("Louis Vuitton",        TipoProduto.Vestuario),
            ("Mango",                TipoProduto.Vestuario),
            ("Massimo Dutti",        TipoProduto.Vestuario),
            ("Michael Kors",         TipoProduto.Vestuario),
            ("Moncler",              TipoProduto.Vestuario),
            ("Napapijri",            TipoProduto.Vestuario),
            ("New Balance",          TipoProduto.Vestuario),
            ("New Yorker",           TipoProduto.Vestuario),
            ("Next",                 TipoProduto.Vestuario),
            ("Nike",                 TipoProduto.Vestuario),
            ("Off-White",            TipoProduto.Vestuario),
            ("Only",                 TipoProduto.Vestuario),
            ("Patagonia",            TipoProduto.Vestuario),
            ("Peak Performance",     TipoProduto.Vestuario),
            ("Pepe Jeans",           TipoProduto.Vestuario),
            ("Primark",              TipoProduto.Vestuario),
            ("Pull&Bear",            TipoProduto.Vestuario),
            ("Puma",                 TipoProduto.Vestuario),
            ("Quiksilver",           TipoProduto.Vestuario),
            ("Reebok",               TipoProduto.Vestuario),
            ("Replay",               TipoProduto.Vestuario),
            ("Rip Curl",             TipoProduto.Vestuario),
            ("Russell Athletic",     TipoProduto.Vestuario),
            ("Sacoor Brothers",      TipoProduto.Vestuario),
            ("Salomon",              TipoProduto.Vestuario),
            ("Shein",                TipoProduto.Vestuario),
            ("Skechers",             TipoProduto.Vestuario),
            ("Springfield",          TipoProduto.Vestuario),
            ("Stone Island",         TipoProduto.Vestuario),
            ("Stradivarius",         TipoProduto.Vestuario),
            ("Superdry",             TipoProduto.Vestuario),
            ("Supreme",              TipoProduto.Vestuario),
            ("The North Face",       TipoProduto.Vestuario),
            ("Timberland",           TipoProduto.Vestuario),
            ("Tom Tailor",           TipoProduto.Vestuario),
            ("Tommy Jeans",          TipoProduto.Vestuario),
            ("Under Armour",         TipoProduto.Vestuario),
            ("Uniqlo",               TipoProduto.Vestuario),
            ("Valentino",            TipoProduto.Vestuario),
            ("Vans",                 TipoProduto.Vestuario),
            ("Versace Jeans Couture",TipoProduto.Vestuario),
            ("Wrangler",             TipoProduto.Vestuario),
            ("Zara",                 TipoProduto.Vestuario),
            ("Zegna",                TipoProduto.Vestuario),

            // ── Ambos (null = aparece em Vestuário e Perfume) ──────────
            ("Armani",               null),
            ("Calvin Klein",         null),
            ("Chanel",               null),
            ("Dior",                 null),
            ("Dolce & Gabbana",      null),
            ("Givenchy",             null),
            ("Hermès",               null),
            ("Hugo Boss",            null),
            ("Jean Paul Gaultier",   null),
            ("Lacoste",              null),
            ("Montblanc",            null),
            ("Parfois",              null),
            ("Polo Ralph Lauren",    null),
            ("Prada",                null),
            ("Tom Ford",             null),
            ("Tommy Hilfiger",       null),
            ("Versace",              null),
            ("Yves Saint Laurent",   null),

            // ── Apenas Perfume ──────────────────────────────────────────
            ("Azzaro",               TipoProduto.Perfume),
            ("Carolina Herrera",     TipoProduto.Perfume),
            ("Creed",                TipoProduto.Perfume),
            ("Davidoff",             TipoProduto.Perfume),
            ("Issey Miyake",         TipoProduto.Perfume),
            ("Paco Rabanne",         TipoProduto.Perfume),
            ("Thierry Mugler",       TipoProduto.Perfume),
        };

        var marcasExistentes = await context.Marcas.ToListAsync();

        foreach (var (nome, tipo) in marcasSeed)
        {
            var existente = marcasExistentes
                .FirstOrDefault(m => m.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));

            if (existente is not null)
            {
                // Actualiza o tipo na marca que já existe
                existente.TipoProduto = tipo;
            }
            else
            {
                // Insere marca nova (só as que não estavam na BD)
                context.Marcas.Add(new Marca { Nome = nome, TipoProduto = tipo });
            }
        }

        await context.SaveChangesAsync();
    }
}