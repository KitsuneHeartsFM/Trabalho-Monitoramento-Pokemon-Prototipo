public class GerenciadorTelas
{
    private Tela? telaAtual;
    public SistemaPokemon Sistema {get; private set;}

    public GerenciadorTelas()
    {
        Sistema = new();
    }

    public void DefinirTela(Tela novaTela)
    {
        telaAtual = novaTela;
    }

    public void Atualizar()
    {
        telaAtual?.Atualizar();
    }

    public void Desenhar()
    {
        telaAtual?.Desenhar();
    }
}