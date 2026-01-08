using System.Collections.Generic;

namespace SharedContracts
{
    public interface IPrinterService
    {
        List<PrinterInfo> GetAvailablePrinters();
        PrintJob SubmitPrintJob(string printerId, string documentName);
        PrintJob GetPrintJobStatus(int jobId);
    }
}