internal class ExcelReport : IReportGenerator 
{
    public void GenerateReport(string ReportName)
    {
        Console.WriteLine($"Excel report generated: {ReportName}");
    }

}
