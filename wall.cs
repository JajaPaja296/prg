using System;

class Wall
{
    public float height;
    public float width;
    public string material;
    
    public Wall(float heightZdi, float widthZdi, string materialZdi)
    {
        height = heightZdi;
        width = widthZdi;
        material = materialZdi;
    }
    
    public float GetSurface()
    {
        return height * width;
    }
    
    public void PrintInfo()
    {
        
        Console.WriteLine($"Zeď: výška {height} m, šířka {width} m, materiál: {material}, plocha: {GetSurface()} m2");
    }
} 