using StrategyGame.ConsoleGame.UI;
using StrategyGame.ConsoleGame.UI.ConsoleUtils;
using StrategyGame.ConsoleGame.UI.Windows;

namespace StrategyGame.ConsoleGame;

static partial class Program
{
    private static void Main(string[] args)
    {
        // If possible, re-launch the app in Windows Terminal so emoji render correctly.
        // If relaunch succeeds, the current process exits.
        if (ConsoleUtils.TryRelaunchInWindowsTerminal(args))
            return;
        ConsoleUtils.SetupConsoleWindow();

        // Show splash
        SplashScreen.Show(durationMs: 4000, playMusic: true);

        // Main game menu
        MenuWindow mainMenu = new MenuWindow("Welcome to StrategyGame!\nChoose an option:",
            new[] { "New Game", "Continue", "About", "Exit" }, "Main Menu",
            buttonPosition: ButtonPosition.CenterVertically);

        int menuButtonIndex = mainMenu.Show();
        switch (menuButtonIndex)
        {
            case 0:
                // New Game - start
                Game.StrategyGame game = new Game.StrategyGame();
                game.Start();
                break;
            case 1:
                // Continue - placeholder
                var input = new InputWindow("Enter save name:").Show();
                // TODO: load save
                break;
            case 2:
                // About
                var about = new MenuWindow("StrategyGame\n\nA tiny console strategy game by Student.",
                    new[] { "Back" }, "About", WindowPosition.Center, WindowSize.Auto,
                    ButtonPosition.CenterVertically);
                about.Show();
                break;
            default:
                // Exit - nothing to do
                break;
        }

        // otherwise - exit
    }
}
