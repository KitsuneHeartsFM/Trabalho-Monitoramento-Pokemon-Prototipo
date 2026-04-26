using Raylib_cs;

public class TelaInicio : Tela
{
    private const string TITULO = "Sistema de Monitoramento Pokemon";
    private const string OPCAO_1 = "1 - Gerar Pokemons";
    private const string OPCAO_2 = "2 - Passar Tempo";
    private const string OPCAO_3 = "3 - Ver Time";
    private const string OPCAO_4 = "4 - Ver Pc";
    private const string OPCAO_5 = "ESC - Sair";

    public TelaInicio(GerenciadorTelas gerenciador) : base(gerenciador)
    {
    }

    public override void Atualizar()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.One))
            gerenciador.Sistema.GerarPokemons(10);
        
        if (Raylib.IsKeyPressed(KeyboardKey.Two))
            gerenciador.Sistema.PassagemTempo();

        if (Raylib.IsKeyPressed(KeyboardKey.Three))
            gerenciador.DefinirTela(new TelaTime(gerenciador));

        if (Raylib.IsKeyPressed(KeyboardKey.Four))
            gerenciador.DefinirTela(new TelaPc(gerenciador));

        if (Raylib.IsKeyPressed(KeyboardKey.Escape))
            Raylib.CloseWindow();
    }

    public override void Desenhar()
    {
        Raylib.ClearBackground(Color.Black);

        Raylib.DrawText(TITULO, 200, 100, 30, Color.White);

        Raylib.DrawText(OPCAO_1, 220, 200, 20, Color.Green);
        Raylib.DrawText(OPCAO_2, 220, 240, 20, Color.Green);
        Raylib.DrawText(OPCAO_3, 220, 280, 20, Color.Green);
        Raylib.DrawText(OPCAO_4, 220, 320, 20, Color.Green);
        
        Raylib.DrawText(OPCAO_5, 220, 360, 20, Color.Red);
    }
}