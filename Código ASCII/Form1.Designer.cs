namespace Código_ASCII
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtCifrar = new System.Windows.Forms.TextBox();
            this.listBoxASCII = new System.Windows.Forms.ListBox();
            this.listBoxASCIICifrado = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnConvertir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ingrese el Texto a Cifrar";
            // 
            // txtCifrar
            // 
            this.txtCifrar.Location = new System.Drawing.Point(47, 57);
            this.txtCifrar.Name = "txtCifrar";
            this.txtCifrar.Size = new System.Drawing.Size(230, 20);
            this.txtCifrar.TabIndex = 1;
            // 
            // listBoxASCII
            // 
            this.listBoxASCII.FormattingEnabled = true;
            this.listBoxASCII.Location = new System.Drawing.Point(47, 111);
            this.listBoxASCII.Name = "listBoxASCII";
            this.listBoxASCII.Size = new System.Drawing.Size(363, 69);
            this.listBoxASCII.TabIndex = 2;
            // 
            // listBoxASCIICifrado
            // 
            this.listBoxASCIICifrado.FormattingEnabled = true;
            this.listBoxASCIICifrado.Location = new System.Drawing.Point(47, 221);
            this.listBoxASCIICifrado.Name = "listBoxASCIICifrado";
            this.listBoxASCIICifrado.Size = new System.Drawing.Size(363, 69);
            this.listBoxASCIICifrado.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(44, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Código ASCII";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(44, 205);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Cifrado";
            // 
            // btnConvertir
            // 
            this.btnConvertir.Location = new System.Drawing.Point(320, 54);
            this.btnConvertir.Name = "btnConvertir";
            this.btnConvertir.Size = new System.Drawing.Size(75, 23);
            this.btnConvertir.TabIndex = 6;
            this.btnConvertir.Text = "Convertir";
            this.btnConvertir.UseVisualStyleBackColor = true;
            this.btnConvertir.Click += new System.EventHandler(this.btnConvertir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(464, 450);
            this.Controls.Add(this.btnConvertir);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.listBoxASCIICifrado);
            this.Controls.Add(this.listBoxASCII);
            this.Controls.Add(this.txtCifrar);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCifrar;
        private System.Windows.Forms.ListBox listBoxASCII;
        private System.Windows.Forms.ListBox listBoxASCIICifrado;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnConvertir;
    }
}

