#!/usr/bin/env bash
# Runs the built program on sample files and compares the results.
set -eu
cd "$(dirname "$0")"
dotnet build -c Release -v quiet --nologo
program="$PWD/bin/Release/net10.0/hashcheck.dll"
folder=$(mktemp -d)
trap 'rm -r "$folder"' EXIT
cd "$folder"
expect() { # exit code, text, arguments
    code=$1 text=$2; shift 2
    actual=0; output=$(dotnet "$program" "$@" 2>&1) || actual=$?
    [ "$actual" = "$code" ] && [[ "$output" == *"$text"* ]] || { echo "FAIL: $* gave $actual: $output"; exit 1; }
}
printf 'abc' > a.txt
printf 'second file' > 'b c.txt'
# The checksum of "abc" is an example from the SHA-2 standard.
expect 0 'ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad  a.txt' a.txt
expect 0 'ddaf35a193617abacc417349ae204131' --sha512 a.txt
sha256sum a.txt 'b c.txt' > list
expect 0 'OK       b c.txt' --check list
dotnet "$program" --sha512 a.txt > list512
expect 0 'OK' --check list512
printf 'x' >> a.txt
expect 1 'CHANGED  a.txt' --check list
rm a.txt
expect 1 'MISSING  a.txt' --check list
echo nonsense > bad
expect 1 'SKIPPED' --check bad
expect 1 'none.txt' none.txt
expect 2 'Exit codes' --unknown a.txt
expect 2 'Exit codes'
echo "all tests passed"
