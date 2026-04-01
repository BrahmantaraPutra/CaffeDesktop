using System;
using System.Collections.Generic;

namespace EzemKafe.Models;

public partial class Detail
{
    public int DetailId { get; set; }

    public int TransaksiId { get; set; }

    public int? MenuId { get; set; }

    public int Qty { get; set; }

    public decimal Harga { get; set; }

    public DateTime? CreateAt { get; set; }

    public virtual Menu? Menu { get; set; }

    public virtual Transaksi Transaksi { get; set; } = null!;
}
