using System;
using System.Collections.Generic;

namespace VeterinerKlinikWeb.Models;

public partial class Admin
{
    public int Id { get; set; }

    public string KullaniciAdi { get; set; } = null!;

    public byte[] SifreHash { get; set; } = null!;

    public Guid Salt { get; set; }
}
