namespace DistinctionTask
{
    public class Program
    {
        public static void Main()
        {
            StartWindow startWindow = new StartWindow();
            CustomizeWindow customizeWindow = new CustomizeWindow();
            GameScreen gameScreen = new GameScreen(customizeWindow.GetSelectedIconPath, customizeWindow.GetSelectedIconDuck);
        }
    }

}