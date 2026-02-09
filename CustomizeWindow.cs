using SplashKitSDK;

namespace DistinctionTask
{
    #nullable disable
    public class CustomizeWindow
    {
        private string _selectedIconRun;
        private string _selectedIconDuck;

        public CustomizeWindow()
        {
            SplashKit.OpenWindow("Customize Window", 400, 400);
            bool iconClicked = false;

            // instantiate the 4 icons and their positions
            CustomIcons topLeftIcon = new CustomIcons(80, 10, "ArthurRuns.png");
            CustomIcons topRightIcon = new CustomIcons(275, 10, "MamaRuns.png");
            CustomIcons bottomLeftIcon = new CustomIcons(80, 210, "CousinRuns.png");
            CustomIcons bottomRightIcon = new CustomIcons(275, 210, "DinoRuns.gif");

            do
            {
                SplashKit.ProcessEvents();
                if (SplashKit.MouseClicked(MouseButton.LeftButton))
                {
                    // capture's the mouse's XY coordinates
                    float mouseX = SplashKit.MouseX();
                    float mouseY = SplashKit.MouseY();

                    // if mouse clicks within the chosen icon,
                    if (mouseX >= topLeftIcon.X && mouseX <= (topLeftIcon.X + topLeftIcon.BitmapIcons.Width) &&
                        mouseY >= topLeftIcon.Y && mouseY <= (topLeftIcon.Y + topLeftIcon.BitmapIcons.Height))
                    {
                        // assigning selected icons to the game.
                        _selectedIconRun = "ArthurRuns.png";
                        _selectedIconDuck = "ArthurDucks.png";
                        iconClicked = true;
                    }
                    else if (mouseX >= topRightIcon.X && mouseX <= (topRightIcon.X + topRightIcon.BitmapIcons.Width) &&
                             mouseY >= topRightIcon.Y && mouseY <= (topRightIcon.Y + topRightIcon.BitmapIcons.Height))
                    {
                        _selectedIconRun = "MamaRuns.png";
                        _selectedIconDuck = "MamaDucks.png";
                        iconClicked = true;
                    }
                    else if (mouseX >= bottomLeftIcon.X && mouseX <= (bottomLeftIcon.X + bottomLeftIcon.BitmapIcons.Width) &&
                             mouseY >= bottomLeftIcon.Y && mouseY <= (bottomLeftIcon.Y + bottomLeftIcon.BitmapIcons.Height))
                    {
                        _selectedIconRun = "CousinRuns.png";
                        _selectedIconDuck = "CousinDucks.png";
                        iconClicked = true;
                    }
                    else if (mouseX >= bottomRightIcon.X && mouseX <= (bottomRightIcon.X + bottomRightIcon.BitmapIcons.Width) &&
                             mouseY >= bottomRightIcon.Y && mouseY <= (bottomRightIcon.Y + bottomRightIcon.BitmapIcons.Height))
                    {
                        _selectedIconRun = "DinoRuns.gif";
                        _selectedIconDuck = "DinoDucks.png";
                        iconClicked = true;
                    }
                }

                SplashKit.ClearScreen(); 
                SplashKit.LoadFont("Montserrat-Bold", "font/Montserrat-Bold.ttf");

                SplashKit.DrawText("Click on an icon to start game", Color.Red, "Montserrat-Bold", 15, 80, 180);

                // arthur description
                SplashKit.DrawText("Arthur", Color.Black, "Montserrat-Bold", 18, 70, 65); 
                SplashKit.DrawText("- Dino's dad", Color.Gray, "Montserrat-Bold", 15, 10, 100); 
                SplashKit.DrawText("- Always with a cigar", Color.Gray, "Montserrat-Bold", 15, 10, 130);  

                // mama description
                SplashKit.DrawText("Mama", Color.Black, "Montserrat-Bold", 18, 270, 65);
                SplashKit.DrawText("- Dino's mom", Color.Gray, "Montserrat-Bold", 15, 210, 100);
                SplashKit.DrawText("- Caring and a bit naggy", Color.Gray, "Montserrat-Bold", 15, 210, 130);  
                
                // parsley description
                SplashKit.DrawText("Parsley", Color.Black, "Montserrat-Bold", 18, 70, 265);
                SplashKit.DrawText("- Dino's cousin & best", Color.Gray, "Montserrat-Bold", 15, 10, 300);
                SplashKit.DrawText("  friend", Color.Gray, "Montserrat-Bold", 15, 10, 320);
                SplashKit.DrawText("- The life of the party", Color.Gray, "Montserrat-Bold", 15, 10, 350);  

                // dino description
                SplashKit.DrawText("Dino", Color.Black, "Montserrat-Bold", 18, 270, 265); 
                SplashKit.DrawText("- The main character", Color.Gray, "Montserrat-Bold", 15, 210, 300);
                SplashKit.DrawText("- Thrill-seeker at heart", Color.Gray, "Montserrat-Bold", 15, 210, 330);  

                // draw icon borders
                SplashKit.DrawRectangle(Color.Orange, topLeftIcon.X, topLeftIcon.Y, topLeftIcon.BitmapIcons.Width, topLeftIcon.BitmapIcons.Height);
                SplashKit.DrawRectangle(Color.Purple, topRightIcon.X, topRightIcon.Y, topRightIcon.BitmapIcons.Width, topRightIcon.BitmapIcons.Height);
                SplashKit.DrawRectangle(Color.Green, bottomLeftIcon.X, bottomLeftIcon.Y, bottomLeftIcon.BitmapIcons.Width, bottomLeftIcon.BitmapIcons.Height);
                SplashKit.DrawRectangle(Color.Blue, bottomRightIcon.X, bottomRightIcon.Y, bottomRightIcon.BitmapIcons.Width, bottomRightIcon.BitmapIcons.Height);

                // draw the icon images
                SplashKit.DrawBitmap(topLeftIcon.BitmapIcons, topLeftIcon.X, topLeftIcon.Y);
                SplashKit.DrawBitmap(topRightIcon.BitmapIcons, topRightIcon.X, topRightIcon.Y);
                SplashKit.DrawBitmap(bottomLeftIcon.BitmapIcons, bottomLeftIcon.X, bottomLeftIcon.Y);
                SplashKit.DrawBitmap(bottomRightIcon.BitmapIcons, bottomRightIcon.X, bottomRightIcon.Y);

                // draw two perpendicular lines (make 4 squares)
                SplashKit.DrawLine(Color.Black, 0, 200, 400, 200); // Horizontal line
                SplashKit.DrawLine(Color.Black, 200, 0, 200, 400); // Vertical line
                
                SplashKit.RefreshScreen(60);
            } while (!iconClicked);

            SplashKit.CloseWindow("Customize Window");
        }

        // parameters for GameScreen class in Program.cs
        public string GetSelectedIconPath
        {
            get{ return _selectedIconRun; }
        }

        public string GetSelectedIconDuck
        {
            get{ return _selectedIconDuck; }
        }
    }
}
