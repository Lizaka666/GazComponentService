public class Mixture
{
    public int Id { get; set; }
    public string Name { get; set; } // Например, "ПГС-1"

    // Системные параметры баллона
    public double Pressure { get; set; }
    public double Volume { get; set; }

    // Навигационное свойство: список компонентов внутри этой смеси
    public List<MixtureItem> Items { get; set; } = new();
}