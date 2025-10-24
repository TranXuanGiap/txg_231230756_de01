using System;
using System.Collections.Generic;

namespace txg_231230756_de01.Models;

public partial class TxgComputer
{
    public int TxgComId { get; set; }

    public string TxgComName { get; set; } = null!;

    public decimal? TxgComPrice { get; set; }

    public string TxgComImage { get; set; } = null!;

    public bool TxgComSatus { get; set; }
}
