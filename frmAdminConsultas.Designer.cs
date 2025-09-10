namespace ClickStoreOwenArieGribov898160
{
    partial class frmAdminConsultas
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbEstadoPedido = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            txtFiltroIdPedido = new TextBox();
            dgvPedidosConsultas = new DataGridView();
            btnFiltrar = new Button();
            btnMarcarComoPagado = new Button();
            btnCancelar = new Button();
            btnAceptar = new Button();
            codiPedido = new DataGridViewTextBoxColumn();
            selectDetalle = new DataGridViewCheckBoxColumn();
            selectPagado = new DataGridViewCheckBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidosConsultas).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtFiltroIdPedido);
            groupBox1.Controls.Add(dateTimePicker2);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(btnFiltrar);
            groupBox1.Controls.Add(cmbEstadoPedido);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(61, 47);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(648, 219);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtros de Busqueda";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 40);
            label1.Name = "label1";
            label1.Size = new Size(104, 15);
            label1.TabIndex = 1;
            label1.Text = "Estado del Pedido:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 132);
            label2.Name = "label2";
            label2.Size = new Size(105, 15);
            label2.TabIndex = 2;
            label2.Text = "Codigo del Pedido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 88);
            label3.Name = "label3";
            label3.Size = new Size(99, 15);
            label3.TabIndex = 3;
            label3.Text = "Rango de Fechas:";
            // 
            // cmbEstadoPedido
            // 
            cmbEstadoPedido.FormattingEnabled = true;
            cmbEstadoPedido.Location = new Point(148, 37);
            cmbEstadoPedido.Name = "cmbEstadoPedido";
            cmbEstadoPedido.Size = new Size(121, 23);
            cmbEstadoPedido.TabIndex = 4;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(384, 80);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 5;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(148, 80);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(200, 23);
            dateTimePicker2.TabIndex = 6;
            // 
            // txtFiltroIdPedido
            // 
            txtFiltroIdPedido.Location = new Point(148, 129);
            txtFiltroIdPedido.Name = "txtFiltroIdPedido";
            txtFiltroIdPedido.Size = new Size(121, 23);
            txtFiltroIdPedido.TabIndex = 1;
            // 
            // dgvPedidosConsultas
            // 
            dgvPedidosConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidosConsultas.Columns.AddRange(new DataGridViewColumn[] { codiPedido, selectDetalle, selectPagado });
            dgvPedidosConsultas.Location = new Point(89, 288);
            dgvPedidosConsultas.Name = "dgvPedidosConsultas";
            dgvPedidosConsultas.RowTemplate.Height = 25;
            dgvPedidosConsultas.Size = new Size(348, 150);
            dgvPedidosConsultas.TabIndex = 1;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(318, 169);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(170, 23);
            btnFiltrar.TabIndex = 2;
            btnFiltrar.Text = "Aplicar Filtros";
            btnFiltrar.UseVisualStyleBackColor = true;
            // 
            // btnMarcarComoPagado
            // 
            btnMarcarComoPagado.Location = new Point(474, 352);
            btnMarcarComoPagado.Name = "btnMarcarComoPagado";
            btnMarcarComoPagado.Size = new Size(171, 23);
            btnMarcarComoPagado.TabIndex = 3;
            btnMarcarComoPagado.Text = "Marcar Pago Recibido";
            btnMarcarComoPagado.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(474, 398);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(171, 23);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cerrar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(474, 302);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(171, 23);
            btnAceptar.TabIndex = 5;
            btnAceptar.Text = "Ver Detalle";
            btnAceptar.UseVisualStyleBackColor = true;
            // 
            // codiPedido
            // 
            codiPedido.HeaderText = "Codigo de Pedido";
            codiPedido.Name = "codiPedido";
            // 
            // selectDetalle
            // 
            selectDetalle.HeaderText = "Detalle";
            selectDetalle.Name = "selectDetalle";
            // 
            // selectPagado
            // 
            selectPagado.HeaderText = "Pagado";
            selectPagado.Name = "selectPagado";
            // 
            // frmAdminConsultas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(btnMarcarComoPagado);
            Controls.Add(dgvPedidosConsultas);
            Controls.Add(groupBox1);
            Name = "frmAdminConsultas";
            Text = "Consulta de Pedidos y Pagos";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidosConsultas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cmbEstadoPedido;
        private Label label2;
        private Label label3;
        private Label label1;
        private TextBox txtFiltroIdPedido;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private Button btnFiltrar;
        private DataGridView dgvPedidosConsultas;
        private Button btnMarcarComoPagado;
        private Button btnCancelar;
        private Button btnAceptar;
        private DataGridViewTextBoxColumn codiPedido;
        private DataGridViewCheckBoxColumn selectDetalle;
        private DataGridViewCheckBoxColumn selectPagado;
    }
}