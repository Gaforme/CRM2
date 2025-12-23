using NiniCRM2;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("--- Демонстрация работы сервисного слоя ---");

        var newClient = new Client(3, "Ольга Иванова", "olga@test.com", DateTime.Now);
        CrmService.Instance.AddClient(newClient);

        Console.WriteLine("\nВсе клиенты в системе: ");
        var allClients = CrmService.Instance.GetAllClients();

        foreach (var client in allClients)
        {
            Console.WriteLine(client);
        }

        Console.ReadLine();
    }

    public static void PrintCollection<T>(List<T> items)
    {
        if (!items.Any())
        {
            Console.WriteLine("Список пуст.");
            return;
        }
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }
}