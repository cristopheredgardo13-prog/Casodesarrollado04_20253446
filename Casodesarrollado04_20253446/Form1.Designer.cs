namespace Casodesarrollado04_20253446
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
            textBox1 = new TextBox();
            label2 = new Label();
            lblfecha = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtNumFact = new TextBox();
            textBox2 = new TextBox();
            NUM_FACTURA = new ColumnHeader();
            FECHA_DE_FACTURACIÓN = new ColumnHeader();
            MONTO_FACTURADO = new ColumnHeader();
            txtFechaFact = new TextBox();
            btnRegistrar = new Button();
            btnCancelar = new Button();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            lblTotalFact = new Label();
            lblTotalSub = new Label();
            lblComision = new Label();
            lvFacturas = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 68);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 0;
            label1.Text = "VENDEDOR";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(113, 65);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(387, 23);
            textBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(586, 73);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 2;
            label2.Text = "FECHA";
            // 
            // lblfecha
            // 
            lblfecha.AutoSize = true;
            lblfecha.Location = new Point(655, 73);
            lblfecha.Name = "lblfecha";
            lblfecha.Size = new Size(49, 15);
            lblfecha.TabIndex = 3;
            lblfecha.Text = "lblfecha";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Comic Sans MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(249, 9);
            label3.Name = "label3";
            label3.Size = new Size(291, 19);
            label3.TabIndex = 4;
            label3.Text = "CONTROL DE FACTURAS DE VENDEDORES";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(319, 108);
            label5.Name = "label5";
            label5.Size = new Size(77, 15);
            label5.TabIndex = 6;
            label5.Text = "FECHA FACT.";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 141);
            label6.Name = "label6";
            label6.Size = new Size(80, 15);
            label6.TabIndex = 7;
            label6.Text = "MONTO FACT";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(30, 108);
            label7.Name = "label7";
            label7.Size = new Size(74, 15);
            label7.TabIndex = 9;
            label7.Text = "N° FACTURA";
            // 
            // txtNumFact
            // 
            txtNumFact.Location = new Point(113, 105);
            txtNumFact.Name = "txtNumFact";
            txtNumFact.Size = new Size(189, 23);
            txtNumFact.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(113, 141);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(189, 23);
            textBox2.TabIndex = 11;
            // 
            // NUM_FACTURA
            // 
            NUM_FACTURA.Text = "NUM_FACTURA";
            NUM_FACTURA.Width = 120;
            // 
            // FECHA_DE_FACTURACIÓN
            // 
            FECHA_DE_FACTURACIÓN.Text = "FECHA_DE_FACTURACIÓN";
            FECHA_DE_FACTURACIÓN.Width = 160;
            // 
            // MONTO_FACTURADO
            // 
            MONTO_FACTURADO.Text = "MONTO_FACTURADO";
            MONTO_FACTURADO.Width = 160;
            // 
            // txtFechaFact
            // 
            txtFechaFact.Location = new Point(406, 105);
            txtFechaFact.Name = "txtFechaFact";
            txtFechaFact.Size = new Size(94, 23);
            txtFechaFact.TabIndex = 13;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(394, 154);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(115, 25);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(515, 154);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(115, 25);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(26, 338);
            label8.Name = "label8";
            label8.Size = new Size(370, 15);
            label8.TabIndex = 16;
            label8.Text = "MONTO ASIGNADOS AL VENDEDOR POR EL REGISTRO DE FACTURAS";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 374);
            label9.Name = "label9";
            label9.Size = new Size(98, 15);
            label9.TabIndex = 17;
            label9.Text = "TOTAL FACTURAS";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(223, 374);
            label10.Name = "label10";
            label10.Size = new Size(98, 15);
            label10.TabIndex = 18;
            label10.Text = "TOTAL FACTURAS";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(430, 374);
            label11.Name = "label11";
            label11.Size = new Size(126, 15);
            label11.TabIndex = 19;
            label11.Text = "COMISIÓN ASIGNADA";
            // 
            // lblTotalFact
            // 
            lblTotalFact.AutoSize = true;
            lblTotalFact.Location = new Point(30, 412);
            lblTotalFact.Name = "lblTotalFact";
            lblTotalFact.Size = new Size(44, 15);
            lblTotalFact.TabIndex = 20;
            lblTotalFact.Text = "label12";
            // 
            // lblTotalSub
            // 
            lblTotalSub.AutoSize = true;
            lblTotalSub.Location = new Point(249, 412);
            lblTotalSub.Name = "lblTotalSub";
            lblTotalSub.Size = new Size(44, 15);
            lblTotalSub.TabIndex = 21;
            lblTotalSub.Text = "label13";
            // 
            // lblComision
            // 
            lblComision.AutoSize = true;
            lblComision.Location = new Point(465, 412);
            lblComision.Name = "lblComision";
            lblComision.Size = new Size(44, 15);
            lblComision.TabIndex = 22;
            lblComision.Text = "label14";
            // 
            // lvFacturas
            // 
            lvFacturas.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            lvFacturas.Location = new Point(30, 185);
            lvFacturas.Name = "lvFacturas";
            lvFacturas.Size = new Size(600, 129);
            lvFacturas.TabIndex = 23;
            lvFacturas.UseCompatibleStateImageBehavior = false;
            lvFacturas.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "NUM_FACTURA";
            columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "FECHA DE FACTURACON";
            columnHeader2.Width = 150;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "MONTO FACTURADO";
            columnHeader3.Width = 150;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lvFacturas);
            Controls.Add(lblComision);
            Controls.Add(lblTotalSub);
            Controls.Add(lblTotalFact);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtFechaFact);
            Controls.Add(textBox2);
            Controls.Add(txtNumFact);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(lblfecha);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Control de Facturas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private Label lblfecha;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtNumFact;
        private TextBox txtMontoFact;
        private Label label7;
        private TextBox textBox2;
        private ListView listView1;
        private TextBox txtFechaFact;
        private Button btnRegistrar;
        private Button btnCancelar;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label lblTotalFact;
        private Label lblTotalSub;
        private Label lblComision;
        private ColumnHeader NUM_FACTURA;
        private ColumnHeader FECHA_DE_FACTURACIÓN;
        private ColumnHeader MONTO_FACTURADO;
        private ListView lvFacturas;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
    }
}
