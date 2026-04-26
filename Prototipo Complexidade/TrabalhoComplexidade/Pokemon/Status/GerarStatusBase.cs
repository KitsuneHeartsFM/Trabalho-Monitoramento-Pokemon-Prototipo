public class GerarStatusBase
{
    /// <summary>
    /// Função que usa de um switch case para retornar
    /// os status base de uma espécie de pokemon
    /// 
    /// Sua complexidade é de O(1), visto que ela faz apenas
    /// uma consulta para retornar o objeto do tipo StatusBase
    /// </summary>
    /// <param name="especie"> Parâmetro do tipo Especie que
    /// dá entrada ao tipo de Pokemon a ser lido </param>
    /// <returns> Um objeto do tipo StatusBase com os valores de
    /// status base do Pokemon em questão </returns>
    public static StatusBase? ObterStatus(Especie especie)
    {
        return especie switch
        {
            // Retorno Status Venusauro
            Especie.VENUSAUR => new StatusBase(80, 82, 83, 100, 100, 80),
            // Retorno Status Charizard
            Especie.CHARIZARD => new StatusBase(78, 84, 78, 109, 85, 100),
            // Retorno Status Blastoise
            Especie.BLASTOISE => new StatusBase(79, 83, 100, 85, 105, 78),
            // Retorno Status Meganium
            Especie.MEGANIUM => new StatusBase(80, 82, 100, 83, 100, 80),
            // Retorno Status Typhlosion
            Especie.TYPHLOSION => new StatusBase(78, 84, 78, 109, 85, 100),
            // Retorno Status Feraligatr
            Especie.FERALIGATR => new StatusBase(85, 105, 100, 79, 83, 78),
            // Retorno Status Sceptile
            Especie.SCEPTILE => new StatusBase(70, 85, 65, 105, 85, 120),
            // Retorno Status Blaziken
            Especie.BLAZIKEN => new StatusBase(80, 120, 70, 110, 70, 80),
            // Retorno Status Swampert
            Especie.SWAMPERT => new StatusBase(100, 110, 90, 85, 90, 60),
            _ => null
        };
    }

    /// <summary>
    /// Função que retorna o valor dos status base do Pokemon já em forma de array
    /// 
    /// Sua complexidade é de O(1) por não acrescentar passo o suficiente para
    /// alterar drasticamente o tempo de execução do mesmo
    /// </summary>
    /// <param name="especie"> O mesmo de ObterStatus() </param>
    /// <returns> Array de ints com os status base do Pokemon </returns>
    public static int[]? ObterStatusArray(Especie especie)
    {
        return ObterStatus(especie)!.toArray();
    }
}