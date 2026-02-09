using SplashKitSDK;

namespace DistinctionTask
{
    public class Dinosaur
    {
        private double _x, _y;
        private string _iconRun;
        private string _iconDuck;
        private Bitmap _customBitmap;
        private bool _isJumping;
        private bool _isPowerJumping;
        private double _jumpHeight;
        private double _powerJumpHeight;
        private double _gravity;
        private int _groundY;
        private bool _soundPlayed; 
        
        public Dinosaur(double x, double y, string iconRun, string iconDuck)
        {
            _x = x;
            _y = y;
            _iconRun = iconRun;
            _iconDuck = iconDuck;
            _customBitmap = SplashKit.BitmapNamed(iconRun);
            _isJumping = false;
            _jumpHeight = 0;
            _powerJumpHeight = 0;
            _gravity = 0.5;
            _groundY = 375; // 375 basically
            _soundPlayed = false;
        }

        // to find the closest enemy from dinosaur (for gun powerup)
        public double X
        {
            get{ return _x; }
        }

        public Circle CollisionCircle
        {
            get
            {
                return SplashKit.CircleAt(_x + _customBitmap.Width / 2, _y + _customBitmap.Height / 2, 20);
            }
        }

        public void Jump()
        {
            if (!_isJumping)
            {
                _isJumping = true;
                _jumpHeight = -12; // negative as moving upwards

                SplashKit.LoadSoundEffect("jumping-sound", "sound/JumpingSound.wav");
                SplashKit.PlaySoundEffect("jumping-sound");
            }
        }

        public void PowerJump()
        {
            if (!_isPowerJumping)
            {
                _isPowerJumping = true;
                _powerJumpHeight = -22;
            }
        }

        public void Running()
        {
            _customBitmap = SplashKit.BitmapNamed(_iconRun);
        }
        
        public void Duck()
        {
            _customBitmap = SplashKit.BitmapNamed(_iconDuck);
        }

        public void Dead()
        {
            if (!_soundPlayed)
            {
                SplashKit.LoadSoundEffect("dead-sound", "sound/MSdead.wav");
                SplashKit.PlaySoundEffect("dead-sound");
                _soundPlayed = true; // prevents sound repetition
            }
        }

        public void Draw()
        {
            _customBitmap.Draw(_x, _y);
        }

        // handles jumping/vertical movement of dinosaur 
        public void Update()
        {
            if (_isJumping)
            {
                _y += _jumpHeight; // stimulates upwards movement
                _jumpHeight += _gravity; // stimulates downward movement

                // indicates jump action is complete/dinosaur has landed.
                if (_y >= _groundY)
                {
                    _y = _groundY;
                    _isJumping = false;
                }
            }

            if (_isPowerJumping)
            {
                _y += _powerJumpHeight;
                _powerJumpHeight += _gravity;

                if (_y >= _groundY)
                {
                    _y = _groundY;
                    _isPowerJumping = false;
                }
            }
        }

        public void Reset()
        {
            _x = 50;
            _y = 375;
            _customBitmap = SplashKit.BitmapNamed(_iconRun);
            _isJumping = false;
            _soundPlayed = false;
        }
    }
}
