using Lena.Core;

namespace FunctionalNewsFromCSharp;

public static class DoSomethingOrNot
{
    public static Option<int> Divide(int x, int y)
    {
        return y != 0 
            ? Option<int>.Some(x / y) 
            : Option<int>.None();
    }

    public static Result<string> SayHello(string name)
    {
        return !string.IsNullOrEmpty(name) 
            ? Result<string>.Success($"Hello {name}") 
            : Result<string>.Error("Please, give me a name!");
    }

    public static Either<string, int> Sum(int x, int y)
    {
        return x > 0 && y > 0
            ? Either<string, int>.Right(x + y)
            : Either<string, int>.Left("You have nothing!");
    }
}