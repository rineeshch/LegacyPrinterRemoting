using System;
using System.Collections.Generic;
using System.Runtime.Remoting;
using SharedContracts;

namespace PrinterRemotingServer
{
    public class PrinterService : MarshalByRefObject, IPrinterService
    {
        private static readonly List<PrinterInfo> _printers = new List<PrinterInfo>
{
    new PrinterInfo { PrinterId = "HP-001", Model = "HP LaserJet Pro", IsOnline = true },
    new PrinterInfo { PrinterId = "HP-002", Model = "HP OfficeJet", IsOnline = false }
};

        private static readonly Dictionary<int, PrintJob> _jobs =
            new Dictionary<int, PrintJob>();

        private static int _jobCounter = 1;

        public List<PrinterInfo> GetAvailablePrinters()
        {
            return _printers;
        }

        public PrintJob SubmitPrintJob(string printerId, string documentName)
        {
            var printer = _printers.Find(p => p.PrinterId == printerId);

            if (printer == null)
                throw new PrinterException("Printer not found");

            if (!printer.IsOnline)
                throw new PrinterException("Printer is offline");

            var job = new PrintJob
            {
                JobId = _jobCounter++,
                PrinterId = printerId,
                DocumentName = documentName,
                Status = PrintStatus.Queued
            };

            _jobs[job.JobId] = job;

            // Simulate print completion
            job.Status = PrintStatus.Completed;

            return job;
        }

        public PrintJob GetPrintJobStatus(int jobId)
        {
            if (!_jobs.ContainsKey(jobId))
                throw new PrinterException("Invalid print job ID");

            return _jobs[jobId];
        }
    }
}
