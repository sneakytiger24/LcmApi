using System.Numerics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

static BigInteger CalculateGCD(BigInteger a, BigInteger b)
{
    // Euclidean algorithm for GCD
    while (b != 0)
    {
        BigInteger temp = b;
        b = a % b;
        a = temp;
    }
    return BigInteger.Abs(a);
}

static BigInteger CalculateLCM(BigInteger x, BigInteger y)
{
    if (x == 0 || y == 0)
    {
        return 0;
    }

    // LCM(a,b) = |a*b| / GCD(a,b)
    BigInteger gcd = CalculateGCD(x, y);
    return BigInteger.Abs(x * y) / gcd;
}

static bool IsNaturalNumber(BigInteger number)
{
    return number >= 0;
}

app.MapGet("/yernur_sabyrzhanov_gmail_com", (string? x, string? y) =>
{
    BigInteger ExtractNumber(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return -1;
        value = value.Trim();
        if (value.StartsWith("{") && value.EndsWith("}"))
        {
            value = value.Substring(1, value.Length - 2).Trim();
        }

        // Handle very large numbers
        if (BigInteger.TryParse(value, out BigInteger result))
        {
            return result;
        }
        return -1;
    }

    try
    {
        BigInteger xVal = ExtractNumber(x);
        BigInteger yVal = ExtractNumber(y);

        // Check if parsing failed
        if (xVal == -1 || yVal == -1)
        {
            return "NaN";
        }

        // Check if numbers are natural numbers (>= 0)
        if (!IsNaturalNumber(xVal) || !IsNaturalNumber(yVal))
        {
            return "NaN";
        }

        // Handle zero case
        if (xVal == 0 || yVal == 0)
        {
            return "0";
        }

        // Calculate LCM
        BigInteger lcm = CalculateLCM(xVal, yVal);
        return lcm.ToString();
    }
    catch (OverflowException)
    {
        return "Number too large";
    }
    catch (FormatException)
    {
        return "NaN";
    }
    catch (Exception)
    {
        return "NaN";
    }
});


app.Run();
