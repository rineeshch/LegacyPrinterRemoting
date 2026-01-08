using System;

namespace SharedContracts
{
    [Serializable]
    public class PrinterException : Exception
    {
        public PrinterException(string message) : base(message) { }
    }
}