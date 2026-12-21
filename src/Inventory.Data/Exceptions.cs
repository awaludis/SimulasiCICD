namespace Inventory.Data;

/// <summary>Data tidak lolos validasi aturan bisnis (sebelum dikirim ke database).</summary>
public sealed class ValidasiException : Exception
{
    public ValidasiException(IReadOnlyList<string> kesalahan)
        : base("Data tidak valid:" + Environment.NewLine + string.Join(Environment.NewLine, kesalahan.Select(k => "- " + k)))
    {
        Kesalahan = kesalahan;
    }

    public ValidasiException() : this([]) { }

    public ValidasiException(string message) : this([message]) { }

    public ValidasiException(string message, Exception innerException) : base(message, innerException)
    {
        Kesalahan = [message];
    }

    public IReadOnlyList<string> Kesalahan { get; } = [];
}

/// <summary>Kesalahan dari database yang sudah diterjemahkan menjadi pesan yang ramah pengguna.</summary>
public sealed class DataAccessException : Exception
{
    public DataAccessException() { }

    public DataAccessException(string message) : base(message) { }

    public DataAccessException(string message, Exception innerException) : base(message, innerException) { }
}
