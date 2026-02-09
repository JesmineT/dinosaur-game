using SplashKitSDK;

namespace DistinctionTask
{
    public class Snake:Enemies
    {
        public Snake(double x, double y):base(x, y, "snakes.png")
        {
    
        }

        public override void Collided()
        {
            IsCollided = true;
            SplashKit.LoadSoundEffect("snake-sound", "sound/SnakeSound.wav");
            SplashKit.PlaySoundEffect("snake-sound");
        }

        public override void Reset() 
        {
            X = 16024;
            Y = 370; 
            IsCollided = false;
        }
    }
}