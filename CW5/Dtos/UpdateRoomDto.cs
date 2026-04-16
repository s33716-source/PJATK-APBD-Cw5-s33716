namespace CW5.Dtos;

// technically building code should be changeable,
// but if a building's code is ever changed,
// then that's a much bigger issue overall and I don't care to solve it here honestly.
public class UpdateRoomDto(int _Id, string _Name, int _Capacity, bool _HasProjector, bool _IsActive)
{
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