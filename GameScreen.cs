using SplashKitSDK;

namespace DistinctionTask
{
    #nullable disable
    public class GameScreen
    {
        private Asteroid _asteroid;
        private Earth _earth;
        private Dinosaur _dinosaur;
        private List<Enemies> _enemies;
        private List<PowerUps> _powerUps;
        private bool _gameStarted = false;
        private bool _gameOver = false;
        private int _currentScore = 0;
        private int _highestScore;
        private double _currentDistance = 0;
        private double _longestDistance;
        private Bitmap _bgLevel1 = SplashKit.LoadBitmap("Level1", "images/bg_Level1.png");
        private Bitmap _bgLevel2 = SplashKit.LoadBitmap("Level2", "images/bg_Level2.png");
        private Bitmap _bgLevel3 = SplashKit.LoadBitmap("Level3", "images/bg_Level3.webp");
        private Bitmap _bgLevel4 = SplashKit.LoadBitmap("Level4", "images/bg_Level4.png");
        private bool _soundPlayedLevel2 = false;
        private bool _soundPlayedLevel3 = false;
        private bool _soundPlayedLevel4 = false;
        private bool _increaseSpeedLevel2 = false;
        private bool _increaseSpeedLevel3 = false;
        private bool _increaseSpeedLevel4 = false;
        
