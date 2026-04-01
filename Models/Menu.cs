using System;
using System.Collections.Generic;

namespace EzemKafe.Models;

public partial class Menu
{
    public int MenuId { get; set; }

    public string NamaMenu { get; set; } = null!;

    public decimal Harga { get; set; }

    public int Stok { get; set; }

    public byte[]? Foto { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Detail> Details { get; set; } = new List<Detail>();
}
