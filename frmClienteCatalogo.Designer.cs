namespace ClickStoreOwenArieGribov898160
{
    partial class frmClienteCatalogo
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBuscarProducto = new Button();
            label1 = new Label();
            txtBusquedaProducto = new TextBox();
            label2 = new Label();
            lblTotal = new Label();
            dgvCatalogo = new DataGridView();
            dgvCarrito = new DataGridView();
            btnQuitarDelCarrito = new Button();
            btnRealizarPedido = new Button();
            codProductos = new DataGridViewTextBoxColumn();
            idCantSelect = new DataGridViewTextBoxColumn();
            idPrecioTot = new DataGridViewTextBoxColumn();
            BloqueSel = new DataGridViewCheckBoxColumn();
            btnAgregarSeleccionado = new Button();
            codProducto = new DataGridViewTextBoxColumn();
            idDescripcion = new DataGridViewTextBoxColumn();
            idCantidad = new DataGridViewComboBoxColumn();
            idPrecio = new DataGridViewTextBoxColumn();
            selectProduct = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            SuspendLayout();
            // 
            // btnBuscarProducto
            // 
            btnBuscarProducto.Location = new Point(279, 61);
            btnBuscarProducto.Name = "btnBuscarProducto";
            btnBuscarProducto.Size = new Size(90, 26);
            btnBuscarProducto.TabIndex = 0;
            btnBuscarProducto.Text = "Buscar";
            btnBuscarProducto.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 64);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 1;
            label1.Text = "Buscar producto";
            // 
            // txtBusquedaProducto
            // 
            txtBusquedaProducto.Location = new Point(160, 61);
            txtBusquedaProducto.Name = "txtBusquedaProducto";
            txtBusquedaProducto.Size = new Size(100, 23);
            txtBusquedaProducto.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(789, 64);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 3;
            label2.Text = "Mi Carrito";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(726, 368);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(44, 15);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total: $";
            // 
            // dgvCatalogo
            // 
            dgvCatalogo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatalogo.Columns.AddRange(new DataGridViewColumn[] { codProducto, idDescripcion, idCantidad, idPrecio, selectProduct });
            dgvCatalogo.Location = new Point(12, 113);
            dgvCatalogo.Name = "dgvCatalogo";
            dgvCatalogo.RowTemplate.Height = 25;
            dgvCatalogo.Size = new Size(522, 150);
            dgvCatalogo.TabIndex = 5;
            // 
            // dgvCarrito
            // 
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.Columns.AddRange(new DataGridViewColumn[] { codProductos, idCantSelect, idPrecioTot, BloqueSel });
            dgvCarrito.Location = new Point(593, 113);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.RowTemplate.Height = 25;
            dgvCarrito.Size = new Size(436, 150);
            dgvCarrito.TabIndex = 6;
            // 
            // btnQuitarDelCarrito
            // 
            btnQuitarDelCarrito.Location = new Point(762, 286);
            btnQuitarDelCarrito.Name = "btnQuitarDelCarrito";
            btnQuitarDelCarrito.Size = new Size(140, 23);
            btnQuitarDelCarrito.TabIndex = 7;
            btnQuitarDelCarrito.Text = "Quitar Seleccionado";
            btnQuitarDelCarrito.UseVisualStyleBackColor = true;
            // 
            // btnRealizarPedido
            // 
            btnRealizarPedido.Location = new Point(762, 395);
            btnRealizarPedido.Name = "btnRealizarPedido";
            btnRealizarPedido.Size = new Size(140, 23);
            btnRealizarPedido.TabIndex = 8;
            btnRealizarPedido.Text = "Realizar Pedido";
            btnRealizarPedido.UseVisualStyleBackColor = true;
            // 
            // codProductos
            // 
            codProductos.HeaderText = "Producto";
            codProductos.Name = "codProductos";
            // 
            // idCantSelect
            // 
            idCantSelect.HeaderText = "Cantidad Seleccionada";
            idCantSelect.Name = "idCantSelect";
            // 
            // idPrecioTot
            // 
            idPrecioTot.HeaderText = "Precio Total";
            idPrecioTot.Name = "idPrecioTot";
            // 
            // BloqueSel
            // 
            BloqueSel.HeaderText = "";
            BloqueSel.Name = "BloqueSel";
            // 
            // btnAgregarSeleccionado
            // 
            btnAgregarSeleccionado.Location = new Point(185, 286);
            btnAgregarSeleccionado.Name = "btnAgregarSeleccionado";
            btnAgregarSeleccionado.Size = new Size(184, 23);
            btnAgregarSeleccionado.TabIndex = 9;
            btnAgregarSeleccionado.Text = "Agregar Seleccionado";
            btnAgregarSeleccionado.UseVisualStyleBackColor = true;
            // 
            // codProducto
            // 
            codProducto.HeaderText = "Producto";
            codProducto.Name = "codProducto";
            // 
            // idDescripcion
            // 
            idDescripcion.HeaderText = "Descripcion";
            idDescripcion.Name = "idDescripcion";
            // 
            // idCantidad
            // 
            idCantidad.HeaderText = "Cantidad";
            idCantidad.Name = "idCantidad";
            idCantidad.Resizable = DataGridViewTriState.True;
            idCantidad.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // idPrecio
            // 
            idPrecio.HeaderText = "Precio";
            idPrecio.Name = "idPrecio";
            // 
            // selectProduct
            // 
            selectProduct.HeaderText = "";
            selectProduct.Name = "selectProduct";
            // 
            // frmClienteCatalogo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1068, 522);
            Controls.Add(btnAgregarSeleccionado);
            Controls.Add(btnRealizarPedido);
            Controls.Add(btnQuitarDelCarrito);
            Controls.Add(dgvCarrito);
            Controls.Add(dgvCatalogo);
            Controls.Add(lblTotal);
            Controls.Add(label2);
            Controls.Add(txtBusquedaProducto);
            Controls.Add(label1);
            Controls.Add(btnBuscarProducto);
            Name = "frmClienteCatalogo";
            Text = "ClickStore - Catálogo de Productos";
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBuscarProducto;
        private Label label1;
        private TextBox txtBusquedaProducto;
        private Label label2;
        private Label lblTotal;
        private DataGridView dgvCatalogo;
        private DataGridView dgvCarrito;
        private Button btnQuitarDelCarrito;
        private Button btnRealizarPedido;
        private DataGridViewTextBoxColumn codProductos;
        private DataGridViewTextBoxColumn idCantSelect;
        private DataGridViewTextBoxColumn idPrecioTot;
        private DataGridViewCheckBoxColumn BloqueSel;
        private Button btnAgregarSeleccionado;
        private DataGridViewTextBoxColumn codProducto;
        private DataGridViewTextBoxColumn idDescripcion;
        private DataGridViewComboBoxColumn idCantidad;
        private DataGridViewTextBoxColumn idPrecio;
        private DataGridViewCheckBoxColumn selectProduct;
    }
}