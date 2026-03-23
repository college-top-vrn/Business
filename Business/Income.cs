namespace Business;

/// <summary>
/// Представляет запись о доходе самозанятого.
/// </summary>
public class Income
{
    /// <summary>
    /// Дата получения дохода.
    /// </summary>
    public DateTime Date { get; set; }
    
    /// <summary>
    /// Сумма дохода в рублях.
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Источник дохода (название клиента или компании).
    /// </summary>
    public string Source { get; set; } = string.Empty;
    
    /// <summary>
    /// Тип источника дохода (физическое или юридическое лицо).
    /// </summary>
    public IncomeSourceType SourceType { get; set; }
    
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="Income"/>
    /// </summary>
    /// <param name="date">Дата получения дохода.</param>
    /// <param name="amount">Сумма дохода.</param>
    /// <param name="source">Источник дохода.</param>
    /// <param name="sourceType">Тип источника дохода.</param>
    public Income(DateTime date, decimal amount, string source, IncomeSourceType sourceType)
    {
        Date = date;
        Amount = amount;
        Source = source;
        SourceType = sourceType;
    }
}

/// <summary>
/// Перечисление типов источников дохода.
/// </summary>
public enum IncomeSourceType
{
    /// <summary>
    /// Физическое лицо.
    /// </summary>
    Individual,
    
    /// <summary>
    /// Юридическое лицо.
    /// </summary>
    LegalEntity,
}

