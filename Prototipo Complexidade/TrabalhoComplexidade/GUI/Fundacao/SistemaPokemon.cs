public class SistemaPokemon
{
    public TimePokemon Time {get; private set;}
    public PCPokemon Pc {get; private set;}

    public SistemaPokemon()
    {
        Time = new();
        Pc = new();
    }

    private void Limpar()
    {
        while (Time.Quantidade() > 0)
            Time.Remover(0);
        
        while (Pc.Quantidade() > 0)
        {
            Pc.Remover(0);
        }
    }

    public void GerarPokemons(int quantidade)
    {
        Limpar();

        var lista = GerarPokemon.GerarPokemons(quantidade);

        foreach (var p in lista)
        {
            if (Time.Adicionar(p) != true)
                Pc.Adicionar(p);
        }
    }

    public void DepositarNoPC(int posicao)
    {
        var p = Time.Remover(posicao);

        if (p != null)
            Pc.Adicionar(p);
    }

    public void RetirarProTime(int posicao)
    {
        if (Time.Quantidade() > 6)
            return;
        
        var p = Pc.Remover(posicao);

        if (p != null)
            Time.Adicionar(p);
    }

    public void PassagemTempo()
    {
        var timeLista = Time.Listar();
        var pcLista = Pc.Listar();

        for (int i = 0; i < timeLista?.Length; i++)
            timeLista[i].AumentarAmizade(1);

        for (int i = 0; i < pcLista?.Length; i++)
            pcLista[i].DiminuirAmizade(1);
    }
}