namespace Business;

/// <summary>
/// Калькулятор налогов для дохода самозанятого.
/// Ставки: 4% для физлиц, 6 процентов для юрлиц.
/// </summary>
public static class TaxCalculator
{
    private const decimal IndividualTaxRate = 0.04m; // 4% для физлиц
    private const decimal LegalEntityTaxRate = 0.06m; // 6% для юрлиц
    
    /// <summary>
    /// Рассчитывает налог для доходов от физических лиц.
    /// </summary>
    /// <param name="totalAmount">Общая сумма доходов от физлиц.</param>
    /// <returns>Сумма налога.</returns>
    public static decimal CalculateTaxForIndividuals(decimal totalAmount) => totalAmount * IndividualTaxRate;
    
    /// <summary>
    /// Рассчитывает налог для доходов от юридических лиц.
    /// </summary>
    /// <param name="totalAmount">Общая сумма доходов от юрлиц.</param>
    /// <returns>Сумма налога.</returns>
    public static decimal CalculateTaxForLegalEntities(decimal totalAmount) => totalAmount * LegalEntityTaxRate;
    
    /// <summary>
    /// Рассчитывает общую сумму налога.
    /// </summary>
    /// <param name="individualAmount">Сумма доходов от физлиц.</param>
    /// <param name="legalEntityAmount">Сумма доходов от юрлиц.</param>
    /// <returns>Общая сумма налога.</returns>
    public static decimal CalculateTotalTax(decimal individualAmount, decimal legalEntityAmount) =>
        CalculateTaxForIndividuals(individualAmount) + CalculateTaxForLegalEntities(legalEntityAmount);
    
    /// <summary>
    /// Рассчитывает чистую прибыль (доход минус налог).
    /// </summary>
    /// <param name="totalIncome">Общий доход.</param>
    /// <param name="totalTax">Общая сумма налога.</param>
    /// <returns>Чистая прибыль</returns>
    public static decimal CalculateProfit(decimal totalIncome, decimal totalTax) => totalIncome - totalTax;
}