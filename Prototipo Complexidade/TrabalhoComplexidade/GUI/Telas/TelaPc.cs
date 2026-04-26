using Raylib_cs;

public class TelaPc : Tela
{
    private Processamento processamento;
    private int selecionado = 0;

    public TelaPc(GerenciadorTelas gerenciador) : base(gerenciador)
    {
        processamento = new();
    }

    public override void Atualizar()
    {
        int total = gerenciador.Sistema.Pc.Quantidade();

        if (total > 0)
        {
            if (Raylib.IsKeyPressed(KeyboardKey.Down))
                selecionado = (selecionado + 1) % total;

            if (Raylib.IsKeyPressed(KeyboardKey.Up))
                selecionado = (selecionado - 1 + total) % total;
            
            if (Raylib.IsKeyPressed(KeyboardKey.Enter))
            {
                gerenciador.Sistema.RetirarProTime(selecionado);

                if (selecionado >= gerenciador.Sistema.Pc.Quantidade())
                    selecionado--;
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Backspace))
            gerenciador.DefinirTela(new TelaInicio(gerenciador));
        
        if (Raylib.IsKeyPressed(KeyboardKey.O))
            processamento.OrdenarPorNivel(gerenciador.Sistema.Pc);
    }

    public override void Desenhar()
    {
        Raylib.ClearBackground(Color.DarkGreen);

        Raylib.DrawText($"PC ({gerenciador.Sistema.Pc.Quantidade()} Pokemons Armazenados)", 175, 32, 30, Color.White);
        Raylib.DrawText($"O - Ordenar o Pc por nível", 25, 90, 20, Color.Yellow);
        Raylib.DrawText($"Enter - Enviar Pokemon para o Time", 400, 90, 20, Color.Yellow);
        Raylib.DrawText($"Setas Up e Down - Selecionar Pokemon", 200, 120, 20, Color.Yellow);
        Raylib.DrawText("Backspace - Voltar", 300, 500, 20, Color.Red);

        var lista = gerenciador.Sistema.Pc?.Listar();

        for (int i = 0; i< lista?.Length; i++)
        {
            Pokemon p = lista[i];

            int y = 180 + i * 40;

            if (i == selecionado)
            {
                Raylib.DrawRectangle(90, y - 8, 690, 35, Color.Black);
                Raylib.DrawText("> ", 70, y, 20, Color.Yellow);
            }

            var texto =
            $"[{i + 1}] ID: {p.Id} {p.Especie}" +
            $" Lvl: {p.Nivel} Amizade {p.Amizade}" +
            $" Tipo: {p.GetTipos()}";

            Raylib.DrawText(texto, 100, y, 20, Color.White);
        }

        if (lista?.Length == 0)
            Raylib.DrawText("PC Vazio!", 300, 250, 20, Color.Gray);
    }
}