namespace WpfTest.Models;

/// <summary>
/// Підсумок проходження тесту для відображення у <see cref="ResultWindow"/>.
/// </summary>
public class TestResultSummaryModel
{
    public string UserName { get; init; } = string.Empty;
    public string TestTitle { get; init; } = string.Empty;
    public int CorrectCount { get; init; }
    public int WrongCount { get; init; }
    public int TotalCount { get; init; }
    public string SpentTime { get; init; } = string.Empty;

    /// <summary>Відсоток правильних відповідей (0–100).</summary>
    public double Percent => TotalCount == 0 ? 0 : (double)CorrectCount / TotalCount * 100;
}
