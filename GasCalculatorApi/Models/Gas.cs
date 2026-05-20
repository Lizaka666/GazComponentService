namespace GasCalculatorApi.Models
{
    public class Gas
    {
        public int Id { get; set; }
        public string Name { get; set; } // Например, "CH4", "N2"
        public double M { get; set; }    // Молярная масса
        public double Z { get; set; }    // Коэффициент сжимаемости

        // Навигационное свойство EF Core: в каких смесях участвует этот газ
        public List<MixtureItem> MixtureItems { get; set; } = new();
    }
}
