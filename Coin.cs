using SplashKitSDK;

namespace DistinctionTask
{
    public class Coin:PowerUps
    {
        public Coin(double x, double y):base(x,y, "coin.png")
        {
 
        }

        public override void Collected()
        {
            IsCollected = true;
            SplashKit.LoadSoundEffect("coin-sound", "sound/CoinSound.wav");
            SplashKit.PlaySoundEffect("coin-sound");
        }
        
        public override void Reset()
        {
            X = 1424;
            Y = 345; 
            IsCollected = false;
        }
    }
}
