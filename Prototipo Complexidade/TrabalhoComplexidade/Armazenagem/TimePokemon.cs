public class TimePokemon : IArmazenamento
{
    private Pokemon[] time;
    private int quant;

    public TimePokemon()
    {
        time = new Pokemon[6];
        quant = 0;
    }

    public bool Adicionar(Pokemon pokemon)
    {
        if (quant >= 6)
            return false;

        time[quant] = pokemon;
        quant++;
        return true;
    }

    public Pokemon? Remover(int posicao)
    {
        if (posicao < 0 || posicao >= quant || quant <= 1)
            return null;

        if (quant > 5)
        {
            quant = 5;
        }

        Pokemon removido = time[quant];

        for (int i = posicao; i < quant - 1; i++)
        {
            time[i] = time[i + 1];
        }

        time[quant - 1] = null!;
        quant--;

        return removido;
    }

    public Pokemon? Obter(int posicao)
    {
        if (posicao < 0 || posicao >= quant)
            return null;

        return time[posicao];
    }

    public bool InserirEmPosicao(Pokemon pokemon, int posicao)
    {
        if (quant >= 6 || posicao < 0 || posicao > quant)
            return false;
        
        for (int i = quant; i > quant; i--)
        {
            time[i] = time[i - 1];
        }

        time[posicao] = pokemon;
        quant++;

        return true;
    }

    public void Trocar(int pos1, int pos2)
    {
        if (pos1 < 0 || pos2 < 0 || pos1 >= quant || pos2 >= quant)
            return;
        
        Pokemon aux = time[pos1];
        time[pos1] = time[pos2];
        time[pos2] = aux;
    }

    public Pokemon[]? Listar()
    {
        var lista = new Pokemon[quant];

        for (int i = 0; i < quant; i++)
            lista[i] = time[i];

        return lista;
    }

    public int Quantidade()
    {
        return quant;
    }
}