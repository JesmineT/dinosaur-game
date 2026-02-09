using SplashKitSDK;

namespace DistinctionTask
{
    public class Gun:PowerUps
    {
        private int _loadedAmmoCount;
        private bool _soundPlayed;
        public Gun(double x, double y):base(x,y, "gun.png")
        {
            _loadedAmmoCount = 5;
            _soundPlayed = false;
        }

        public override void Collected()
        {
            if (!_soundPlayed)
            {
                SplashKit.LoadSoundEffect("gun-collected-sound", "sound/GunCollected.wav");
                SplashKit.PlaySoundEffect("gun-collected-sound");
                _soundPlayed = true;
            }
            IsCollected = true;
        }

        // can remove 5 enemies, after ammos <= 0, reset position of the gun
        public void UseAmmo()
        {
            if (_loadedAmmoCount > 0 && _loadedAmmoCount <= 5)
            {
                SplashKit.LoadSoundEffect("pew", "sound/Pew.wav");
                SplashKit.PlaySoundEffect("pew");
                _loadedAmmoCount--;

                if (_loadedAmmoCount <= 0)
                {
                    Reset();
                }
            }
        }

        public override void Reset()
        {
            X = 7024;
            Y = 360;
            IsCollected = false;
            _soundPlayed = false;
            _loadedAmmoCount = 5;
        }
    }
}