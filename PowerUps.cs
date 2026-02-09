using SplashKitSDK;

namespace DistinctionTask
{
    public abstract class PowerUps
    {
        private double _x, _y;
        private Bitmap _bitmapPowerUps;
        private double _powerUpSpeed;
        private bool _isCollected;

        public PowerUps(double x, double y, string powerUpImage)
        {
            _x = x;
            _y = y;
            _bitmapPowerUps = SplashKit.BitmapNamed(powerUpImage);
            _powerUpSpeed = 5;
            _isCollected = false;
        }

        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        public double Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public double GetPowerUpSpeed
        {
            get { return _powerUpSpeed; }
            set { _powerUpSpeed = value; }
        }

        public bool IsCollected
        {
            get { return _isCollected; }
            set { _isCollected = value; }
        }

        public Circle CollisionCircle
        {
            get
            {
                return SplashKit.CircleAt(_x + _bitmapPowerUps.Width / 2, _y + _bitmapPowerUps.Height / 2, 22);
            }
        }

        public abstract void Collected();

        public virtual void Draw()
        {
            if (!_isCollected)
            {
                _bitmapPowerUps.Draw(_x,_y);
            }
        }

        public virtual void Update()
        {
            // update the potion's X position based on the speed (side scrolling illusion)
            _x -= _powerUpSpeed;
            
            // check if the powerups has gone off the screen, and reset it
            if (_x + _bitmapPowerUps.Width < 0)
            {
                _x = SplashKit.ScreenWidth();
            }
        }

        public abstract void Reset();
    }
}