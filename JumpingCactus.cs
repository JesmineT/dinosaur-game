using SplashKitSDK;

namespace DistinctionTask
{
    public class JumpingCactus:Enemies
    {
        private double _jumpingCactusJumpHeight;
        private int _groundY;

        public JumpingCactus(double x, double y) : base(x, y, "jumpingCactus.gif")
        {
            _groundY = 375; // where the JumpingCactus lands
            _jumpingCactusJumpHeight = -7; // vertical speed
            GetEnemiesSpeed = 6; // horizontal speed
        }

        public override void Update()
        {
            // handle horizontal movement
            X -= GetEnemiesSpeed;

            // handle vertical jump
            _jumpingCactusJumpHeight += 0.5; // Gravity effect
            Y += _jumpingCactusJumpHeight;

            // bounce stimulation/jumps non-stop
            if (Y >= _groundY) 
            {
                Y = _groundY;
                _jumpingCactusJumpHeight = -7;
            }

            // check if the cactus has gone off the screen, and reset it
            if (X + GetBitmapEnemies.Width < 0)
            {
                X = SplashKit.ScreenWidth();
            }
        }

        public override void Reset()
        {
            X = 6024;
            Y = 375;
            IsCollided = false;
        }
    }
}
