using FimonManager.DatabaseAccessClasses;
using System.ComponentModel;
namespace FimonManager;

public class Fimondex(string username)
{
    public string Username { get; private set; } = username;
    public BindingList<Fimon> Fimons { get; private set; } = LoadFimons(username);
    public HashSet<string> FimonTypes { get; private set; } = FimonTypeTableAccess.GetFimonTypes();
    private static BindingList<Fimon> LoadFimons(string username)
    {
        IEnumerable<int> ids = UserFimonsTableAccess.GetFimonIdsForUser(username);
        return new BindingList<Fimon>(AllFimonTableAccess.GetFimonsByIds(ids).ToList());
    }

    public void RemoveFimon(Fimon fimon)
    {
        Fimons.Remove(fimon);
        UserFimonsTableAccess.RemoveFimon(Username, fimon.Id);
        AllFimonTableAccess.RemoveFimon(fimon.Id);
    }

    public void AddFimon(string name, string type, int attack, int hp, int speed, int level, string description)
    {
        long id = AllFimonTableAccess.AddFimon(name, type, attack, hp, speed, level, description);
        Fimon fimon = new(id, name, type, attack, hp, speed, level, description);
        Fimons.Add(fimon);
        UserFimonsTableAccess.AddFimon(Username, id);
    }

    public void AddFimonCategory(string FimonType)
    {
        FimonTypes.Add(FimonType);
        FimonTypeTableAccess.AddFimonType(FimonType);
    }
}
