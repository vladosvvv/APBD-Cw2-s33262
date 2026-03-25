namespace APBD_Cw2_s33262.Models;

public class Projector : Equipment
{
    public string Resolution { get; set; }
    public int BrightnessLumens { get; set; }

    public Projector(string name, string resolution, int brightnessLumens) : base(name)
    {
        Resolution = resolution;
        BrightnessLumens = brightnessLumens;
    }

    public override string ToString()
    {
        return base.ToString() + $", Type: Projector, Resolution: {Resolution}, Brightness: {BrightnessLumens} lm";
    }
}