namespace CW5;

public class Room(int _Id, string _Name, string _BuildingCode, int _Floor, int _Capacity, bool _HasProjector, bool _IsActive)
{
    public int Id { get => _Id; set => _Id = value; }
    public string Name
    {
        get => _Name;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name can not be empty");
            _Name = value;
        }
    }

    public string BuildingCode
    {
        get => _BuildingCode;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Building code can not be empty");
            _BuildingCode = value;
        }
    }

    public int Floor { get => _Floor; set => _Floor = value; }
    public int Capacity
    {
        get => _Capacity;
        set
        {
            if(value < 0)
                throw new ArgumentException("Capacity has to be a non-negative integer");
            _Capacity = value;
        }
    }

    public bool HasProjector { get => _HasProjector; set => _HasProjector = value; }
    public bool IsActive { get => _IsActive; set => _IsActive = value; }
}