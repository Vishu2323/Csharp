internal class PdfReport : IReportGenerator
{
    public void GenerateReport(string ReportName)
    {
        Console.WriteLine($"PDF report generated: {ReportName}");
    }
}

