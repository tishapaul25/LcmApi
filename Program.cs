using System.Numerics;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Bind to PORT (cloud hosts) or default 8080 locally
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://0.0.0.0:{port}");

// CHANGE this to your email slug:
const string EmailSlug = "scpaultisha20_gmail_com";

// GET /<email-slug>?x=..&y=..
app.MapGet($"/{EmailSlug}", (string? x, string? y) =>
{
    if (!IsNat(x, out var a) || !IsNat(y, out var b)) return Results.Text("NaN", "text/plain");
    var g = Gcd(a, b);
    BigInteger lcm = (a / g) * b; // lcm = a/gcd * b
    return Results.Text(lcm.ToString(), "text/plain");
});

app.Run();

// ---- helpers ----
static bool IsNat(string? s, out BigInteger v)
{
    v = BigInteger.Zero;
    if (string.IsNullOrWhiteSpace(s)) return false;
    if (!Regex.IsMatch(s, @"^[1-9]\d*$")) return false; // 1..infinity
    v = BigInteger.Parse(s);
    return true;
}

static BigInteger Gcd(BigInteger a, BigInteger b)
{
    while (b != 0) { var t = a % b; a = b; b = t; }
    return a;
}
