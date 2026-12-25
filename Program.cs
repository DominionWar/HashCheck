// HashCheck: prints and verifies file checksums.
using System.Security.Cryptography;

const string Usage = """
    HashCheck prints and verifies file checksums.

      hashcheck FILE...                 print SHA-256 checksums
      hashcheck --sha512 FILE...        use SHA-512 instead
      hashcheck --check LIST            verify the files named in a checksum list

    Exit codes: 0 all good, 1 a file differs or is missing, 2 wrong usage.
    """;

var options = args.Where(a => a.StartsWith("--", StringComparison.Ordinal)).ToHashSet();
var files = args.Where(a => !a.StartsWith("--", StringComparison.Ordinal)).ToList();
if (files.Count == 0 || options.Except(["--sha512", "--check"]).Any())
{
    Console.Error.WriteLine(Usage);
    return 2;
}

var ok = true;
foreach (var file in files)
{
    try
    {
        ok &= options.Contains("--check") ? Verify(file) : Print(file, options.Contains("--sha512"));
    }
    catch (Exception error) when (error is IOException or UnauthorizedAccessException)
    {
        Console.Error.WriteLine($"{file}: {error.Message}");
        ok = false;
    }
}
return ok ? 0 : 1;

static string Hash(string file, bool sha512)
{
    using var stream = File.OpenRead(file);
    return Convert.ToHexStringLower(sha512 ? SHA512.HashData(stream) : SHA256.HashData(stream));
}

static bool Print(string file, bool sha512)
{
    Console.WriteLine($"{Hash(file, sha512)}  {file}");
    return true;
}

// Each line of a list is a checksum, a space, a space or star, and a name relative to the list.
static bool Verify(string list)
{
    var folder = Path.GetDirectoryName(Path.GetFullPath(list))!;
    var good = true;
    var checkedFiles = 0;
    foreach (var line in File.ReadLines(list).Where(l => l.Trim().Length > 0))
    {
        var space = line.IndexOf(' ', StringComparison.Ordinal);
        if (space is not (64 or 128) || line.Length < space + 3)
        {
            Console.WriteLine($"SKIPPED  {line}");
            good = false;
            continue;
        }
        var name = line[(space + 2)..];
        var path = Path.Combine(folder, name);
        var state = !File.Exists(path) ? "MISSING"
            : Hash(path, sha512: space == 128).Equals(line[..space], StringComparison.OrdinalIgnoreCase) ? "OK" : "CHANGED";
        Console.WriteLine($"{state,-8} {name}");
        good &= state == "OK";
        checkedFiles++;
    }
    return good && checkedFiles > 0;
}
