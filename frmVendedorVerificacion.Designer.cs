namespace ClickStoreOwenArieGribov898160
{
    partial class frmVendedorVerificacion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dgvPedidosPendientes = new DataGridView();
            btnConfirmarPedido = new Button();
            btnRechazarPedido = new Button();
            groupBox1 = new GroupBox();
            codPedido = new DataGridViewTextBoxColumn();
            codProducto = new DataGridViewTextBoxColumn();
            idDescripcion = new DataGridViewTextBoxColumn();
            cantSolci = new DataGridViewTextBoxColumn();
            idCantStock = new DataGridViewTextBoxColumn();
            idPrecio = new DataGridViewTextBoxColumn();
            selectPedido = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvPedidosPendientes).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(302, 24);
            label1.Name = "label1";
            label1.Size = new Size(190, 15);
            label1.TabIndex = 0;
            label1.Text = "Pedidos Pendientes de Verificación";
            // 
            // dgvPedidosPendientes
            // 
            dgvPedidosPendientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidosPendientes.Columns.AddRange(new DataGridViewColumn[] { codPedido, codProducto, idDescripcion, cantSolci, idCantStock, idPrecio, selectPedido });
            dgvPedidosPendientes.Location = new Point(38, 36);
            dgvPedidosPendientes.Name = "dgvPedidosPendientes";
            dgvPedidosPendientes.RowTemplate.Height = 25;
            dgvPedidosPendientes.Size = new Size(746, 145);
            dgvPedidosPendientes.TabIndex = 1;
            // 
            // btnConfirmarPedido
            // 
            btnConfirmarPedido.Location = new Point(198, 291);
            btnConfirmarPedido.Name = "btnConfirmarPedido";
            btnConfirmarPedido.Size = new Size(152, 23);
            btnConfirmarPedido.TabIndex = 2;
            btnConfirmarPedido.Text = "Confirmar Pedido";
            btnConfirmarPedido.UseVisualStyleBackColor = true;
            // 
            // btnRechazarPedido
            // 
            btnRechazarPedido.Location = new Point(458, 291);
            btnRechazarPedido.Name = "btnRechazarPedido";
            btnRechazarPedido.Size = new Size(191, 23);
            btnRechazarPedido.TabIndex = 3;
            btnRechazarPedido.Text = "Rechazar Pedido";
            btnRechazarPedido.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvPedidosPendientes);
            groupBox1.Location = new Point(39, 68);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(856, 203);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Detalle del Pedido";
            // 
            // codPedido
            // 
            codPedido.HeaderText = "Codigo del Pedido";
            codPedido.Name = "codPedido";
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
            // cantSolci
            // 
            cantSolci.HeaderText = "Cantidad solicitada";
            cantSolci.Name = "cantSolci";
            // 
            // idCantStock
            // 
            idCantStock.HeaderText = "Cantidad en Stock";
            idCantStock.Name = "idCantStock";
            // 
            // idPrecio
            // 
            idPrecio.HeaderText = "Precio";
            idPrecio.Name = "idPrecio";
            // 
            // selectPedido
            // 
            selectPedido.HeaderText = "Pedido";
            selectPedido.Name = "selectPedido";
            // 
            // frmVendedorVerificacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1003, 484);
            Controls.Add(groupBox1);
            Controls.Add(btnRechazarPedido);
            Controls.Add(btnConfirmarPedido);
            Controls.Add(label1);
            Name = "frmVendedorVerificacion";
            Text = "Verificación de Pedidos";
            ((System.ComponentModel.ISupportInitialize)dgvPedidosPendientes).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvPedidosPendientes;
        private Button btnConfirmarPedido;
        private Button btnRechazarPedido;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn codPedido;
        private DataGridViewTextBoxColumn codProducto;
        private DataGridViewTextBoxColumn idDescripcion;
        private DataGridViewTextBoxColumn cantSolci;
        private DataGridViewTextBoxColumn idCantStock;
        private DataGridViewTextBoxColumn idPrecio;
        private DataGridViewCheckBoxColumn selectPedido;
    }
}