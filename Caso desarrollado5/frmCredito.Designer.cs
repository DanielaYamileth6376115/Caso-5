namespace Caso_desarrollado5
{
    partial class frmCredito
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
            txtCliente = new TextBox();
            label3 = new Label();
            txtRuc = new TextBox();
            label4 = new Label();
            lblFecha = new Label();
            label6 = new Label();
            lblHora = new Label();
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
            label11 = new Label();
            label12 = new Label();
            cboLetras = new ComboBox();
            btnMostrar = new Button();
            lvResumen = new ListView();
            colLetra = new ColumnHeader();
            colMonto = new ColumnHeader();
            label13 = new Label();
            lblMonto = new Label();
            btnSalir = new Button();
            btnCredito = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(79, 33);
            label1.Name = "label1";
            label1.Size = new Size(144, 20);
            label1.TabIndex = 0;
            label1.Text = "DATOS DEL CLIENTE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(79, 76);
            label2.Name = "label2";
            label2.Size = new Size(186, 20);
            label2.TabIndex = 1;
            label2.Text = "CLIENTE O RAZON SOCIAL";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(79, 109);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(423, 27);
            txtCliente.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(521, 76);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 3;
            label3.Text = "RUC";
            // 
            // txtRuc
            // 
            txtRuc.Location = new Point(521, 109);
            txtRuc.Name = "txtRuc";
            txtRuc.Size = new Size(104, 27);
            txtRuc.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(664, 76);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 5;
            label4.Text = "FECHA";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(664, 116);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(54, 20);
            lblFecha.TabIndex = 6;
            lblFecha.Text = "FECHA";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(797, 76);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 7;
            label6.Text = "HORA";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Location = new Point(797, 116);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(50, 20);
            lblHora.TabIndex = 8;
            lblHora.Text = "HORA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(79, 182);
            label8.Name = "label8";
            label8.Size = new Size(148, 20);
            label8.TabIndex = 9;
            label8.Text = "DATOS DE LA VENTA";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(79, 224);
            label9.Name = "label9";
            label9.Size = new Size(197, 20);
            label9.TabIndex = 10;
            label9.Text = "SELECCIONE UN PRODUCTO";
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(79, 257);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(285, 28);
            cboProducto.TabIndex = 11;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(419, 224);
            label10.Name = "label10";
            label10.Size = new Size(168, 20);
            label10.TabIndex = 12;
            label10.Text = "CANTIDAD SOLICITADA";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(419, 258);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(123, 27);
            txtCantidad.TabIndex = 13;
            // 
            // btnAdquirir
            // 
            btnAdquirir.Location = new Point(705, 235);
            btnAdquirir.Name = "btnAdquirir";
            btnAdquirir.Size = new Size(142, 29);
            btnAdquirir.TabIndex = 14;
            btnAdquirir.Text = "ADQUIRIR";
            btnAdquirir.UseVisualStyleBackColor = true;
            btnAdquirir.Click += btnAdquirir_Click;
            // 
            // lvDetalle
            // 
            lvDetalle.Columns.AddRange(new ColumnHeader[] { Col, colDesc, colCantidad, colPrecio, colSubtotal });
            lvDetalle.Location = new Point(79, 319);
            lvDetalle.Name = "lvDetalle";
            lvDetalle.Size = new Size(768, 121);
            lvDetalle.TabIndex = 15;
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
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(79, 473);
            label11.Name = "label11";
            label11.Size = new Size(172, 20);
            label11.TabIndex = 16;
            label11.Text = "OPCIONES DEL CREDITO";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(79, 524);
            label12.Name = "label12";
            label12.Size = new Size(125, 20);
            label12.TabIndex = 17;
            label12.Text = "Seleccionar letras";
            // 
            // cboLetras
            // 
            cboLetras.FormattingEnabled = true;
            cboLetras.Location = new Point(79, 559);
            cboLetras.Name = "cboLetras";
            cboLetras.Size = new Size(154, 28);
            cboLetras.TabIndex = 18;
            // 
            // btnMostrar
            // 
            btnMostrar.ForeColor = Color.Black;
            btnMostrar.Location = new Point(79, 602);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(197, 29);
            btnMostrar.TabIndex = 19;
            btnMostrar.Text = "MOSTRAR RESUMEN";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // lvResumen
            // 
            lvResumen.Columns.AddRange(new ColumnHeader[] { colLetra, colMonto });
            lvResumen.Location = new Point(294, 473);
            lvResumen.Name = "lvResumen";
            lvResumen.Size = new Size(475, 158);
            lvResumen.TabIndex = 20;
            lvResumen.UseCompatibleStateImageBehavior = false;
            lvResumen.View = View.Details;
            // 
            // colLetra
            // 
            colLetra.Text = "N° Letra";
            colLetra.Width = 235;
            // 
            // colMonto
            // 
            colMonto.Text = "Monto";
            colMonto.Width = 235;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(797, 473);
            label13.Name = "label13";
            label13.Size = new Size(126, 20);
            label13.TabIndex = 21;
            label13.Text = "MONTO A PAGAR";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(806, 524);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(110, 20);
            lblMonto.TabIndex = 22;
            lblMonto.Text = "NETO A PAGAR";
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Tan;
            btnSalir.Location = new Point(879, 662);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(160, 42);
            btnSalir.TabIndex = 28;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnCredito
            // 
            btnCredito.BackColor = Color.Tan;
            btnCredito.Location = new Point(673, 662);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(174, 42);
            btnCredito.TabIndex = 29;
            btnCredito.Text = "VENTA AL CONTADO";
            btnCredito.UseVisualStyleBackColor = false;
            btnCredito.Click += btnCredito_Click;
            // 
            // frmCredito
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PapayaWhip;
            ClientSize = new Size(1080, 743);
            Controls.Add(btnCredito);
            Controls.Add(btnSalir);
            Controls.Add(lblMonto);
            Controls.Add(label13);
            Controls.Add(lvResumen);
            Controls.Add(btnMostrar);
            Controls.Add(cboLetras);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(lvDetalle);
            Controls.Add(btnAdquirir);
            Controls.Add(txtCantidad);
            Controls.Add(label10);
            Controls.Add(cboProducto);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(lblHora);
            Controls.Add(label6);
            Controls.Add(lblFecha);
            Controls.Add(label4);
            Controls.Add(txtRuc);
            Controls.Add(label3);
            Controls.Add(txtCliente);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmCredito";
            Text = "frmCredito";
            Load += frmCredito_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCliente;
        private Label label3;
        private TextBox txtRuc;
        private Label label4;
        private Label lblFecha;
        private Label label6;
        private Label lblHora;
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
        private Label label11;
        private Label label12;
        private ComboBox cboLetras;
        private Button btnMostrar;
        private ListView lvResumen;
        private ColumnHeader colLetra;
        private ColumnHeader colMonto;
        private Label label13;
        private Label lblMonto;
        private Button btnSalir;
        private Button btnCredito;
    }
}