        public GameScreen(string customRunning, string customDucking)
        {
            // create window
            SplashKit.OpenWindow("Dinosaur Game", 1024, 512);
            
            // load font
            SplashKit.LoadFont("Montserrat-Bold", "font/Montserrat-Bold.ttf");
            
            // load asteroid
            _asteroid = new Asteroid(900, 10, "asteroid.png");
           
            // load earth
            _earth = new Earth(40, 25, "earth.png");

            // load dinosaur
            _dinosaur = new Dinosaur(50, 375, customRunning, customDucking); 

            // load enemies
            _enemies = new List<Enemies>
            {
                new JumpingCactus(5000, 375),
                new TwinCactus(640, 385),
                new Bird(5000, 345),
                new Bomb(20000, 320),
                new Snake(15000, 370)
            };

            // load powerups
            _powerUps = new List<PowerUps>
            {
                new Coin(400, 345),
                new Diamond(7000, 300),
                new Potion(12000, 360),
                new Gun(6000, 360),
                new TimeTravel(3000, 360)
            };
            
            do
            {
                SplashKit.ProcessEvents();
                HandleInput();

                if (_gameStarted && !_gameOver)
                {
                    // constantly update distance and asteroid X movement
                    _currentDistance += 0.1;
                    _asteroid.X -= 0.5;

                    // update enemies and check if collided
                    foreach (Enemies enemies in _enemies)
                    {
                        if (!enemies.IsCollided)
                        {
                            enemies.Update();
                        }

                        if (CircleCollision(_dinosaur.CollisionCircle, enemies.CollisionCircle))
                        {
                            enemies.Collided();

                            if (enemies is JumpingCactus || enemies is TwinCactus || enemies is Bird)
                            {
                                _currentScore--;
                                enemies.Reset();
                            }

                            if (enemies is Snake)
                            {
                                _currentScore -= 5;
                                enemies.Reset();
                            }

                            if (enemies is Bomb)
                            {
                                _dinosaur.Dead();
                                _gameOver = true;
                                enemies.Reset();
                            }

                            // game over if points <= 0
                            if (_currentScore <= 0)
                            {
                                _gameOver = true;
                                _dinosaur.Dead();
                            }
                        }
                    }

                    // update powerups and check if collected
                    foreach (PowerUps powerUp in _powerUps)
                    {
                        if (!powerUp.IsCollected)
                        {
                            powerUp.Update();
                        }

                        if (CircleCollision(_dinosaur.CollisionCircle, powerUp.CollisionCircle))
                        {
                            powerUp.Collected();

                            if (powerUp is Coin)
                            {
                                _asteroid.X += 50; // pull back asteroid by 50 pixels
                                _currentScore++;

                                // logic for highest score
                                if (_currentScore > _highestScore)
                                {
                                    _highestScore = _currentScore;
                                }
                                powerUp.Reset();
                            }

                            else if (powerUp is Diamond)
                            {
                                _asteroid.X += 100; // pull back asteroid by 100 pixels
                                _currentScore += 3;

                                // logic for highest score
                                if (_currentScore > _highestScore)
                                {
                                    _highestScore = _currentScore;
                                }
                                powerUp.Reset();
                            }

                            else if (powerUp is Potion)
                            {
                                _dinosaur.PowerJump(); // initiate PowerJump
                                powerUp.Reset();
                            }

                            else if (powerUp is Gun gun)
                            {
                                // press backspace key to fire enemies
                                if (SplashKit.KeyTyped(KeyCode.BackspaceKey))
                                {
                                    gun.UseAmmo();
                                    RemoveClosestEnemy();
                                }
                            }

                            else if (powerUp is TimeTravel)
                            {
                                // reset asteroid to initial X position
                                _asteroid.X = 900;
                                powerUp.Reset();
                            }
                        }
                    }

                    // game over if asteroid crashes the earth
                    if (CircleCollision(_earth.CollisionCircle, _asteroid.CollisionCircle))
                    {
                        _gameOver = true;
                    }
                }              

                _dinosaur.Update();

                SplashKit.ClearScreen(Color.White);

                // increasing complexity: level 1
                if (_currentDistance >= 0 && _currentDistance < 100)
                {
                    SplashKit.DrawBitmap(_bgLevel1, 0,0);
                    SplashKit.DrawText("Level 1", Color.Black, "Montserrat-Bold", 36, 420, 120);
                }

                // increasing complexity: level 2
                else if (_currentDistance >= 100 && _currentDistance < 200)
                {
                    SplashKit.DrawBitmap(_bgLevel2, 0,0);
                    SplashKit.DrawText("Level 2", Color.Black, "Montserrat-Bold", 36, 420, 120);

                    if (!_increaseSpeedLevel2)
                    {
                        foreach (Enemies enemies in _enemies)
                        {
                            enemies.GetEnemiesSpeed += 1;
                        }

                        foreach (PowerUps powerUps in _powerUps)
                        {
                            powerUps.GetPowerUpSpeed += 1;
                        }
                        _increaseSpeedLevel2 = true;
                    }

                    if (!_soundPlayedLevel2)
                    {
                        SplashKit.LoadSoundEffect("level-up", "sound/LevelUp.wav");
                        SplashKit.PlaySoundEffect("level-up");
                        _soundPlayedLevel2 = true;
                    }
                }

                // increasing complexity: level 3
                else if (_currentDistance >= 200 && _currentDistance < 350)
                {
                    SplashKit.DrawBitmap(_bgLevel3,0,0);
                    SplashKit.DrawText("Level 3", Color.Black, "Montserrat-Bold", 36, 420, 120);

                    if (!_increaseSpeedLevel3)
                    {
                        foreach (Enemies enemies in _enemies)
                        {
                            enemies.GetEnemiesSpeed += 2;
                        }

                        foreach (PowerUps powerUps in _powerUps)
                        {
                            powerUps.GetPowerUpSpeed += 2;
                        }
                        _increaseSpeedLevel3 = true;
                    }

                    if (!_soundPlayedLevel3)
                    {
                        SplashKit.LoadSoundEffect("level-up", "sound/LevelUp.wav");
                        SplashKit.PlaySoundEffect("level-up");
                        _soundPlayedLevel3 = true;
                    }
                }

                // increasing complexity: level 4
                else if (_currentDistance >= 350)
                {
                    SplashKit.DrawBitmap(_bgLevel4,0,0);
                    SplashKit.DrawText("Level 4", Color.Black, "Montserrat-Bold", 36, 420, 120);

                    if (!_increaseSpeedLevel4)
                    {
                        foreach (Enemies enemies in _enemies)
                        {
                            enemies.GetEnemiesSpeed += 2;
                        }

                        foreach (PowerUps powerUps in _powerUps)
                        {
                            powerUps.GetPowerUpSpeed += 2;
                        }
                        _increaseSpeedLevel4 = true;
                    }

                    if (!_soundPlayedLevel4)
                    {
                        SplashKit.LoadSoundEffect("level-up", "sound/LevelUp.wav");
                        SplashKit.PlaySoundEffect("level-up");
                        _soundPlayedLevel4 = true;
                    }
                }

                // renders dinosaur
                _dinosaur.Draw();

                // renders asteroid 
                _asteroid.Draw();

                // renders earth
                _earth.Draw();

                // renders enemies
                foreach (Enemies enemies in _enemies)
                {
                    enemies.Draw();
                }

                // renders powerups
                foreach (PowerUps powerUp in _powerUps)
                {
                    powerUp.Draw();
                }

                int scoreTextX = 20;
                int scoreTextY = 150;
                int scoreTextGap = 30; // vertical gap between text
                
                int distanceTextX = 820; 
                int distanceTextY = 150; 
                int distanceTextGap = 30; // vertical gap between text
                
                // renders score
                SplashKit.DrawText("Current Score: " + _currentScore, Color.Black, "Montserrat-Bold", 15, scoreTextX, scoreTextY);
                SplashKit.DrawText("Highest Score: " + _highestScore, Color.Black, "Montserrat-Bold", 15, scoreTextX, scoreTextY + scoreTextGap);

                // renders distance & round to 2 decimal places
                SplashKit.DrawText("Current Distance: " + Math.Round(_currentDistance, 2), Color.Black, "Montserrat-Bold", 15, distanceTextX, distanceTextY);
                SplashKit.DrawText("Longest Distance: " + Math.Round(_longestDistance, 2), Color.Black, "Montserrat-Bold", 15, distanceTextX, distanceTextY + distanceTextGap);

                // renders game over text
                if (_gameOver)
                {
                    SplashKit.DrawText("Game Over", Color.Black, "Montserrat-Bold", 36, 420, 200);
                    _dinosaur.Dead();

                    // logic for longest distance, saving it for the next round
                    if (_currentDistance > _longestDistance)
                    {
                        _longestDistance = _currentDistance;
                    }
                }

                // renders paused game text
                if (!_gameStarted)
                {
                    SplashKit.DrawText("Game Paused!", Color.Black, "Montserrat-Bold", 36, 420, 200);
                }

                SplashKit.RefreshScreen(60);
            } while (!SplashKit.QuitRequested());
        }

