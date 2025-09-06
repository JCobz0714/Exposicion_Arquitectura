// Esta clase representa una línea de pedido con SKU y cantidad.
// No tiene lógica adicional, solo almacena datos.
public class OrderLine
{
    // Propiedad que almacena el identificador único del producto (SKU).
    public string Sku { get; }
    // Propiedad que almacena la cantidad del producto en la línea.
    public int Quantity { get; }

    // Constructor que inicializa SKU y cantidad.
    public OrderLine(string sku, int qty)
    {
        Sku = sku;
        Quantity = qty;
    }
}

// Esta clase representa un pedido que contiene una lista de líneas.
// Encapsula la gestión de sus líneas.
public class Order
{
    // Lista privada de líneas de pedido, accesible solo dentro de la clase.
    private List<OrderLine> _lines = new List<OrderLine>();

    // Método para agregar una línea existente al pedido.
    // Nota: Esto viola el patrón Creator porque no crea la línea internamente.
    public void AddLine(OrderLine line)
    {
        _lines.Add(line);
    }
}

// Esta clase procesa pedidos, pero en la versión inicial crea líneas,
// lo que viola la responsabilidad de Order.
public class OrderProcessor
{
    // Método que procesa un pedido creando líneas externamente.
    public void Process()
    {
        // Crea una nueva instancia de Order.
        var order = new Order();

        // ❌ Mala práctica: OrderProcessor crea instancias de OrderLine,
        // violando el patrón Creator (Order debería crear sus líneas).
        var l1 = new OrderLine("SKU-123", 2);
        var l2 = new OrderLine("SKU-456", 1);

        // Agrega las líneas creadas al pedido.
        order.AddLine(l1);
        order.AddLine(l2);
    }
}









//---------------------------------------------------------
// Ahora Order es quien crea sus OrderLine.
// Se aplica Creator: Order contiene las líneas, entonces debe crearlas.

// Esta clase representa una línea de pedido (sin cambios).
public class OrderLine
{
    // Propiedad que almacena el identificador único del producto (SKU).
    public string Sku { get; }
    // Propiedad que almacena la cantidad del producto en la línea.
    public int Quantity { get; }

    // Constructor que inicializa SKU y cantidad.
    public OrderLine(string sku, int qty)
    {
        Sku = sku;
        Quantity = qty;
    }
}

// Esta clase representa un pedido que ahora crea sus propias líneas.
public class Order
{
    // Lista privada de líneas (sin cambios).
    private List<OrderLine> _lines = new List<OrderLine>();

    // ✅ Método modificado: Order crea internamente OrderLine a partir de SKU y cantidad,
    // aplicando el patrón Creator (quien contiene crea).
    public void AddLine(string sku, int qty)
    {
        // Crea una nueva OrderLine dentro de Order.
        var line = new OrderLine(sku, qty);
        // Agrega la línea creada a la lista.
        _lines.Add(line);
    }
}

// Esta clase procesa pedidos, ahora solo indica qué agregar sin crear líneas.
public class OrderProcessor
{
    // Método que procesa un pedido delegando la creación a Order.
    public void Process()
    {
        // Crea una nueva instancia de Order.
        var order = new Order();

        // ✅ Ahora OrderProcessor solo pasa parámetros; Order crea las líneas.
        order.AddLine("SKU-123", 2);
        order.AddLine("SKU-456", 1);
    }
}

