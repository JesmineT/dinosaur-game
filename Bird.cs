namespace DistinctionTask
{
    public class Bird:Enemies
    {
        public Bird(double x, double y):base(x, y, "bird.png")
        {
            
        }

        public override void Reset()
        {
            X = 6024;
            Y = 345;
            IsCollided = false;
        }
    }
}