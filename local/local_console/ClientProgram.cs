
using core_client;


using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var options = new ConnectionParameters(5000, "127.0.0.1", TimeSpan.FromMinutes(2));
await using var connection = new ClientConnection(options);
var session = new ClientSession();
var authService = new Authentication(connection, session);

connection.ConnectionLost += () => Console.WriteLine("\n[AVISO] Conexión perdida con el servidor.");

await connection.LaunchClient(cts.Token);

Console.Write("Usuario: ");
string user = Console.ReadLine() ?? "";
Console.Write("Contraseña: ");
string pass = Console.ReadLine() ?? "";

var result = await authService.LoginAsync(user, pass, cts.Token);
if (!result.IsSuccess)
{
    Console.WriteLine($"Error ({result.Status}): {result.message}");
    return;
}

Console.WriteLine($"Bienvenido, {session.User!.Username}.");
Console.WriteLine("Pulsa Enter para cerrar la conexión...");
Console.ReadLine();
