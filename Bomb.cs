using SplashKitSDK;

namespace DistinctionTask
{
    public class Bomb:Enemies
    {
        private bool _soundPlayed;
        public Bomb(double x, double y):base(x, y, "bomb.png")
        {
            _soundPlayed = false;
        }

        // overrides because has a larger radius circle than other enemies
        public override Circle CollisionCircle
        {
            get
            {
                return SplashKit.CircleAt(X + GetBitmapEnemies.Width / 2, Y + GetBitmapEnemies.Height / 2, 30);
            }
        }


        public override void Collided()
        {
            if (!_soundPlayed) 
            {
                SplashKit.LoadSoundEffect("dead-sound", "sound/MSdead.wav");
                SplashKit.PlaySoundEffect("dead-sound");
                _soundPlayed = true; // to prevent sound repeatition
            }
            IsCollided = true;        
        }

        public override void Reset() 
        {
            X = 21024;
            Y = 320; 
            IsCollided = false;
            _soundPlayed = false;
        }
    }
}