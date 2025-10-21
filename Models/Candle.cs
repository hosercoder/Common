using Common.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Models
{
    /// <summary>
    /// The common representation of a market candle. To be used throughout the application.
    /// </summary>
    public class Candle
    {
        public long Start { get; set; }
        public double High { get; set; }
        public double Low { get; set; }
        public double Open { get; set; }
        public double Close { get; set; }
        public double Volume { get; set; }
        public string ProductId { get; set; } = string.Empty;
        public CandleLength CandleLength { get; set; } = CandleLength.Undefined;
    }
}
