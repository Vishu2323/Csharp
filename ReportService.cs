using System;
using System.Collections.Generic;
internal class ReportService
{
    private readonly IReportGenerator _service;
    public ReportService(IReportGenerator reportGenerator)
    {
        _service = reportGenerator; 
    }
    
         
    public void GenerateReport(string ReportName)
    {
        _service.GenerateReport(ReportName);
    }
    



}

