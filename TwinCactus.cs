namespace DistinctionTask
{
    public class TwinCactus:Enemies
    {
        public TwinCactus(double x, double y):base(x, y, "twinCactus.gif")
        {
            
        }

        public override void Reset()
        {
            X = 1664;
            Y = 385;
            IsCollided = false;
        } 
    }
}