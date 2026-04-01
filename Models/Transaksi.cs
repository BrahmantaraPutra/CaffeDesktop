using System;
using System.Collections.Generic;

namespace EzemKafe.Models;

public partial class Transaksi
{
    public int TransaksiId { get; set; }

    public int UserId { get; set; }

    public int? MejaId { get; set; }

    public string KodeBooking { get; set; } = null!;

    public DateOnly TanggalReservasi { get; set; }

    public string? StatusTransaksi { get; set; }

    public decimal NominalDp { get; set; }

    public string MetodePembayaranDp { get; set; } = null!;

    public string? StatusPembayaran { get; set; }

    public decimal TotalBayar { get; set; }

    public decimal? Kekurangan { get; set; }

    public string MetodePembayaranTrx { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Detail> Details { get; set; } = new List<Detail>();

    public virtual Meja? Meja { get; set; }

    public virtual User User { get; set; } = null!;
}
