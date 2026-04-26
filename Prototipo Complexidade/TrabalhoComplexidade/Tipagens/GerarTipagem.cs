public class GerarTipagem
{
    public static Tipos? GetTipoPrimario(Especie especie)
    {
        return especie switch
        {
            Especie.VENUSAUR => Tipos.GRAMA,
            Especie.CHARIZARD => Tipos.FOGO,
            Especie.BLASTOISE => Tipos.AGUA,
            Especie.MEGANIUM => Tipos.GRAMA,
            Especie.TYPHLOSION => Tipos.FOGO,
            Especie.FERALIGATR => Tipos.AGUA,
            Especie.SCEPTILE => Tipos.GRAMA,
            Especie.BLAZIKEN => Tipos.FOGO,
            Especie.SWAMPERT => Tipos.AGUA,
            _ =>  null
        };
    }

    public static Tipos? GetTipoSecundario(Especie especie)
    {
        return especie switch
        {
            Especie.VENUSAUR => Tipos.VENENO,
            Especie.CHARIZARD => Tipos.VOADOR,
            Especie.BLAZIKEN => Tipos.LUTADOR,
            Especie.SWAMPERT => Tipos.TERRA,
            _ => null
        };
    }
}