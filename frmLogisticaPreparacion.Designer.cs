namespace ClickStoreOwenArieGribov898160
{
    partial class frmLogisticaPreparacion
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
            btnMarcarComoPreparado = new Button();
            btnImprimirEtiqueta = new Button();
            label1 = new Label();
            dgvPedidosAPreparar = new DataGridView();
            codPedido = new DataGridViewTextBoxColumn();
            selectPedido = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvPedidosAPreparar).BeginInit();
            SuspendLayout();
            // 
            // btnMarcarComoPreparado
            // 
            btnMarcarComoPreparado.Location = new Point(314, 288);
            btnMarcarComoPreparado.Name = "btnMarcarComoPreparado";
            btnMarcarComoPreparado.Size = new Size(164, 23);
            btnMarcarComoPreparado.TabIndex = 0;
            btnMarcarComoPreparado.Text = "Marcar como Preparado";
            btnMarcarComoPreparado.UseVisualStyleBackColor = true;
            // 
            // btnImprimirEtiqueta
            // 
            btnImprimirEtiqueta.Location = new Point(314, 347);
            btnImprimirEtiqueta.Name = "btnImprimirEtiqueta";
            btnImprimirEtiqueta.Size = new Size(164, 23);
            btnImprimirEtiqueta.TabIndex = 1;
            btnImprimirEtiqueta.Text = "Imprimir Etiqueta";
            btnImprimirEtiqueta.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(284, 45);
            label1.Name = "label1";
            label1.Size = new Size(194, 15);
            label1.TabIndex = 2;
            label1.Text = "Pedidos Confirmados para Preparar";
            // 
            // dgvPedidosAPreparar
            // 
            dgvPedidosAPreparar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidosAPreparar.Columns.AddRange(new DataGridViewColumn[] { codPedido, selectPedido });
            dgvPedidosAPreparar.Location = new Point(275, 100);
            dgvPedidosAPreparar.Name = "dgvPedidosAPreparar";
            dgvPedidosAPreparar.RowTemplate.Height = 25;
            dgvPedidosAPreparar.Size = new Size(240, 150);
            dgvPedidosAPreparar.TabIndex = 3;
            // 
            // codPedido
            // 
            codPedido.HeaderText = "Codigo de Pedido";
            codPedido.Name = "codPedido";
            // 
            // selectPedido
            // 
            selectPedido.HeaderText = "";
            selectPedido.Name = "selectPedido";
            // 
            // frmLogisticaPreparacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvPedidosAPreparar);
            Controls.Add(label1);
            Controls.Add(btnImprimirEtiqueta);
            Controls.Add(btnMarcarComoPreparado);
            Name = "frmLogisticaPreparacion";
            Text = "Preparación de Paquetes";
            ((System.ComponentModel.ISupportInitialize)dgvPedidosAPreparar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMarcarComoPreparado;
        private Button btnImprimirEtiqueta;
        private Label label1;
        private DataGridView dgvPedidosAPreparar;
        private DataGridViewTextBoxColumn codPedido;
        private DataGridViewCheckBoxColumn selectPedido;
    }
}