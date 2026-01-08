using System;

namespace SharedContracts
{
    [Serializable]
    public class PrinterInfo
    {
        public string PrinterId { get; set; }
        public string Model { get; set; }
        public bool IsOnline { get; set; }
    }
}