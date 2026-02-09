using SplashKitSDK;

namespace DistinctionTask
{
    public class Earth
    {
        private double _x;
        private double _y;
        private Bitmap _bitmapEarth;

        public Earth(double x, double y, string earthImage)
        {
            _x = x;
            _y = y;
            _bitmapEarth = SplashKit.BitmapNamed(earthImage);
        }

        public Circle CollisionCircle
        {
            get
            {
                return SplashKit.CircleAt(_x + _bitmapEarth.Width / 2, _y + _bitmapEarth.Height / 2, 22);
            }
        }

        public void Draw()
        {
            _bitmapEarth.Draw(_x,_y);
        }
    }
}