#nullable enable

namespace PedidosCafeteria;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private GroupBox grpCaptura = null!;
    private Label lblProducto = null!;
    private ComboBox comboProductos = null!;
    private Label lblPrecio = null!;
    private TextBox txtPrecio = null!;
    private Label lblCantidad = null!;
    private NumericUpDown nudCantidad = null!;
    private CheckBox chkParaLlevar = null!;
    private Button btnAgregar = null!;
    private Button btnEliminar = null!;
    private Button btnVaciar = null!;
    private Label lblPedidos = null!;
    private DataGridView gridPedidos = null!;
    private DataGridViewTextBoxColumn colProducto = null!;
    private DataGridViewTextBoxColumn colCantidad = null!;
    private DataGridViewCheckBoxColumn colParaLlevar = null!;
    private DataGridViewTextBoxColumn colSubtotal = null!;
    private Label lblTotal = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpCaptura = new GroupBox();
        lblProducto = new Label();
        comboProductos = new ComboBox();
        lblPrecio = new Label();
        txtPrecio = new TextBox();
        lblCantidad = new Label();
        nudCantidad = new NumericUpDown();
        chkParaLlevar = new CheckBox();
        btnAgregar = new Button();
        btnEliminar = new Button();
        btnVaciar = new Button();
        lblPedidos = new Label();
        gridPedidos = new DataGridView();
        colProducto = new DataGridViewTextBoxColumn();
        colCantidad = new DataGridViewTextBoxColumn();
        colParaLlevar = new DataGridViewCheckBoxColumn();
        colSubtotal = new DataGridViewTextBoxColumn();
        lblTotal = new Label();
        grpCaptura.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridPedidos).BeginInit();
        SuspendLayout();
        // 
        // grpCaptura
        // 
        grpCaptura.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        grpCaptura.Controls.Add(btnVaciar);
        grpCaptura.Controls.Add(btnEliminar);
        grpCaptura.Controls.Add(btnAgregar);
        grpCaptura.Controls.Add(chkParaLlevar);
        grpCaptura.Controls.Add(nudCantidad);
        grpCaptura.Controls.Add(lblCantidad);
        grpCaptura.Controls.Add(txtPrecio);
        grpCaptura.Controls.Add(lblPrecio);
        grpCaptura.Controls.Add(comboProductos);
        grpCaptura.Controls.Add(lblProducto);
        grpCaptura.Location = new Point(20, 20);
        grpCaptura.Name = "grpCaptura";
        grpCaptura.Size = new Size(350, 480);
        grpCaptura.TabIndex = 0;
        grpCaptura.TabStop = false;
        grpCaptura.Text = "Datos del pedido";
        // 
        // lblProducto
        // 
        lblProducto.AutoSize = true;
        lblProducto.Location = new Point(20, 35);
        lblProducto.Name = "lblProducto";
        lblProducto.Size = new Size(56, 15);
        lblProducto.TabIndex = 0;
        lblProducto.Text = "Producto";
        // 
        // comboProductos
        // 
        comboProductos.DropDownStyle = ComboBoxStyle.DropDownList;
        comboProductos.FormattingEnabled = true;
        comboProductos.Location = new Point(20, 55);
        comboProductos.Name = "comboProductos";
        comboProductos.Size = new Size(300, 23);
        comboProductos.TabIndex = 1;
        comboProductos.SelectedIndexChanged += comboProductos_SelectedIndexChanged;
        // 
        // lblPrecio
        // 
        lblPrecio.AutoSize = true;
        lblPrecio.Location = new Point(20, 95);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Size = new Size(82, 15);
        lblPrecio.TabIndex = 2;
        lblPrecio.Text = "Precio unitario";
        // 
        // txtPrecio
        // 
        txtPrecio.Location = new Point(20, 115);
        txtPrecio.Name = "txtPrecio";
        txtPrecio.ReadOnly = true;
        txtPrecio.Size = new Size(300, 23);
        txtPrecio.TabIndex = 3;
        // 
        // lblCantidad
        // 
        lblCantidad.AutoSize = true;
        lblCantidad.Location = new Point(20, 155);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Size = new Size(55, 15);
        lblCantidad.TabIndex = 4;
        lblCantidad.Text = "Cantidad";
        // 
        // nudCantidad
        // 
        nudCantidad.Location = new Point(20, 175);
        nudCantidad.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudCantidad.Name = "nudCantidad";
        nudCantidad.Size = new Size(300, 23);
        nudCantidad.TabIndex = 5;
        nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // chkParaLlevar
        // 
        chkParaLlevar.AutoSize = true;
        chkParaLlevar.Location = new Point(20, 215);
        chkParaLlevar.Name = "chkParaLlevar";
        chkParaLlevar.Size = new Size(159, 19);
        chkParaLlevar.TabIndex = 6;
        chkParaLlevar.Text = "Para llevar (+$5 por pedido)";
        chkParaLlevar.UseVisualStyleBackColor = true;
        // 
        // btnAgregar
        // 
        btnAgregar.Location = new Point(20, 270);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(300, 36);
        btnAgregar.TabIndex = 7;
        btnAgregar.Text = "Agregar";
        btnAgregar.UseVisualStyleBackColor = true;
        btnAgregar.Click += btnAgregar_Click;
        // 
        // btnEliminar
        // 
        btnEliminar.Location = new Point(20, 320);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(300, 36);
        btnEliminar.TabIndex = 8;
        btnEliminar.Text = "Eliminar seleccionado";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click += btnEliminar_Click;
        // 
        // btnVaciar
        // 
        btnVaciar.Location = new Point(20, 370);
        btnVaciar.Name = "btnVaciar";
        btnVaciar.Size = new Size(300, 36);
        btnVaciar.TabIndex = 9;
        btnVaciar.Text = "Vaciar pedidos";
        btnVaciar.UseVisualStyleBackColor = true;
        btnVaciar.Click += btnVaciar_Click;
        // 
        // lblPedidos
        // 
        lblPedidos.AutoSize = true;
        lblPedidos.Location = new Point(400, 25);
        lblPedidos.Name = "lblPedidos";
        lblPedidos.Size = new Size(101, 15);
        lblPedidos.TabIndex = 1;
        lblPedidos.Text = "Pedidos registrados";
        // 
        // gridPedidos
        // 
        gridPedidos.AllowUserToAddRows = false;
        gridPedidos.AllowUserToDeleteRows = false;
        gridPedidos.AllowUserToResizeRows = false;
        gridPedidos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridPedidos.AutoGenerateColumns = false;
        gridPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridPedidos.Columns.AddRange(new DataGridViewColumn[] { colProducto, colCantidad, colParaLlevar, colSubtotal });
        gridPedidos.Location = new Point(400, 50);
        gridPedidos.MultiSelect = false;
        gridPedidos.Name = "gridPedidos";
        gridPedidos.ReadOnly = true;
        gridPedidos.RowHeadersVisible = false;
        gridPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridPedidos.Size = new Size(680, 390);
        gridPedidos.TabIndex = 2;
        gridPedidos.CellFormatting += gridPedidos_CellFormatting;
        // 
        // colProducto
        // 
        colProducto.DataPropertyName = "Producto";
        colProducto.HeaderText = "Producto";
        colProducto.Name = "colProducto";
        colProducto.ReadOnly = true;
        // 
        // colCantidad
        // 
        colCantidad.DataPropertyName = "Cantidad";
        colCantidad.HeaderText = "Cantidad";
        colCantidad.Name = "colCantidad";
        colCantidad.ReadOnly = true;
        // 
        // colParaLlevar
        // 
        colParaLlevar.DataPropertyName = "ParaLlevar";
        colParaLlevar.HeaderText = "Para llevar";
        colParaLlevar.Name = "colParaLlevar";
        colParaLlevar.ReadOnly = true;
        // 
        // colSubtotal
        // 
        colSubtotal.DataPropertyName = "Subtotal";
        colSubtotal.HeaderText = "Subtotal";
        colSubtotal.Name = "colSubtotal";
        colSubtotal.ReadOnly = true;
        // 
        // lblTotal
        // 
        lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTotal.Location = new Point(730, 455);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(350, 30);
        lblTotal.TabIndex = 3;
        lblTotal.Text = "TOTAL: $0.00";
        lblTotal.TextAlign = ContentAlignment.MiddleRight;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 520);
        Controls.Add(lblTotal);
        Controls.Add(gridPedidos);
        Controls.Add(lblPedidos);
        Controls.Add(grpCaptura);
        MinimumSize = new Size(950, 500);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Pedidos de cafetería";
        grpCaptura.ResumeLayout(false);
        grpCaptura.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridPedidos).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
