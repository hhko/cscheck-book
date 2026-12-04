namespace CsCheckBook.C02.Sut;

/// <summary>FizzBuzz 규칙: 3의 배수는 Fizz, 5의 배수는 Buzz, 둘 다면 FizzBuzz, 나머지는 숫자입니다.</summary>
public static class FizzBuzz
{
    public static string Of(int n) => (n % 3, n % 5) switch
    {
        (0, 0) => "FizzBuzz",
        (0, _) => "Fizz",
        (_, 0) => "Buzz",
        _ => n.ToString(System.Globalization.CultureInfo.InvariantCulture),
    };
}
