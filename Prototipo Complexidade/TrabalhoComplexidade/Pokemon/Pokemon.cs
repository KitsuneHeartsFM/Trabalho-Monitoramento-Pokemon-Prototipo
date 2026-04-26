public class Pokemon
{
    public int Id {get; private set;}
    public Especie Especie {get; private set;}
    public Tipos TipoPrimario {get; private set;}
    public Tipos? TipoSecundario {get; private set;}
    public int Nivel {get; private set;}
    public int Amizade {get; private set;}
    public StatusBase? Status {get; private set;}

    public Pokemon(int id, Especie especie, Tipos tipoPrimario, Tipos? tipoSecundario, int nivel, int amizade)
    {
        if (tipoPrimario != tipoSecundario)
        {
            Id = id;
            Especie = especie;
            TipoPrimario = tipoPrimario;
            TipoSecundario = tipoSecundario;
            Nivel = Clamp(nivel, 1, 100);
            Amizade = Clamp(amizade, 0, 255);
            Status = GerarStatusBase.ObterStatus(Especie);
        } 
        else
        {
            throw new InvalidTypingException();
        }
    }

    private int Clamp(int valor, int min, int max)
    {
        if (valor < min)
            return min;
        if (valor > max)
            return max;
        return valor;
    }

    public void AumentarNivel(int quantidade)
    {
        if (quantidade <= 0) 
            return;

        Nivel += quantidade;

        if (Nivel > 100) 
            Nivel = 100;
    }
    public void AumentarAmizade(int quantidade)
    {
        if (quantidade <= 0)
            return;
        
        Amizade += quantidade;

        if (Amizade > 255)
            Amizade = 255;
    }

    public void DiminuirAmizade(int quantidade)
    {
        if (quantidade <= 0)
            return;
        
        Amizade -= quantidade;

        if (Amizade < 0)
            Amizade = 0;
    }

    public string GetTipos()
    {
        if (TipoSecundario == null)
            return TipoPrimario.ToString();
        
        return $"{TipoPrimario}/{TipoSecundario}";
    }
}