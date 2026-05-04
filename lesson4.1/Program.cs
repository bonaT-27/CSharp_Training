ILogger logger = new ConsoleLogger();
logger.Log ("Application started");
interface ILogger
{
    void Log(string message);
}
class ConsoleLogger: ILogger
{
    public void Log(string message)=> Console.WriteLine($"[Log] {message}");
}