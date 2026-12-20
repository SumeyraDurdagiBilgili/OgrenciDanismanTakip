global using Rows = System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, object?>>;
using Microsoft.Data.SqlClient;

namespace OgrenciDanismanTakip.Data;

// Basit SQL erişim sınıfı: modellerdeki isimlere bağımlı olmadan doğrudan tablolarla çalışır.
public class Db
{
    private readonly string _cs;

    public Db(IConfiguration config)
    {
        _cs = config.GetConnectionString("Default")!;
    }

    private static SqlCommand Build(SqlConnection con, string sql, (string Name, object? Value)[] p)
    {
        var cmd = con.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (n, v) in p) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
        return cmd;
    }

    public Rows Query(string sql, params (string Name, object? Value)[] p)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = Build(con, sql, p);
        con.Open();
        using var rd = cmd.ExecuteReader();
        var list = new Rows();
        while (rd.Read())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < rd.FieldCount; i++)
                row[rd.GetName(i)] = rd.IsDBNull(i) ? null : rd.GetValue(i);
            list.Add(row);
        }
        return list;
    }

    public Dictionary<string, object?>? One(string sql, params (string Name, object? Value)[] p)
        => Query(sql, p).FirstOrDefault();

    public object? Scalar(string sql, params (string Name, object? Value)[] p)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = Build(con, sql, p);
        con.Open();
        var v = cmd.ExecuteScalar();
        return v == DBNull.Value ? null : v;
    }

    public int Exec(string sql, params (string Name, object? Value)[] p)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = Build(con, sql, p);
        con.Open();
        return cmd.ExecuteNonQuery();
    }
}

// Görünümlerde tarih/saat biçimlendirme yardımcıları
public static class F
{
    public static string D(object? o) => o is DateTime d ? d.ToString("dd.MM.yyyy") : "";
    public static string DT(object? o) => o is DateTime d ? d.ToString("dd.MM.yyyy HH:mm") : "";
    public static string T(object? o) => o is TimeSpan t ? t.ToString(@"hh\:mm") : (o is DateTime d ? d.ToString("HH:mm") : o?.ToString() ?? "");
    public static bool B(object? o) => o is bool b && b;
}
