using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;

namespace PrinterRemotingServer
{
    class Program
    {
        static void Main()
        {
            TcpChannel channel = new TcpChannel(8085);
            ChannelServices.RegisterChannel(channel, false);

            RemotingConfiguration.RegisterWellKnownServiceType(
                typeof(PrinterService),
                "PrinterService",
                WellKnownObjectMode.Singleton // 👈 Stateful printer registry
            );

            Console.WriteLine("Printer Remoting Server started...");
            Console.ReadLine();
        }
    }
}
