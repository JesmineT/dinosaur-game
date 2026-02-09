using SplashKitSDK;

namespace DistinctionTask
{
    public class Diamond:PowerUps
    {

        public Diamond(double x, double y):base(x,y, "diamond.png")
        {

        } 

        public override void Collected() 
        {
            IsCollected = true;
            SplashKit.LoadSoundEffect("diamond-sound", "sound/DiamondSound.wav");
            SplashKit.PlaySoundEffect("diamond-sound");
        }

        public override void Reset()
        {
            X = 8024;
            Y = 300; 
            IsCollected = false;
        }
    }
}