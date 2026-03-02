namespace Caso_desarrollado5
{
    partial class Form1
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
            label1 = new Label();
            btnCredito = new Button();
            btnContado = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(199, 29);
            label1.Name = "label1";
            label1.Size = new Size(165, 20);
            label1.TabIndex = 0;
            label1.Text = "VENTA DE PRODUCTOS";
            // 
            // btnCredito
            // 
            btnCredito.Location = new Point(47, 106);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(174, 29);
            btnCredito.TabIndex = 1;
            btnCredito.Text = "VENTA AL CREDITO";
            btnCredito.UseVisualStyleBackColor = true;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnContado
            // 
            btnContado.Location = new Point(348, 106);
            btnContado.Name = "btnContado";
            btnContado.Size = new Size(174, 29);
            btnContado.TabIndex = 2;
            btnContado.Text = "VENTA AL CONTADO";
            btnContado.UseVisualStyleBackColor = true;
            btnContado.Click += btnContado_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(574, 220);
            Controls.Add(btnContado);
            Controls.Add(btnCredito);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Formulario Principal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnCredito;
        private Button btnContado;
    }
}
