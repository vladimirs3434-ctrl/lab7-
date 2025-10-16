using System;

class television
{
    private int volume = 100;

    public void SetVolume(int newvolume)
    {
        if (0 <= newvolume && newvolume <= 100)
        {
            volume = newvolume;
            Console.WriteLine($"Громкость {volume}");
        }
        else
        {
            Console.WriteLine("Громкость должна быть от 0 дo 100");
        }
    }
}
