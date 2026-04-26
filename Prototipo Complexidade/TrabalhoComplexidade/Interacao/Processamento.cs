public class Processamento : IProcessar
{
    // d.1
    public void ImprimirLeitura(IArmazenamento armazenamento)
    {
        var lista = armazenamento.Listar();

        foreach (var p in lista!)
            Console.WriteLine($"ID: {p.Id} | Nível: {p.Nivel} | Amizade: {p.Amizade}");
    }

    // d.2
    public void ImprimirLista(IArmazenamento armazenamento)
    {
        var lista = armazenamento.Listar();

        foreach (var p in lista!)
        {
            int[] status = p.Status!.toArray();

            Console.WriteLine($"Pokemon ID {p.Id}");

            Console.WriteLine($"Hp: {status[0]}\nAtk: {status[1]}\nDef: {status[2]}\nSpa: {status[3]}\nSpd: {status[4]}\nSpe: {status[5]}");
        }
    }

    // d.3
    public void OrdenarPorNivel(IArmazenamento armazenamento)
    {
        var lista = armazenamento.Listar();
        int n = lista!.Length;

        for (int i = 0; i < n - 1; i++)
            for (int j = 0; j < n - i - 1; j++)
                if (lista[j].Nivel > lista[j + 1].Nivel)
                {
                    Pokemon aux = lista[j];
                    lista[j] = lista[j + 1];
                    lista[j + 1] = aux;
                }
        
        ReescreverArmazenamento(armazenamento, lista);
    }

    private void ReescreverArmazenamento(IArmazenamento armazenamento, Pokemon[] novaLista)
    {
        int tamanho = armazenamento.Quantidade();

        for (int i = 0; i < tamanho; i++)
            armazenamento.Remover(0);
        
        for (int i = 0; i < novaLista.Length; i++)
            armazenamento.Adicionar(novaLista[i]);
    }
}