namespace ClickStoreOwenArieGribov898160
{
    partial class frmRepartidorRuta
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
            btnIniciarRuta = new Button();
            btnFinalizarRuta = new Button();
            dgvRutaEntrega = new DataGridView();
            label1 = new Label();
            dtpFechaReparto = new DateTimePicker();
            codPedido = new DataGridViewTextBoxColumn();
            selectEntregas = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvRutaEntrega).BeginInit();
            SuspendLayout();
            // 
            // btnIniciarRuta
            // 
            btnIniciarRuta.Location = new Point(309, 309);
            btnIniciarRuta.Name = "btnIniciarRuta";
            btnIniciarRuta.Size = new Size(200, 23);
            btnIniciarRuta.TabIndex = 0;
            btnIniciarRuta.Text = "Cargar Ruta del Día";
            btnIniciarRuta.UseVisualStyleBackColor = true;
            // 
            // btnFinalizarRuta
            // 
            btnFinalizarRuta.Location = new Point(309, 356);
            btnFinalizarRuta.Name = "btnFinalizarRuta";
            btnFinalizarRuta.Size = new Size(200, 23);
            btnFinalizarRuta.TabIndex = 1;
            btnFinalizarRuta.Text = "Finalizar y Guardar Cambios";
            btnFinalizarRuta.UseVisualStyleBackColor = true;
            // 
            // dgvRutaEntrega
            // 
            dgvRutaEntrega.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRutaEntrega.Columns.AddRange(new DataGridViewColumn[] { codPedido, selectEntregas });
            dgvRutaEntrega.Location = new Point(291, 124);
            dgvRutaEntrega.Name = "dgvRutaEntrega";
            dgvRutaEntrega.RowTemplate.Height = 25;
            dgvRutaEntrega.Size = new Size(240, 150);
            dgvRutaEntrega.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(356, 38);
            label1.Name = "label1";
            label1.Size = new Size(98, 15);
            label1.TabIndex = 3;
            label1.Text = "Fecha de Reparto";
            // 
            // dtpFechaReparto
            // 
            dtpFechaReparto.Location = new Point(291, 74);
            dtpFechaReparto.Name = "dtpFechaReparto";
            dtpFechaReparto.Size = new Size(240, 23);
            dtpFechaReparto.TabIndex = 4;
            // 
            // codPedido
            // 
            codPedido.HeaderText = "Codigo de Pedido";
            codPedido.Name = "codPedido";
            // 
            // selectEntregas
            // 
            selectEntregas.HeaderText = "Entrega";
            selectEntregas.Name = "selectEntregas";
            // 
            // frmRepartidorRuta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(dtpFechaReparto);
            Controls.Add(label1);
            Controls.Add(dgvRutaEntrega);
            Controls.Add(btnFinalizarRuta);
            Controls.Add(btnIniciarRuta);
            Name = "frmRepartidorRuta";
            Text = "Hoja de Ruta de Entregas";
            ((System.ComponentModel.ISupportInitialize)dgvRutaEntrega).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIniciarRuta;
        private Button btnFinalizarRuta;
        private DataGridView dgvRutaEntrega;
        private Label label1;
        private DataGridViewTextBoxColumn codPedido;
        private DataGridViewCheckBoxColumn selectEntregas;
        private DateTimePicker dtpFechaReparto;
    }
}