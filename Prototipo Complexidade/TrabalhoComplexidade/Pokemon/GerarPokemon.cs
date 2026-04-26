public class GerarPokemon
{
    private static Random random = new();
    private static int contId = 1;

    public static Pokemon GerarPokemonAleatorio()
    {
        Array especieColetivo = Enum.GetValues(typeof(Especie));
        Especie especie = (Especie)especieColetivo.GetValue(random.Next(especieColetivo.Length))!;

        StatusBase status = GerarStatusBase.ObterStatus(especie)!;

        Tipos tipoPrimario = (Tipos)GerarTipagem.GetTipoPrimario(especie)!;
        Tipos? tipoSecundario = (Tipos?)GerarTipagem.GetTipoSecundario(especie)!;

        int nivel = random.Next(36, 101);
        int amizade = random.Next(0, 256);

        return new Pokemon(contId++, especie, tipoPrimario, tipoSecundario, nivel, amizade);
    }

    public static Pokemon[] GerarPokemons(int quantidade)
    {
        var lista = new Pokemon[quantidade];

        for (int i = 0; i < quantidade; i++)
        {
            lista[i] = GerarPokemonAleatorio();
        }

        return lista;
    }
}