namespace PedidosCafeteria;

public sealed class Pedido
{
    public Producto Producto { get; set; }

    public int Cantidad { get; set; }

    public bool ParaLlevar { get; set; }

    public decimal Subtotal { get; set; }

    public Pedido(Producto producto, int cantidad, bool paraLlevar, decimal subtotal)
    {
        Producto = producto;
        Cantidad = cantidad;
        ParaLlevar = paraLlevar;
        Subtotal = subtotal;
    }
}
