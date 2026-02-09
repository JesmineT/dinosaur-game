using SplashKitSDK;

namespace DistinctionTask
{
    public abstract class Enemies
    {
        private double _x, _y;
        private Bitmap _bitmapEnemies;
        private double _enemiesSpeed;
        private bool _isCollided;
        
        public Enemies(double x, double y, string enemyImage)
        {
            _x = x;
            _y = y;
            _bitmapEnemies = SplashKit.BitmapNamed(enemyImage);
            _enemiesSpeed = 5;
            _isCollided = false;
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

        public Bitmap GetBitmapEnemies
        {
            get { return _bitmapEnemies; }
        }

        public double GetEnemiesSpeed
        {
            get { return _enemiesSpeed; }
            set { _enemiesSpeed = value; }
        }
        
        public bool IsCollided
        {
            get { return _isCollided; }
            set { _isCollided = value; }
        }

        public virtual Circle CollisionCircle
        {
            get
            {
                return SplashKit.CircleAt(_x + _bitmapEnemies.Width / 2, _y + _bitmapEnemies.Height / 2, 18);
            }
        }


        // virtual by jumpingcactus, twincactus and bird (same collision sound)
        public virtual void Collided()
        {
            SplashKit.LoadSoundEffect("obstacle-sound", "sound/ObstacleSound.wav");
            SplashKit.PlaySoundEffect("obstacle-sound");
            _isCollided = true;
        }

        public virtual void Draw()
        {
            if (!_isCollided)
            {
                _bitmapEnemies.Draw(_x, _y);
            }
        }

        public virtual void Update()
        {
            // update the enemies's X position based on the speed (side scrolling illusion)
            _x -= _enemiesSpeed;
            
            // check if the enemies has gone off the screen, and reset it
            if (_x + _bitmapEnemies.Width < 0)
            {
                _x = SplashKit.ScreenWidth();
            }
        }

        public abstract void Reset();
    }
}
