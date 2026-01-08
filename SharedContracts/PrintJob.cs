using System;

namespace SharedContracts
{
    [Serializable]
    public class PrintJob
    {
        public int JobId { get; set; }
        public string PrinterId { get; set; }
        public string DocumentName { get; set; }
        public PrintStatus Status { get; set; }
    }
}