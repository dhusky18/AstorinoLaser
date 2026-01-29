using System;

public class PamiecUstawienMaterial 
{
    public string Nazwa { get; set; }
    public int Moc { get; set; }
    public int CzasMs { get; set; }

    public override string ToString() => $"{Nazwa} (Moc: {Moc}%, Czas: {CzasMs}ms)";
}
