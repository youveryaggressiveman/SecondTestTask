
using db_proj.Core;
class Program
{
    static async Task Main()
    {
        Console.WriteLine("Введите IP-адрес для получения информации:");
        var input = Console.ReadLine(); 

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("IP-адрес не может быть пустым.");
            return;
        }

        try
        {

            DbManager dbManager = new();;

            var result = await dbManager.GetInfoByIpAsync(input);

            if (result != null)
                Console.WriteLine($"IP: {input} => {result.CountryCode} ({result.Country}), {result.StateCode} ({result.State})");
            else
                Console.WriteLine("Информация по IP не найдена.");

        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}
