namespace CW5.Dtos;

public class GetRoomDto(int _Id, string _Name, string _BuildingCode, int _Floor, int _Capacity, bool _HasProjector, bool _IsActive)
{
    public int Id { get => _Id; set => _Id = value; }

    public string Name { get => _Name; set => _Name = value; }

    public string BuildingCode { get => _BuildingCode; set => _BuildingCode = value; }
    public int Floor { get => _Floor; set => _Floor = value; }
    public int Capacity { get => _Capacity; set => _Capacity = value; }
    public bool HasProjector { get => _HasProjector; set => _HasProjector = value; }
    public bool IsActive { get => _IsActive; set => _IsActive = value; }
}