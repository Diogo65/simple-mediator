using NetDevPack.SimpleMediator;

public class Ping : IRequest<string>
{
    public string Message { get; set; } = "Ping!";
}