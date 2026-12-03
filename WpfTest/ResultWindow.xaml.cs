using System.Windows;
using System.Windows.Media;
using WpfTest.Models;

namespace WpfTest;

/// <summary>
/// Вікно з підсумком проходження тесту. Закриття вікна (кнопка «Ок» або хрестик) завершує програму.
/// </summary>
public partial class ResultWindow : Window
{
    public ResultWindow(TestResultSummaryModel result)
    {
        InitializeComponent();
        DataContext = result;
        ShowScore(result.Percent);
    }

    // Малює кільце: довжина дуги та колір залежать від відсотка правильних відповідей
    private void ShowScore(double percent)
    {
        // довжина кола в одиницях товщини лінії (саме так задаються штрихи StrokeDashArray)
        double circumference = Math.PI * (ScoreArc.Width - ScoreArc.StrokeThickness) / ScoreArc.StrokeThickness;
        ScoreArc.StrokeDashArray = new DoubleCollection { circumference * percent / 100, circumference };

        var brushKey = percent >= 75 ? "SuccessBrush" : percent >= 50 ? "WarningBrush" : "DangerBrush";
        ScoreArc.Stroke = (Brush)FindResource(brushKey);
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    // Це останнє вікно програми: після його закриття повністю завершуємо застосунок
    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        Application.Current.Shutdown();
    }
}
