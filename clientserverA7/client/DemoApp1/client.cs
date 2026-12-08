using System.Net.Sockets;

var client = new Socket (SocketType.Stream , ProtocolType.Tcp);
client.Connect(args[0],4030);

       var remote = new NetworkStream(client);
        using var reader = new StreamReader(remote);
        using var writer = new StreamWriter(remote);

        Console.WriteLine(reader.ReadLine());
        Console.WriteLine("Enter the Principle Amount: ");
        double amount=double.Parse(Console.ReadLine());
         Console.WriteLine("Enter the Rate: ");
        double rate=double.Parse(Console.ReadLine());
         Console.WriteLine("Enter the year: ");
        double year=double.Parse(Console.ReadLine());
        writer.WriteLine(amount);
        writer.WriteLine(rate); 
        writer.WriteLine(year);
        writer.Flush();

        double SimpleIntrest = double.Parse(reader.ReadLine());
        Console.WriteLine("Simple Intrest {0}",SimpleIntrest);


