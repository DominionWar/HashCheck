![HashCheck](assets/banner.svg)

[![CI](https://github.com/DominionWar/HashCheck/actions/workflows/ci.yml/badge.svg)](https://github.com/DominionWar/HashCheck/actions/workflows/ci.yml)

**HashCheck** prints SHA-256 or SHA-512 checksums and verifies files against a checksum list. The lists work with `sha256sum` and `sha512sum` too. Written in C#, without dependencies.

```
$ hashcheck a.txt report.pdf > SHA256SUMS
$ hashcheck --check SHA256SUMS
OK       a.txt
CHANGED  report.pdf
```

## Use

Needs the .NET 10 SDK.

```
dotnet run -- report.pdf
dotnet run -- --check SHA256SUMS
```

`dotnet publish -c Release` creates a program named `hashcheck`.

## Test

```
bash test.sh
```

## Limits

- Files are read one after another.
- A checksum shows that a file is unchanged. It does not show who made it.

## License

[MIT](LICENSE)
