namespace GasCalculatorApi.Models
{
    /// <summary>
    /// Результаты расчетов для конкретного компонента.
    /// Согласно ТЗ, все концентрации округляются до 6 знака.
    /// </summary>
    public class GasCalculationResult
    {
        // Данные из справочника и паспорта
        public string Name { get; set; }             // Название газа (напр. "CH4")
        public double MolarMass { get; set; }        // M из таблицы
        public double Compressibility { get; set; }  // Z из таблицы

        // Рассчитанные доли (согласно схеме алгоритма)
        public double MolarFraction { get; set; }    // Молярная доля (Xi)
        public double VolumeFraction { get; set; }   // Объемная доля (φi)
        public double MassFraction { get; set; }     // Массовая доля (Wi)
        public double MassConcentration { get; set; } // Массовая концентрация (ρi)

        // Флаги для логики
        public bool IsBalanceGas { get; set; }       // N2 или другой остаток
    }
}