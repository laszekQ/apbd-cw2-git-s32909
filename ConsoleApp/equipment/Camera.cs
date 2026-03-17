namespace ConsoleApp.equipment;
using ConsoleApp.equipment.enums;

public class Camera : Equipment
{
    public int MP_count { get; private set; }
    public EResolution Resolution {get; private set;}

    public Camera(string name, string description, EStatus status, 
                    int megapixels, EResolution resolution)
    {
        Name = name;
        Description = description;
        Status = status;
        MP_count = megapixels;
        Resolution = resolution;
    }
}