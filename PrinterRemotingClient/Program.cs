using System;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using SharedContracts;

namespace PrinterRemotingClient
{
    class Program
    {
        static void Main()
        {
            TcpChannel channel = new TcpChannel();
            ChannelServices.RegisterChannel(channel, false);

            var printerService = (IPrinterService)Activator.GetObject(
                typeof(IPrinterService),
                "tcp://localhost:8085/PrinterService"
            );

            try
            {
                // 🔄 Deserializes List<PrinterInfo>
                var printers = printerService.GetAvailablePrinters();

                foreach (var printer in printers)
                {
                    Console.WriteLine($"{printer.PrinterId} - {printer.Model} - Online: {printer.IsOnline}");
                }

                // 🔄 Serialize request, deserialize PrintJob
                var job = printerService.SubmitPrintJob("HP-001", "Invoice.pdf");
                Console.WriteLine($"Job {job.JobId} Status: {job.Status}");

                var status = printerService.GetPrintJobStatus(job.JobId);
                Console.WriteLine($"Final Status: {status.Status}");
            }
            catch (PrinterException ex)
            {
                Console.WriteLine($"Printer Error: {ex.Message}");
            }
        }
    }
}