        // this method serves as an input handler
        public void HandleInput()
        {
            // spacekey || upkey input
            if (SplashKit.KeyTyped(KeyCode.SpaceKey) || SplashKit.KeyTyped(KeyCode.UpKey))
            {
                // press key to jump
                if (!_gameStarted)
                {
                    _gameStarted = true;
                }

                _dinosaur.Jump();
                
                // press key to restart the game after game over
                if (_gameOver)
                {
                    _dinosaur.Dead();

                    // reset the game
                    _gameStarted = false;
                    _gameOver = false;     
                    _currentScore = 0; 
                    _currentDistance = 0;             

                    // reset the dinosaur to original position
                    _dinosaur.Reset();
                    _asteroid.Reset();

                    // reset the enemies to original position
                    foreach (Enemies enemies in _enemies)
                    {
                        enemies.Reset();
                        enemies.GetEnemiesSpeed = 5;
                    }

                    // reset the powerups to original position
                    foreach (PowerUps powerUp in _powerUps)
                    {
                        powerUp.Reset();
                        powerUp.GetPowerUpSpeed = 5;
                    }
                }
            }

            // down key input
            if (!_gameOver) 
            {
                // press key to duck, else will show running icon
                if (SplashKit.KeyDown(KeyCode.DownKey))
                {
                    _dinosaur.Duck();
                }
                else
                {
                    _dinosaur.Running();
                }
            }

            // esc key || P key = pause/resume game
            if (SplashKit.KeyTyped(KeyCode.PKey) || SplashKit.KeyTyped(KeyCode.EscapeKey))
            {
                _gameStarted = !_gameStarted;
            }
        }

        // this method serves as the collision game logic
        // 1. dinosaur and powerup/enemy interaction
        // 2. earth and asteroid interaction
        public bool CircleCollision(Circle circle1, Circle circle2)
        {
            double distance = Math.Sqrt
            (
                Math.Pow(circle1.Center.X - circle2.Center.X, 2) +
                Math.Pow(circle1.Center.Y - circle2.Center.Y, 2)
            ); // √((x2 - x1)^2 + (y2 - y1)^2) to find the distance between two points (center of the circle)

            return distance < circle1.Radius + circle2.Radius;
            // checks if calculated distance between the circles' centers is less than the sum of their radii
            // if yes, then the two objects are colliding with each other
        }

        // this method handles the logic when the dinosaur picks up the gun
        private void RemoveClosestEnemy()
        {
            double closestDistance = double.MaxValue;

            // indicates that initially, there is no identified closest enemy
            Enemies closestEnemy = null;

            // finding closest enemy:
            foreach (Enemies enemies in _enemies)
            {
                // calcs distance between enemy's and dino's X posi
                double distance = Math.Abs(enemies.X - _dinosaur.X);

                // if distance is smaller than enemy distance:
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemies;
                }
            }

            // after finding...
            // if not null, Reset() the closest enemy, giving a disappearing effect
            closestEnemy?.Reset();        
        }
    }
}
