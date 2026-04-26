using Raylib_cs;

public class TelaTime : Tela
{
    private Processamento processamento;
    private int selecionado = 0;

    public TelaTime(GerenciadorTelas gerenciador) : base(gerenciador)
    {
        processamento = new();
    }

    public override void Atualizar()
    {
        int total = gerenciador.Sistema.Time.Quantidade();

        if (total > 0)
        {
            if (Raylib.IsKeyPressed(KeyboardKey.Down))
                selecionado = (selecionado + 1) % total;

            if (Raylib.IsKeyPressed(KeyboardKey.Up))
                selecionado = (selecionado - 1 + total) % total;
            
            if (Raylib.IsKeyPressed(KeyboardKey.Enter))
            {
                gerenciador.Sistema.DepositarNoPC(selecionado);

                if (selecionado >= gerenciador.Sistema.Time.Quantidade())
                    selecionado--;
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.O))
            processamento.OrdenarPorNivel(gerenciador.Sistema.Time);

        if (Raylib.IsKeyPressed(KeyboardKey.Backspace))
            gerenciador.DefinirTela(new TelaInicio(gerenciador));
    }

    public override void Desenhar()
    {
        Raylib.ClearBackground(Color.DarkBlue);

        Raylib.DrawText($"TIME ({gerenciador.Sistema.Time.Quantidade()} Pokemons)", 250, 32, 30, Color.White);
        Raylib.DrawText($"O - Ordenar o time por nível", 25, 90, 20, Color.Green);
        Raylib.DrawText($"Enter - Enviar Pokemon para o Pc", 425, 90, 20, Color.Green);
        Raylib.DrawText($"Setas Up e Down - Selecionar Pokemon", 200, 120, 20, Color.Green);
        Raylib.DrawText("Backscape - Voltar", 250, 500, 20, Color.Red);

        var lista = gerenciador.Sistema.Time?.Listar();

        for (int i = 0; i< lista?.Length; i++)
        {
            Pokemon p = lista[i];

            int y = 180 + i * 40;

            if (i == selecionado)
            {
                Raylib.DrawRectangle(90, y - 8, 690, 35, Color.Black);
                Raylib.DrawText("> ", 70, y, 20, Color.Green);
            }

            var texto =
            $"[{i + 1}] ID: {p.Id} {p.Especie}" +
            $" Lvl: {p.Nivel} Amizade {p.Amizade}" +
            $" Tipo: {p.GetTipos()}";

            Raylib.DrawText(texto, 100, y, 20, Color.White);
        }

        if (lista?.Length == 0)
            Raylib.DrawText("Time Vazio!", 300, 250, 20, Color.Gray);
    }
}