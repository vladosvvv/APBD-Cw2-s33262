namespace APBD_Cw2_s33262.Models;

public class Camera : Equipment
{
    public int Megapixels { get; set; }
    public string LensType { get; set; }

    public Camera(string name, int megapixels, string lensType) : base(name)
    {
        Megapixels = megapixels;
        LensType = lensType;
    }

    public override string ToString()
    {
        return base.ToString() + $", Type: Camera, Megapixels: {Megapixels}, Lens: {LensType}";
    }
}