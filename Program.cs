List<string> pedidos = new List<string>()
{
    "Ana-Teclado", "Carlos-Mouse", "Ana-Monitor",
    "María-Teclado", "Carlos-Monitor", "Ana-Mouse"
};

Dictionary<string, int> precios = new Dictionary<string, int>()
{
    { "Teclado", 5000 },
    { "Mouse", 3000 },
    { "Monitor", 15000 }
};

var pedidoSeparado = pedidos.Select(p => p.Split('-'));

foreach (var clientePedido in pedidoSeparado)
{
    Console.WriteLine($"{clientePedido[0]} {clientePedido[1]}");
}
;

var grupoPedidos = pedidoSeparado.GroupBy(p => p[0]);
var totalPorCliente = grupoPedidos.ToDictionary(
    grupo => grupo.Key,
    grupo => grupo.Sum(p => precios[p[1]])
);
var rankingClientes = totalPorCliente.OrderByDescending(v => v.Value);

Console.WriteLine($"Ranking de clientes \n");

foreach (var ranking in rankingClientes)
{
    Console.WriteLine($"Cliente: {ranking.Key} Total: {ranking.Value}");
}
;

Queue<string> colaClientes = new Queue<string>();

var filtroPedido = totalPorCliente.Where(p => p.Value > 10000);

foreach (var cola in filtroPedido)
{

    {
        colaClientes.Enqueue(cola.Key);
    }

}
while (colaClientes.Count > 0)
{
    var cliente = colaClientes.Dequeue();
    Console.WriteLine($"Procesando pedido de: {cliente}");
}
