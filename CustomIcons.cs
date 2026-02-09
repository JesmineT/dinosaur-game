using SplashKitSDK;

namespace DistinctionTask
{
    public class CustomIcons
    {
        private int _x, _y;
        private Bitmap _bitmapIcons;

        public CustomIcons(int x, int y, string IconImage)
        {
            _x = x;
            _y = y;
            _bitmapIcons = SplashKit.BitmapNamed(IconImage);
        }

        // the properties below are used inside CustomizeWindow class
        public int X 
        { 
            get { return _x; } 
        }

        public int Y 
        { 
            get { return _y; } 
        }

        public Bitmap BitmapIcons 
        { 
            get { return _bitmapIcons; } 
        }
    }
}