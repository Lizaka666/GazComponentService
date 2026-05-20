using GasCalculatorApi.Models;

public class MixtureItem
{
    public int Id { get; set; }

    // Внешние ключи (Связи)
    public int MixtureId { get; set; }
    public Mixture Mixture { get; set; }

    public int GasId { get; set; }
    public Gas Gas { get; set; }

    // Рецептура (то самое поле Nominal из твоего скрина)
    // Используем nullable (double?), потому что у "Остатка" (N2) здесь будет NULL!
    public double? Nominal { get; set; }

    // Флаг для удобства, чтобы быстро находить остаток
    public bool IsBalanceGas { get; set; }
}