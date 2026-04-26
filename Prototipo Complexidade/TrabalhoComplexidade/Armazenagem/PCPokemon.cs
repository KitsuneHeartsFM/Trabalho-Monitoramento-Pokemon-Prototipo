public class PCPokemon : IArmazenamento
{
    private Pokemon[] pc;
    private int quant;

    public PCPokemon(int tamanho = 10)
    {
        pc = new Pokemon[tamanho];
        quant = 0;
    }

    private void Redimensionar()
    {
        int novoTamanho = pc.Length * 2;
        var novoPC = new Pokemon[novoTamanho];

        for (int i = 0; i < quant; i++)
        {
            novoPC[i] = pc[i];
        }

        pc = novoPC;
    }

    public bool Adicionar(Pokemon pokemon)
    {
        if (quant >= pc.Length)
            Redimensionar();

        pc[quant] = pokemon;
        quant++;

        return true;
    }

    public Pokemon? Remover(int posicao)
    {
        if (posicao < 0 || posicao >= quant) 
            return null;
        
        Pokemon removido = pc[posicao];

        for (int i = 0; i < quant - 1; i++)
        {
            pc[i] = pc[i+1];
        }

        pc[quant - 1] = null!;
        quant--;

        return removido;
    }

    public Pokemon? Obter(int posicao)
    {
        if (posicao < 0 || posicao >= quant)
            return null;
        
        return pc[posicao];
    }

    public bool InserirEmPosicao(Pokemon pokemon, int posicao)
    {
        if (posicao < 0 || posicao > quant)
            return false;
        
        if (quant >= pc.Length)
            Redimensionar();
        
        for (int i = quant; i > posicao; i--)
            pc[i] = pc[i - 1];
        
        pc[posicao] = pokemon;
        quant++;

        return true;
    }

    public void Trocar(int pos1, int pos2)
    {
        if (pos1 < 0 || pos2 < 0 || pos1 >= quant || pos2 >= quant)
            return;
        
        Pokemon aux = pc[pos1];
        pc[pos1] = pc[pos2];
        pc[pos2] = aux;
    }

    public Pokemon[]? Listar()
    {
        Pokemon[] lista = new Pokemon[quant];

        for (int i = 0; i < quant; i++)
            lista[i] = pc[i];
        
        return lista;
    }

    public int Quantidade()
    {
        return quant;
    }
}