using Raylib_cs;

class Program
{
    private const int WIDTH = 800;
    private const int HEIGHT = 600;
    private const string TITLE = "Monitor Pokemon";
    private const int TARGET_FPS = 60;

    public static void Main(string[] args)
    {
        Raylib.InitWindow(WIDTH, HEIGHT, TITLE);
        Raylib.SetTargetFPS(TARGET_FPS);

        GerenciadorTelas gerenciador = new();
        gerenciador.DefinirTela(new TelaInicio(gerenciador));

        while (!Raylib.WindowShouldClose())
        {
            gerenciador.Atualizar();

            Raylib.BeginDrawing();
            gerenciador.Desenhar();
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}