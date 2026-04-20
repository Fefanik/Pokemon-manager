using System.Text.Json.Serialization;

namespace FimonManager;
public class Fimon
{
    [JsonIgnore]
    public long Id { get; private set; }
    public string Name { get; private set; }
    public string Type { get; private set; }
    public int Attack { get; private set; }
    public int Hp { get; private set; }
    public int Speed { get; private set; }
    public int Level { get; private set; }
    public string Description { get; private set; }

    public void SetFimonAttributes(string name, string type, int attack, int hp, int speed, int level, string description)
    {
        Name = name;
        Type = type;
        Attack = attack;
        Hp = hp;
        Speed = speed;
        Level = level;
        Description = description;
    }

#pragma warning disable CS8618 // all atributes are set properly in SetFImonAtributes
    public Fimon(long id, string name, string type, int attack, int hp, int speed, int level, string description)
#pragma warning restore CS8618 // all atributes are set properly in SetFImonAtributes
    {
        Id = id;
        SetFimonAttributes(name, type, attack, hp, speed, level, description);
    }

#pragma warning disable CS8618 // Constructor is required to work with databse, nowhere else it is used.
    public Fimon()
#pragma warning restore CS8618 // Constructor is required to work with databse, nowhere else it is used.
    {
    }

    public Fimon Clone()
    {
        return new(Id, Name, Type, Attack, Hp, Speed, Level, Description);
    }
}
