using System;

class car
{
    public string model;
    private int _Speed;
    protected string engType;

    public void Accelerate(int speed)
    {
        if (speed > 0)
        {
            _Speed = speed;
            Console.WriteLine($"РАЗГОН ДО {_Speed} КМ/Ч.");
        }
    }
    private void Checkeng()
    {
        Console.WriteLine("проеврка двигателя");
    }
    protected void Setens(string type)
    {
        engType = type;
        Console.WriteLine(type);
    }
}
