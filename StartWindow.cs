using SplashKitSDK;

namespace DistinctionTask
{
    public class StartWindow
    {
        public StartWindow()
        {    
            SplashKit.OpenWindow("Start Window", 1024, 512);
            bool buttonPressed = false;

            Bitmap backgroundImage = SplashKit.LoadBitmap("Start Window Background", "images/StartWindowbg.png");

            do
            {
                SplashKit.ProcessEvents();

                SplashKit.DrawBitmap(backgroundImage, 0, 0);

                // draw intro text
                SplashKit.LoadFont("Montserrat-Bold", "font/Montserrat-Bold.ttf");
                SplashKit.DrawText("Distinction Task : Dinosaur Game", Color.Black, "Montserrat-Bold", 15, 10, 10);
                SplashKit.DrawText("Jesmine Ting Zi Ching 102773605", Color.Black, "Montserrat-Bold", 15, 10, 60);
                
                int textX = 550; 
                int textY = -50; 
                int lineHeight = 20;

                // draw controls text
                SplashKit.DrawText("Controls : ", Color.Black, "Montserrat-Bold", 15, textX, textY + lineHeight * 4);
                SplashKit.DrawText("Spacebar or Up Arrow : Jump", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 5);
                SplashKit.DrawText("Down Arrow : Duck", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 6);
                SplashKit.DrawText("Press 'P' or 'Esc' key to pause the game", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 7);
                SplashKit.DrawText("Press 'Backspace' to fire enemies (gun powerup)", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 8);

                // draw powerups text
                SplashKit.DrawText("Powerups : ", Color.Black, "Montserrat-Bold", 15, textX, textY + lineHeight * 10);
                SplashKit.DrawText("Coin: adds 1 point & pulls back Asteroid by 50 pixels", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 11);
                SplashKit.DrawText("Diamond : adds 3 points & pulls back Asteroid by 100 pixels", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 12);
                SplashKit.DrawText("Potion : Power Jump!", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 13);
                SplashKit.DrawText("Time Machine : Reverts Asteroid to its original position", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 14);
                SplashKit.DrawText("Gun : Fires 5 enemies starting from the closest enemy", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 15);

                // draw enemies text
                SplashKit.DrawText("Enemies :", Color.Black, "Montserrat-Bold", 15, textX, textY + lineHeight * 17);
                SplashKit.DrawText("Twin Cactus : deducts 1 point", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 18);
                SplashKit.DrawText("Jumping Cactus : deducts 1 point", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 19);
                SplashKit.DrawText("Bird : deducts 1 point", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 20);
                SplashKit.DrawText("Snake : deducts 5 points", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 21);
                SplashKit.DrawText("Bomb : Game Over!", Color.Black, "Montserrat-Bold", 13, textX, textY + lineHeight * 22);

                int buttonX = 100;
                int buttonY = 300; 

                int buttonWidth = 350;
                int buttonHeight = 50;

                // check for mouse click within the button area
                if (SplashKit.MouseClicked(MouseButton.LeftButton) && IsMouseWithinRegion(buttonX, buttonY, buttonWidth, buttonHeight))
                {
                    buttonPressed = true;
                }

                // create button and hover effect
                if (IsMouseWithinRegion(buttonX, buttonY, buttonWidth, buttonHeight))
                {
                    SplashKit.FillRectangle(Color.LightGray, buttonX, buttonY, buttonWidth, buttonHeight);
                }
                else
                {
                    SplashKit.FillRectangle(Color.White, buttonX, buttonY, buttonWidth, buttonHeight);
                }

                // draw text inside button
                SplashKit.DrawText("Customize Dinosaur!", Color.Black, "Montserrat-Bold", 14, buttonX + 20, buttonY + 10);

                int textDescriptionX = 50;
                int textDescriptionY = 120;

                SplashKit.DrawText("You are a running dinosaur in the Jurassic period.", Color.Black, "Montserrat-Bold", 15, textDescriptionX, textDescriptionY);
                SplashKit.DrawText("An asteroid is coming towards Earth. Survive by navigating", Color.Black, "Montserrat-Bold", 13, textDescriptionX, textDescriptionY + lineHeight);
                SplashKit.DrawText("through enemies and collecting power-ups along the way,", Color.Black, "Montserrat-Bold", 13, textDescriptionX, textDescriptionY + lineHeight * 2);
                SplashKit.DrawText("which will help prolong your survival.", Color.Black, "Montserrat-Bold", 13, textDescriptionX, textDescriptionY + lineHeight * 3);
                SplashKit.DrawText("Game Over happens when:", Color.Black, "Montserrat-Bold", 13, textDescriptionX, textDescriptionY + lineHeight * 5);
                SplashKit.DrawText("1. Your current score is less or equal to zero", Color.Black, "Montserrat-Bold", 13, textDescriptionX, textDescriptionY + lineHeight * 6);
                SplashKit.DrawText("2. The Asteroid hits the Earth!", Color.Black, "Montserrat-Bold", 13, textDescriptionX, textDescriptionY + lineHeight * 7);

                SplashKit.RefreshScreen(60);
            } while (!buttonPressed);
            
            SplashKit.CloseWindow("Start Window");
        }

        // check if the mouse cursor is within a specific region
        public bool IsMouseWithinRegion(int x, int y, int width, int height)
        {
            return SplashKit.MouseX() >= x && SplashKit.MouseX() <= x + width &&
                   SplashKit.MouseY() >= y && SplashKit.MouseY() <= y + height;
        }
    }
}
