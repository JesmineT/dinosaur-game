using SplashKitSDK;

namespace DistinctionTask
{
    public class Asteroid
    {
        private double _x;
        private double _y;
        private Bitmap _bitmapAsteroid;

        public Asteroid(double x, double y, string asteroidImage)
        {
            _x = x;
            _y = y;
            _bitmapAsteroid = SplashKit.BitmapNamed(asteroidImage);
        }

        // controls Asteroid's X movement towards Earth
        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        public Circle CollisionCircle
        {
            get
            {
                return SplashKit.CircleAt(_x + _bitmapAsteroid.Width / 2, _y + _bitmapAsteroid.Height / 2, 22);
            }
        }

        public void Draw()
        {
            _bitmapAsteroid.Draw(_x,_y);
        }

        public void Reset()
        {
            _x = 900;
            _y = 10;
        }
    }
}