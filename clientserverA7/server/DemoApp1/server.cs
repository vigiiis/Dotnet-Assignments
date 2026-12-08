using System.Net;
using System.Net.Sockets;

var listener = new Socket(SocketType.Stream , ProtocolType.Tcp );
listener.Bind(new IPEndPoint (0,4030));
listener.Listen();
while (true)
{
    var connection = listener.Accept();
    new Thread(()=>OnConnect(connection)).Start();

}
void OnConnect( Socket client)
{
    try
    {
        var remote = new NetworkStream(client);
        using var reader = new StreamReader(remote);
        using var writer = new StreamWriter(remote);
        writer.WriteLine("Wlcome to the MET Bank");
        writer.Flush();

        double Amount= double.Parse(reader.ReadLine());
        double rate = double.Parse(reader.ReadLine());
        double year = double.Parse(reader.ReadLine());
        double SimpleIntrest= (Amount*rate*year)/100;
        writer.WriteLine(SimpleIntrest);
        writer.Flush();

    }
    catch (Exception ex)
    {
        Console.WriteLine("Communication Failed....: {0}",ex.Message);
    }
    client.Close();
}