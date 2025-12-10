[System.Serializable]
public struct Date
{
    public int d;
    public int m;
    public int y;

    public Date(int year, int month, int day)
    {
        y = year;
        m = month;
        d = day;
    }

    public override string ToString()
    {
        return $"{y:D4}-{m:D2}-{d:D2}";
    }
}
    
