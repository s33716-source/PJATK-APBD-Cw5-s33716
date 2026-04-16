namespace CW5;

public class Room(int _Id, string _Name, string _BuildingCode, int _Floor, int _Capacity, bool _HasProjector, bool _IsActive)
{
    public int Id => _Id;
    public string Name => _Name;
    public string BuildingCode => _BuildingCode;
    public int Floor => _Floor;
    public int Capacity => _Capacity;
    public bool HasProjector => _HasProjector;
    public bool IsActive => _IsActive;
}