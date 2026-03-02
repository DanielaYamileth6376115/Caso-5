namespace Caso_desarrollado5
{
    partial class frmContado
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
            label2 = new Label();
            label3 = new Label();
            txtCliente = new TextBox();
            label4 = new Label();
            txtRuc = new TextBox();
            lblFecha = new Label();
            label5 = new Label();
            lblHora = new Label();
            label6 = new Label();
            label8 = new Label();
            label9 = new Label();
            cboProducto = new ComboBox();
            label10 = new Label();
            txtCantidad = new TextBox();
            btnAdquirir = new Button();
            lvDetalle = new ListView();
            Col = new ColumnHeader();
            colDesc = new ColumnHeader();
            colCantidad = new ColumnHeader();
            colPrecio = new ColumnHeader();
            colSubtotal = new ColumnHeader();
            lblMonto = new Label();
            lblNeto = new Label();
            label11 = new Label();
            lstResumen = new ListBox();
            btnSalir = new Button();
            btnCredito = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 28);
            label1.Name = "label1";
            label1.Size = new Size(260, 20);
            label1.TabIndex = 0;
            label1.Text = "VENTA DE PRODUCTOS AL CONTADO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 86);
            label2.Name = "label2";
            label2.Size = new Size(144, 20);
            label2.TabIndex = 1;
            label2.Text = "DATOS DEL CLIENTE";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 125);
            label3.Name = "label3";
            label3.Size = new Size(186, 20);
            label3.TabIndex = 2;
            label3.Text = "CLIENTE O RAZON SOCIAL";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(60, 165);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(423, 27);
            txtCliente.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(527, 125);
            label4.Name = "label4";
            label4.Size = new Size(37, 20);
            label4.TabIndex = 4;
            label4.Text = "RUC";
            // 
            // txtRuc
            // 
            txtRuc.Location = new Point(527, 165);
            txtRuc.Name = "txtRuc";
            txtRuc.Size = new Size(125, 27);
            txtRuc.TabIndex = 5;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(697, 168);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(54, 20);
            lblFecha.TabIndex = 7;
            lblFecha.Text = "FECHA";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(697, 125);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 8;
            label5.Text = "FECHA";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(805, 168);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(50, 20);
            lblHora.TabIndex = 9;
            lblHora.Text = "HORA";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(805, 125);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 10;
            label6.Text = "HORA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(60, 240);
            label8.Name = "label8";
            label8.Size = new Size(148, 20);
            label8.TabIndex = 11;
            label8.Text = "DATOS DE LA VENTA";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(60, 282);
            label9.Name = "label9";
            label9.Size = new Size(197, 20);
            label9.TabIndex = 12;
            label9.Text = "SELECCIONE UN PRODUCTO";
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(60, 328);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(285, 28);
            cboProducto.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(396, 282);
            label10.Name = "label10";
            label10.Size = new Size(168, 20);
            label10.TabIndex = 14;
            label10.Text = "CANTIDAD SOLICITADA";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(396, 329);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(123, 27);
            txtCantidad.TabIndex = 15;
            // 
            // btnAdquirir
            // 
            btnAdquirir.Location = new Point(693, 302);
            btnAdquirir.Name = "btnAdquirir";
            btnAdquirir.Size = new Size(142, 29);
            btnAdquirir.TabIndex = 16;
            btnAdquirir.Text = "ADQUIRIR";
            btnAdquirir.UseVisualStyleBackColor = true;
            btnAdquirir.Click += btnAdquirir_Click;
            // 
            // lvDetalle
            // 
            lvDetalle.Columns.AddRange(new ColumnHeader[] { Col, colDesc, colCantidad, colPrecio, colSubtotal });
            lvDetalle.Location = new Point(60, 378);
            lvDetalle.Name = "lvDetalle";
            lvDetalle.Size = new Size(775, 121);
            lvDetalle.TabIndex = 17;
            lvDetalle.UseCompatibleStateImageBehavior = false;
            lvDetalle.View = View.Details;
            // 
            // Col
            // 
            Col.Text = "ITEM";
            Col.Width = 70;
            // 
            // colDesc
            // 
            colDesc.Text = "DESCRIPCION DEL PRODUCTO";
            colDesc.Width = 240;
            // 
            // colCantidad
            // 
            colCantidad.Text = "CANTIDAD";
            colCantidad.Width = 170;
            // 
            // colPrecio
            // 
            colPrecio.Text = "PRECIO";
            colPrecio.Width = 170;
            // 
            // colSubtotal
            // 
            colSubtotal.Text = "SUBTOTAL";
            colSubtotal.Width = 119;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(628, 530);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(110, 20);
            lblMonto.TabIndex = 23;
            lblMonto.Text = "NETO A PAGAR";
            // 
            // lblNeto
            // 
            lblNeto.AutoSize = true;
            lblNeto.Location = new Point(628, 565);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(110, 20);
            lblNeto.TabIndex = 24;
            lblNeto.Text = "NETO A PAGAR";
            lblNeto.Click += label7_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(60, 530);
            label11.Name = "label11";
            label11.Size = new Size(76, 20);
            label11.TabIndex = 25;
            label11.Text = "RESUMEN";
            // 
            // lstResumen
            // 
            lstResumen.FormattingEnabled = true;
            lstResumen.Location = new Point(60, 565);
            lstResumen.Name = "lstResumen";
            lstResumen.Size = new Size(351, 144);
            lstResumen.TabIndex = 26;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LightGray;
            btnSalir.Location = new Point(761, 667);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(160, 42);
            btnSalir.TabIndex = 27;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnCredito
            // 
            btnCredito.BackColor = Color.Gainsboro;
            btnCredito.Location = new Point(548, 667);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(174, 42);
            btnCredito.TabIndex = 28;
            btnCredito.Text = "VENTA AL CREDITO";
            btnCredito.UseVisualStyleBackColor = false;
            btnCredito.Click += btnCredito_Click;
            // 
            // frmContado
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(972, 782);
            Controls.Add(btnCredito);
            Controls.Add(btnSalir);
            Controls.Add(lstResumen);
            Controls.Add(label11);
            Controls.Add(lblNeto);
            Controls.Add(lblMonto);
            Controls.Add(lvDetalle);
            Controls.Add(btnAdquirir);
            Controls.Add(txtCantidad);
            Controls.Add(label10);
            Controls.Add(cboProducto);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(lblHora);
            Controls.Add(label5);
            Controls.Add(lblFecha);
            Controls.Add(txtRuc);
            Controls.Add(label4);
            Controls.Add(txtCliente);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmContado";
            Text = "frmContado";
            Load += frmContado_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtCliente;
        private Label label4;
        private TextBox txtRuc;
        private Label lblFecha;
        private Label label5;
        private Label lblHora;
        private Label label6;
        private Label label8;
        private Label label9;
        private ComboBox cboProducto;
        private Label label10;
        private TextBox txtCantidad;
        private Button btnAdquirir;
        private ListView lvDetalle;
        private ColumnHeader Col;
        private ColumnHeader colDesc;
        private ColumnHeader colCantidad;
        private ColumnHeader colPrecio;
        private ColumnHeader colSubtotal;
        private Label lblMonto;
        private Label lblNeto;
        private Label label11;
        private ListBox lstResumen;
        private Button btnSalir;
        private Button btnCredito;
    }
}