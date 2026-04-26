public interface IArmazenamento
{
    bool Adicionar(Pokemon pokemon);
    Pokemon? Remover(int posicao);
    Pokemon? Obter(int posicao);
    bool InserirEmPosicao(Pokemon pokemon, int posicao);
    void Trocar(int pos1, int pos2);
    Pokemon[]? Listar();
    int Quantidade();
}