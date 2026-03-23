using System;
using System.Collections.Generic;
using System.Linq;

namespace Business;

/// <summary>
/// Менеджер учёта доходов самозанятого с поддержкой аналитики.
/// </summary>
public class IncomeManager
{
    private readonly List<Income> _incomes = new();
    
    /// <summary>
    /// Добавляет запись о доходе в систему учёта.
    /// </summary>
    /// <param name="income">Запись о доходе.</param>
    public void AddIncome(Income income) => _incomes.Add(income);
    
    /// <summary>
    /// Получает все доходы за указанный месяц.
    /// </summary>
    /// <param name="year">Год.</param>
    /// <param name="month">Месяц (1-12).</param>
    /// <returns>Коллекция доходов за месяц.</returns>
    public IEnumerable<Income> GetIncomesForMonth(int year, int month) =>
        _incomes.Where(i => i.Date.Year == year && i.Date.Month == month);
    
    /// <summary>
    /// Рассчитывает общий доход за месяц.
    /// </summary>
    /// <param name="year">Год.</param>
    /// <param name="month">Месяц (1-12).</param>
    /// <returns>Общий доход за месяц.</returns>
    public decimal GetTotalIncomeForMonth(int year, int month) =>
        GetIncomesForMonth(year, month).Sum(i => i.Amount);
    
    /// <summary>
    /// Разбивает доходы за месяц по типам источников.
    /// </summary>
    /// <param name="year">Год.</param>
    /// <param name="month">Месяц(1-12).</param>
    /// <returns>Кортеж: (доходы от физлиц, доходы от юрлиц)</returns>
    public (decimal IndividualIncome, decimal LegalEntityIncome) GetIncomeBreakdownForMonth(int year, int month)
    {
        var incomes = GetIncomesForMonth(year, month) ;
        var individualIncome = incomes.Where(i => i.SourceType == IncomeSourceType.Individual).Sum(i => i.Amount);
        var legalEntityIncome = incomes.Where(i => i.SourceType == IncomeSourceType.LegalEntity).Sum(i => i.Amount);
        return (individualIncome, legalEntityIncome);
    }
    
    /// <summary>
    /// Формирует аналитический отчёт за месяц.
    /// </summary>
    /// <param name="year">Год.</param>
    /// <param name="month">Месяц (1-12).</param>
    /// <returns>Объект с аналитическими данными.</returns>
    public Analytics GetAnalyticsForMonth(int year, int month)
    {
        var (individualIncome, legalEntityIncome) = GetIncomeBreakdownForMonth(year, month);
        var totalIncome = individualIncome + legalEntityIncome;
        var taxForIndividuals = TaxCalculator.CalculateTaxForIndividuals(individualIncome);
        var taxForLegalEntities = TaxCalculator.CalculateTaxForLegalEntities(legalEntityIncome);
        var totalTax = TaxCalculator.CalculateTotalTax(individualIncome, legalEntityIncome);
        var profit = TaxCalculator.CalculateProfit(totalIncome, totalTax);

        return new Analytics
        {
            TotalIncome = totalIncome,
            IndividualIncome = individualIncome,
            LegalEntityIncome = legalEntityIncome,
            TaxForIndividuals = taxForIndividuals,
            TaxForLegalEntities = taxForLegalEntities,
            TotalTax = totalTax,
            Profit = profit
        };
    }
}

/// <summary>
/// Класс для хранения аналитических данных по доходам самозанятого за месяц.
/// Содержит полную информацию о доходах, налогах и прибыли.
/// </summary>
public class Analytics
{
    /// <summary>Общий доход за месяц (сумма всех поступлений).</summary>
    public decimal TotalIncome { get; set; }

    /// <summary>Доход от физических лиц за месяц.</summary>
    public decimal IndividualIncome { get; set; }

    /// <summary>Доход от юридических лиц за месяц.</summary>
    public decimal LegalEntityIncome { get; set; }

    /// <summary>Сумма налога, рассчитанная для доходов от физических лиц (4 %).</summary>
    public decimal TaxForIndividuals { get; set; }

    /// <summary>Сумма налога, рассчитанная для доходов от юридических лиц (6 %).</summary>
    public decimal TaxForLegalEntities { get; set; }

    /// <summary>Общая сумма налога (сумма налогов от физлиц и юрлиц).</summary>
    public decimal TotalTax { get; set; }

    /// <summary>Чистая прибыль за месяц (общий доход минус общая сумма налога).</summary>
    public decimal Profit { get; set; }
}