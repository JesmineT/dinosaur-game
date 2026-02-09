using SplashKitSDK;

namespace DistinctionTask
{
    public class Potion:PowerUps
    {
        public Potion(double x, double y):base(x,y, "potion.png")
        {

        }

        public override void Collected()
        {
            IsCollected = true;
            SplashKit.LoadSoundEffect("potion-sound", "sound/PotionSound.wav");
            SplashKit.PlaySoundEffect("potion-sound");            
        }

        public override void Reset() 
        {
            X = 13024;
            Y = 375; 
            IsCollected = false;
        }
    }
}