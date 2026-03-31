namespace LifeSim;

public readonly record struct Point2(int X, int Y)
{
    public override string ToString() => $"({X},{Y})";

    public bool IsNeighborOrSame(Point2 other)
    {
        return Math.Abs(X - other.X) <= 1 && Math.Abs(Y - other.Y) <= 1;
    }
}


