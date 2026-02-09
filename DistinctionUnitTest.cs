using NUnit.Framework;

namespace DistinctionTask
{
    [TestFixture()]
    public class DistinctionUnitTest
    {
        [Test()]
        public void Enemies_Initialization_Test()
        {
            //set the initial position of the enemy
            double initialX = 100;
            double initialY = 200;

            //instantiate an enemy object
            Bird enemy = new Bird(initialX, initialY);

            //ensure enemy's X-Y coordinates match initial values as before
            Assert.AreEqual(initialX, enemy.X);
            Assert.AreEqual(initialY, enemy.Y);

            //check enemy's speed
            Assert.AreEqual(5, enemy.GetEnemiesSpeed);

            //check collision state
            Assert.IsFalse(enemy.IsCollided);
        }

        [Test()]
        public void Enemies_Collide_Test()
        {
            //instantiate an enemy object
            Bomb enemy = new Bomb(500, 345);
            Snake enemy1 = new Snake(6000, 345);

            //simulate a collision for enemy only
            enemy.Collided();

            //is collided = true
            bool collisionState = enemy.IsCollided;
            Assert.IsTrue(collisionState);

            //is collided = false as enemy1 was not Collided()
            bool collisionState1 = enemy1.IsCollided;
            Assert.IsFalse(collisionState1);
        }

        [Test()]
        public void Enemies_Reset_Test()
        {
            //instantiate an enemy object
            JumpingCactus enemy = new JumpingCactus(500, 345);

            //simulate a collision
            enemy.Collided();

            //is collided = true
            bool collisionState = enemy.IsCollided;
            Assert.IsTrue(collisionState);
            
            //resets enemy state after collision
            enemy.Reset();

            //is collided = false
            bool collisionState1 = enemy.IsCollided;
            Assert.IsFalse(collisionState1);
        }
    }
}