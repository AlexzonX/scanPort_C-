using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Collections.Generic;

class Program2
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("╔════════════════════════════╗");
        Console.WriteLine("║         mini nmap          ║");
        Console.WriteLine("╚════════════════════════════╝");
        //спрашиваем ip
        Console.Write("Ip:");
        string ip = Console.ReadLine()!;
        //ask port
        Console.Write("Задай диапазон");
        Console.Write("начальный порт:");
        int startPort = int.Parse(Console.ReadLine()!);
        //ask last port
        Console.Write("конечный порт:");
        int lastPort = int.Parse(Console.ReadLine()!);
        
        //Console.WriteLine($"cканирую {ip} -ip c {startPort}-начальным портом по {lastPort}");
        var tasks = new List<Task<bool>>();
        var ports = new List<int>();
        for(int port = startPort; port<= lastPort; port ++)
        {
            ports.Add(port);
            tasks.Add(CheckPortAsync(ip,port,1000));
        }
        var results = await Task.WhenAll(tasks);
        int openPorts = 0;   
        for (int i = 0; i < results.Length; i++)
        {
            if (results[i])
            {
                string service = GetServiceName(ports[i]);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[+] Порт {ports[i]} открыт - {service}");
                Console.ResetColor();
                openPorts++;
            }   
            if (ports[i] % 50 == 0)
            {
                Console.WriteLine("searching.");
                Console.WriteLine("searching..");
                Console.WriteLine("searching...");
            }
        }
        Console.WriteLine($"\nСканирование завершено! Найдено открытых портов: {openPorts}");
    }
        static async Task<bool> CheckPortAsync(string ip, int port, int timeoutMs)
    {
        try
        {
            using (var client = new TcpClient())
            {
                // Запускаем подключение
                var connectTask = client.ConnectAsync(ip, port);
                
                // Ждем либо подключения, либо таймаута
                var completedTask = await Task.WhenAny(connectTask, Task.Delay(timeoutMs));
                
                if (completedTask == connectTask)
                {
                    // Подключение успешно
                    await connectTask; // Нужно для обработки исключений
                    return true;
                }
                return false;
            }
        }
        catch
        {
            // Ошибка подключения - порт закрыт
            return false;
        }
    }
    
    static string GetServiceName(int port)
    {
        return port switch
        {
            20 => "FTP-data",21 => "FTP",22 => "SSH",
            23 => "Telnet",25 => "SMTP",53 => "DNS",
            80 => "HTTP",110 => "POP3",
            143 => "IMAP",443 => "HTTPS",3306 => "MySQL",
            3389 => "RDP",5432 => "PostgreSQL",8080 => "HTTP-alt",_ => "?"
        };
    }
}
