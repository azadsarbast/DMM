using System.Globalization;
using System.Text;
using System.Text.Json;

namespace DMM.Modern;

internal sealed class DmmData
{
    public string CompanyName { get; set; } = "إدارة أعمالي";
    public List<Party> Parties { get; set; } = new();
    public List<AccountEntry> Entries { get; set; } = new();
}

internal sealed class Party
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "عميل";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
}

internal sealed class AccountEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PartyId { get; set; }
    public string Kind { get; set; } = "دين";
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Note { get; set; } = "";
}

internal sealed class DmmStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly object _gate = new();

    public string DataPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DMM Master", "data.json");

    public DmmData Data { get; private set; } = new();

    public DmmStore()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DataPath)!);
        if (File.Exists(DataPath))
        {
            try
            {
                Data = JsonSerializer.Deserialize<DmmData>(File.ReadAllText(DataPath, Encoding.UTF8)) ?? new DmmData();
                Data.Parties ??= new List<Party>();
                Data.Entries ??= new List<AccountEntry>();
            }
            catch (Exception ex)
            {
                var brokenCopy = DataPath + ".corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
                File.Copy(DataPath, brokenCopy, overwrite: false);
                throw new InvalidDataException("تعذرت قراءة ملف البيانات. تم الاحتفاظ بنسخة منه هنا:\n" + brokenCopy, ex);
            }
        }
    }

    public void Save()
    {
        lock (_gate)
        {
            var temporaryPath = DataPath + ".tmp";
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(Data, JsonOptions), new UTF8Encoding(false));
            File.Move(temporaryPath, DataPath, overwrite: true);
        }
    }

    public decimal Balance(Guid partyId) => Data.Entries
        .Where(x => x.PartyId == partyId)
        .Sum(x => x.Kind == "دين" ? x.Amount : -x.Amount);

    public decimal TotalCustomerBalances => Data.Parties.Where(x => x.Kind == "عميل").Sum(x => Balance(x.Id));
    public decimal TotalSupplierBalances => Data.Parties.Where(x => x.Kind == "مورد").Sum(x => Balance(x.Id));

    public void ExportCsv(string path)
    {
        static string Escape(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
        var lines = new List<string> { "الاسم,النوع,الهاتف,العنوان,الرصيد" };
        lines.AddRange(Data.Parties.OrderBy(x => x.Kind).ThenBy(x => x.Name).Select(x => string.Join(",",
            Escape(x.Name), Escape(x.Kind), Escape(x.Phone), Escape(x.Address), Balance(x.Id).ToString(CultureInfo.InvariantCulture))));
        File.WriteAllText(path, "\uFEFF" + string.Join(Environment.NewLine, lines), new UTF8Encoding(true));
    }
}
