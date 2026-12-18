
using core_server;

using var cts = new CancellationTokenSource();

// Intercepta Ctrl + C o el cierre de la ventana para apagar el servidor sin cortar procesos a medias
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true; // Evita que Windows/Linux mate el proceso abruptamente
    Console.WriteLine("\nSeñal de apagado recibida. Deteniendo tareas...");
    cts.Cancel();    // Activa el CancellationToken en ServerStart y AutomatiControlTasks
};

await ServerLauncher.Launch(cts.Token);
