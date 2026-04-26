public abstract class Tela(GerenciadorTelas gerenciador)
{
    protected GerenciadorTelas gerenciador = gerenciador;

    public abstract void Atualizar();
    public abstract void Desenhar();
}