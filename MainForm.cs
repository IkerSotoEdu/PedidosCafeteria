using System.ComponentModel;
using System.Globalization;

namespace PedidosCafeteria;

public partial class MainForm : Form
{
    private static readonly CultureInfo CulturaMoneda = CultureInfo.GetCultureInfo("es-MX");
    private readonly BindingList<Producto> productos = new();
    private readonly BindingList<Pedido> pedidos = new();

    public MainForm()
    {
        InitializeComponent();
        CargarProductos();
        gridPedidos.DataSource = pedidos;
        ActualizarPrecioSeleccionado();
        ActualizarTotal();
    }

    private void CargarProductos()
    {
        productos.Add(new Producto("Café", 30m));
        productos.Add(new Producto("Té", 25m));
        productos.Add(new Producto("Sándwich", 55m));
        productos.Add(new Producto("Galletas", 20m));
        comboProductos.DataSource = productos;
    }

    private void comboProductos_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ActualizarPrecioSeleccionado();
    }

    private void ActualizarPrecioSeleccionado()
    {
        if (comboProductos.SelectedItem is Producto producto)
        {
            txtPrecio.Text = producto.Precio.ToString("C2", CulturaMoneda);
            return;
        }

        txtPrecio.Clear();
    }

    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        if (comboProductos.SelectedItem is not Producto producto)
        {
            MessageBox.Show(
                "Selecciona un producto antes de agregar el pedido.",
                "Producto requerido",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        int cantidad = decimal.ToInt32(nudCantidad.Value);
        bool paraLlevar = chkParaLlevar.Checked;
        decimal subtotal = producto.Precio * cantidad + (paraLlevar ? 5m : 0m);

        pedidos.Add(new Pedido(producto, cantidad, paraLlevar, subtotal));
        ActualizarTotal();
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (gridPedidos.SelectedRows.Count == 0)
        {
            MessageBox.Show(
                "Selecciona un pedido de la lista para eliminarlo.",
                "Pedido no seleccionado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (gridPedidos.SelectedRows[0].DataBoundItem is Pedido pedido)
        {
            pedidos.Remove(pedido);
            ActualizarTotal();
        }
    }

    private void btnVaciar_Click(object? sender, EventArgs e)
    {
        DialogResult respuesta = MessageBox.Show(
            "¿Deseas eliminar todos los pedidos registrados?",
            "Confirmar vaciado",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (respuesta == DialogResult.Yes)
        {
            pedidos.Clear();
            ActualizarTotal();
        }
    }

    private void gridPedidos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        string columnName = gridPedidos.Columns[e.ColumnIndex].Name;

        if (columnName == "colProducto" && e.Value is Producto producto)
        {
            e.Value = producto.ToString();
            e.FormattingApplied = true;
        }
        else if (columnName == "colSubtotal" && e.Value is decimal subtotal)
        {
            e.Value = subtotal.ToString("C2", CulturaMoneda);
            e.FormattingApplied = true;
        }
    }

    private void ActualizarTotal()
    {
        decimal total = pedidos.Sum(pedido => pedido.Subtotal);
        lblTotal.Text = $"TOTAL: {total.ToString("C2", CulturaMoneda)}";
    }
}
