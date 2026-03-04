using Grpc.Core;

namespace PokemonGrpcServer.Services;

public class PokemonServiceImpl : PokemonService.PokemonServiceBase
{
    private static readonly List<PokemonData> _pokemons = new()
    {
        new PokemonData { Id = 1,  Name = "Bulbasaur"  },
        new PokemonData { Id = 4,  Name = "Charmander" },
        new PokemonData { Id = 7,  Name = "Squirtle"   },
        new PokemonData { Id = 25, Name = "Pikachu"    },
    };
    
    public override Task<PokemonList> ListPokes(PokemonRequest request, ServerCallContext context)
    {
        var list = new PokemonList();
        list.Pokes.AddRange(_pokemons);
        return Task.FromResult(list);
    }

    public override Task<PokemonData> GetPoke(GetPokeRequest request, ServerCallContext context)
    {
        var pokemon = _pokemons.FirstOrDefault(p => p.Id == request.Id)
                      ?? throw new RpcException(new Status(StatusCode.NotFound, $"Pokemon {request.Id} não encontrado"));

        return Task.FromResult(pokemon);
    }

    public override Task<PokemonData?> GetPokeByName(GetPokeRequestByName request, ServerCallContext context)
    {
        var pokemon = _pokemons.FirstOrDefault(p => p.Name.ToLower() == request.Name.ToLower())
                      ?? throw new RpcException(new Status(StatusCode.NotFound, $"Pokemon {request.Name} não encontrado"));

        return Task.FromResult(pokemon); 
    }

    public override Task<PokemonList> GetPokesByList(GetPokesVinculo request, ServerCallContext context)
    {
        var ids = request.Id.Select(x => x.Id).ToList();

        var list = new PokemonList();
        list.Pokes.AddRange(_pokemons.Where(p => ids.Contains(p.Id)));

        return Task.FromResult(list);
    }
}
