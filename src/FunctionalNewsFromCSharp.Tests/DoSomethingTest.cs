using Lena.Core;

namespace FunctionalNewsFromCSharp.Tests;

public class DoSomethingTest
{
    [Theory]
    [InlineData(12, 2, 6)]
    [InlineData(2, 0, 0)]
    public void Can_Divide_TwoNumbers(int  x, int y, int result)
    {
        // Some(6) perche' entrambi gli argomenti sono != 0.
        // Con Divide(2, 0) avremmo ottenuto None.
        var dividiNumeriValidi = DoSomethingOrNot.Divide(x, y);

        var messaggeResult = x > 0 && y > 0
            ? $"Ho un valore: {result}"
            : "Non ho nessun valore";
        
        var messaggeLena = dividiNumeriValidi.Match(
            some: value => $"Ho un valore: {value}",
            none: () => "Non ho nessun valore");
        
        Assert.Equal(messaggeLena, messaggeResult);
    }

    // Trasformare SENZA estrarre: Map / Bind / Filter / Or ----
    // Spesso non serve tirare fuori il valore: lavoraci dentro l'Option
    // ed estrailo (Match/GetOrElse) solo alla fine.
    //   Map    : T -> R                         => Option<R>
    //   Bind   : concatena operazioni che tornano a loro volta Option
    //   Filter : resta Some solo se il predicato e' vero
    //   Or     : fornisce un Option alternativo se None
    [Theory]
    [InlineData(12, 2, 6)]
    [InlineData(2, 0, 0)]
    public void Can_Concatenate_Functions(int  x, int y, int result)
    {
        var dividiNumeriValidi = DoSomethingOrNot.Divide(x, y);
        
        var messaggeResult = x > 0 && y > 0
            ? $"valore finale = {result * 10}"
            : "fallback";
        
        var valoreTrasformato = dividiNumeriValidi
            .Filter(v => v > 0)                 // resta Some solo se positivo
            .Map(v => v * 10)                  // 6 -> 60
            .Bind(v => v < 1000                // altra operazione "fallibile"
                ? Option<int>.Some(v)
                : Option<int>.None())
            .Map(v => $"valore finale = {v}")
            .Or(Option<string>.Some("fallback")) // se fosse None, usa questo
            .GetOrElse("vuoto");
        
        Assert.Equal(valoreTrasformato, messaggeResult);        
    }

    [Theory]
    [InlineData(12, 3, 20, 5, 8)]
    public void Can_Compose_Functions(int a, int b, int c, int d, int result)
    {
        var sommaLinq =
            from firstResult in DoSomethingOrNot.Divide(a, b)
            from secondResult in DoSomethingOrNot.Divide(c, d)
            select firstResult + secondResult;
        
        var expectedResult = Option<int>.Some(result);
        
        Assert.Equal(expectedResult, sommaLinq);
    }

    [Theory]
    [InlineData(".NET11", "Hello .NET11")]
    [InlineData("", "Please, give me a name!")]
    public void Can_Say_Hello(string input, string expectedGreeting)
    {
        var sayHello = DoSomethingOrNot.SayHello(input);
        
        if (sayHello.IsSuccess)
        {
            sayHello.TryGetValue(out var greet);
            Assert.Equal($"{expectedGreeting}", greet);
        }
        else
        {
            sayHello.TryGetError(out var error);
            Assert.Equal($"{expectedGreeting}", error.Message);
        }
    }
}