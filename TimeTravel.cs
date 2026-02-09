using SplashKitSDK;

namespace DistinctionTask
{
    public class TimeTravel:PowerUps
    {
        public TimeTravel(double x, double y):base(x,y, "timetravel.png")
        {
 
        }

        public override void Collected()
        {
            IsCollected = true;
            SplashKit.LoadSoundEffect("timetravel-sound", "sound/TimeTravelling.wav");
            SplashKit.PlaySoundEffect("timetravel-sound");
        }
        
        public override void Reset()
        {
            X = 4024;
            Y = 360;
            IsCollected = false;
        }
    }
}