int? maybeNumber = null;
maybeNumber = 42;
if (maybeNumber.HasValue)
{
    Console.WriteLine($"Value: {maybeNumber.Value}");
}

int definite= maybeNumber ?? -1;
Console.WriteLine($"Definite value: {definite}");
    