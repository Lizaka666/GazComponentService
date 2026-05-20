using GasCalculatorApi.Data;
using GasCalculatorApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GasCalculatorApi.Services
{
    /// <summary>
    /// Сервис для выполнения физико-химических расчетов параметров газовых смесей.
    /// Реализует логику пересчета компонентов смеси из молярного базиса в массовые, 
    /// объемные доли и массовую концентрацию согласно ТЗ.
    /// </summary>
    public class CalculationService
    {
        private readonly GasDbContext _context;

        public CalculationService(GasDbContext context)
        {
            _context = context;
        }

        public async Task<List<GasCalculationResult>> CalculateAsync(int mixtureId)
        {
            // 1. ЗАГРУЗКА ДАННЫХ
            // Тянем из БД саму смесь, ее строки (Items) и физические константы газов (Gas) через Join-запросы EF Core
            var mixture = await _context.Mixtures
                .Include(m => m.Items)
                .ThenInclude(i => i.Gas)
                .FirstOrDefaultAsync(m => m.Id == mixtureId);

            if (mixture == null) return null;

            var results = new List<GasCalculationResult>();

            // 2. СБОР МОЛЯРНОГО БАЗИСА ДЛЯ ПРИМЕСЕЙ
            // Согласно схеме «Hub», базой для всех расчетов являются молярные доли.
            // Извлекаем паспортные номиналы примесей (IsBalanceGas = false) и фиксируем их как молярные доли
            foreach (var item in mixture.Items.Where(i => !i.IsBalanceGas))
            {
                results.Add(new GasCalculationResult
                {
                    Name = item.Gas.Name,
                    MolarMass = item.Gas.M,
                    Compressibility = item.Gas.Z,
                    MolarFraction = Math.Round(item.Nominal ?? 0, 6), // Округление до 6 знаков по ТЗ
                    IsBalanceGas = false
                });
            }

            // 3. АВТОМАТИЧЕСКИЙ РАСЧЕТ БАЛАНСОВОГО ГАЗА (ОСТАТКА)
            // Ищем в БД компонент, помеченный как балансовый (например, N2)
            var balanceItem = mixture.Items.First(i => i.IsBalanceGas);
            double currentSum = results.Sum(r => r.MolarFraction);

            // Чтобы суммарная молярная доля всей смеси была строго равна 1.0 (100%),
            // доля балансового газа вычисляется как остаток: 1.0 минус сумма всех примесей
            var balanceRes = new GasCalculationResult
            {
                Name = balanceItem.Gas.Name,
                MolarMass = balanceItem.Gas.M,
                Compressibility = balanceItem.Gas.Z,
                MolarFraction = Math.Round(1.0 - currentSum, 6),
                IsBalanceGas = true
            };
            results.Add(balanceRes);

            // 4. МАТЕМАТИЧЕСКИЙ ПЕРЕСЧЕТ СМЕСИ (Верхняя часть схемы ТЗ)
            // Нам нужны общие знаменатели всей смеси для вычисления долей реального газа:
            double totalMolarWeight = results.Sum(r => r.MolarFraction * r.MolarMass);       // Общая молекулярная масса смеси: Σ(Xi * Mi)
            double totalZFactor = results.Sum(r => r.MolarFraction * r.Compressibility);   // Общая сжимаемость смеси: Σ(Xi * Zi)

            // Этап А: Расчет производных величин индивидуально для каждой примеси
            foreach (var res in results.Where(r => !r.IsBalanceGas))
            {
                // Вычисляем массовую долю: (МолярнаяДоля * МолярныйВес) / ОбщийВесСмеси
                res.MassFraction = Math.Round((res.MolarFraction * res.MolarMass) / totalMolarWeight, 6);

                // Вычисляем объемную долю: (МолярнаяДоля * КоэфСжатия) / ОбщаяСжимаемостьСмеси
                res.VolumeFraction = Math.Round((res.MolarFraction * res.Compressibility) / totalZFactor, 6);

                // Вычисляем массовую концентрацию (мг/м³) по физической формуле:
                // Переводим долю в проценты (умножением на 100) и делим на молярный объем 24.04 л/моль при +20°C
                double molarPercent = res.MolarFraction * 100.0;
                res.MassConcentration = Math.Round((molarPercent * res.MolarMass * 1000.0) / 24.04, 0); // Округление до целого по ТЗ
            }

            // Этап Б: Расчет долей балансового газа методом вычитания
            // Чтобы исключить накопление погрешности округлений в итоговой таблице,
            // массовая и объемная доли остатка считаются как: 1.0 минус сумма долей всех примесей
            double sumMassImpurities = results.Where(r => !r.IsBalanceGas).Sum(r => r.MassFraction);
            double sumVolumeImpurities = results.Where(r => !r.IsBalanceGas).Sum(r => r.VolumeFraction);

            balanceRes.MassFraction = Math.Round(1.0 - sumMassImpurities, 6);
            balanceRes.VolumeFraction = Math.Round(1.0 - sumVolumeImpurities, 6);

            // Концентрация балансового газа вычисляется по стандартной физической формуле
            double balanceMolarPercent = balanceRes.MolarFraction * 100.0;
            balanceRes.MassConcentration = Math.Round((balanceMolarPercent * balanceRes.MolarMass * 1000.0) / 24.04, 0);

            return results;
        }
    }
}