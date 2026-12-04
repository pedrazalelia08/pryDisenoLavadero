namespace pryDisenoLavadero
{
    partial class frmLavados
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
            lblNombre = new Label();
            txtCliente = new TextBox();
            lblServicio = new Label();
            cmbServicio = new ComboBox();
            lblPatente = new Label();
            lblCantidaddevehículos = new Label();
            txtPatente = new TextBox();
            txtVehículos = new TextBox();
            groupBox1 = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblTotal = new Label();
            lblSubtotal = new Label();
            label9 = new Label();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            grpDatos = new GroupBox();
            chkClienteFrecuente = new CheckBox();
            groupBox3 = new GroupBox();
            rbExpress = new RadioButton();
            rbNormal = new RadioButton();
            groupBox1.SuspendLayout();
            grpDatos.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(11, 30);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(47, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Cliente:";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(84, 27);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(100, 23);
            txtCliente.TabIndex = 1;
            txtCliente.TextChanged += textBox1_TextChanged;
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Location = new Point(11, 87);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(54, 15);
            lblServicio.TabIndex = 5;
            lblServicio.Text = " Servicio:";
            // 
            // cmbServicio
            // 
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Items.AddRange(new object[] { "Lavado exterior ", "Lavado completo ", "Lavado con encerado" });
            cmbServicio.Location = new Point(85, 84);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(121, 23);
            cmbServicio.TabIndex = 6;
            cmbServicio.SelectedIndexChanged += cmbServicio_SelectedIndexChanged;
            // 
            // lblPatente
            // 
            lblPatente.AutoSize = true;
            lblPatente.Location = new Point(11, 58);
            lblPatente.Name = "lblPatente";
            lblPatente.Size = new Size(50, 15);
            lblPatente.TabIndex = 0;
            lblPatente.Text = "Patente:";
            // 
            // lblCantidaddevehículos
            // 
            lblCantidaddevehículos.AutoSize = true;
            lblCantidaddevehículos.Location = new Point(12, 116);
            lblCantidaddevehículos.Name = "lblCantidaddevehículos";
            lblCantidaddevehículos.Size = new Size(127, 15);
            lblCantidaddevehículos.TabIndex = 1;
            lblCantidaddevehículos.Text = "Cantidad de vehículos:";
            // 
            // txtPatente
            // 
            txtPatente.Location = new Point(85, 55);
            txtPatente.Name = "txtPatente";
            txtPatente.Size = new Size(80, 23);
            txtPatente.TabIndex = 2;
            txtPatente.TextChanged += txtPatente_TextChanged;
            txtPatente.KeyPress += txtPatente_KeyPress;
            // 
            // txtVehículos
            // 
            txtVehículos.Location = new Point(152, 113);
            txtVehículos.Name = "txtVehículos";
            txtVehículos.Size = new Size(54, 23);
            txtVehículos.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lblRecargo);
            groupBox1.Controls.Add(lblDescuento);
            groupBox1.Controls.Add(lblTotal);
            groupBox1.Controls.Add(lblSubtotal);
            groupBox1.Location = new Point(24, 369);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(340, 157);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Importe:";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(146, 123);
            label5.Name = "label5";
            label5.Size = new Size(34, 15);
            label5.TabIndex = 19;
            label5.Text = "$0,00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(146, 95);
            label4.Name = "label4";
            label4.Size = new Size(23, 15);
            label4.TabIndex = 18;
            label4.Text = "0%";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(146, 63);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 17;
            label3.Text = "$0,00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(146, 33);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 16;
            label2.Text = "$0,00";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(8, 63);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(53, 15);
            lblRecargo.TabIndex = 15;
            lblRecargo.Text = "Recargo:";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(8, 95);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(66, 15);
            lblDescuento.TabIndex = 14;
            lblDescuento.Text = "Descuento:";
            lblDescuento.Click += label1_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(8, 123);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(78, 15);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "Total a pagar:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(8, 33);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(54, 15);
            lblSubtotal.TabIndex = 8;
            lblSubtotal.Text = "Subtotal:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(114, 325);
            label9.Name = "label9";
            label9.Size = new Size(23, 15);
            label9.TabIndex = 7;
            label9.Text = "5%";
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(54, 316);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(113, 33);
            btnCalcular.TabIndex = 11;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(196, 316);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(105, 33);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(chkClienteFrecuente);
            grpDatos.Controls.Add(groupBox3);
            grpDatos.Controls.Add(txtCliente);
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(txtPatente);
            grpDatos.Controls.Add(lblPatente);
            grpDatos.Controls.Add(cmbServicio);
            grpDatos.Controls.Add(lblServicio);
            grpDatos.Controls.Add(txtVehículos);
            grpDatos.Controls.Add(lblCantidaddevehículos);
            grpDatos.Location = new Point(24, 12);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(349, 282);
            grpDatos.TabIndex = 15;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del lavado";
            // 
            // chkClienteFrecuente
            // 
            chkClienteFrecuente.AutoSize = true;
            chkClienteFrecuente.Location = new Point(12, 244);
            chkClienteFrecuente.Name = "chkClienteFrecuente";
            chkClienteFrecuente.Size = new Size(153, 19);
            chkClienteFrecuente.TabIndex = 8;
            chkClienteFrecuente.Text = "Cliente Frecuente (+5%)";
            chkClienteFrecuente.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbExpress);
            groupBox3.Controls.Add(rbNormal);
            groupBox3.Location = new Point(12, 153);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(261, 70);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            groupBox3.Text = "Entrega";
            // 
            // rbExpress
            // 
            rbExpress.AutoSize = true;
            rbExpress.Location = new Point(140, 35);
            rbExpress.Name = "rbExpress";
            rbExpress.Size = new Size(104, 19);
            rbExpress.TabIndex = 1;
            rbExpress.TabStop = true;
            rbExpress.Text = "Express (+25%)";
            rbExpress.UseVisualStyleBackColor = true;
            // 
            // rbNormal
            // 
            rbNormal.AutoSize = true;
            rbNormal.Location = new Point(30, 35);
            rbNormal.Name = "rbNormal";
            rbNormal.Size = new Size(61, 19);
            rbNormal.TabIndex = 0;
            rbNormal.TabStop = true;
            rbNormal.Text = "Nomal";
            rbNormal.UseVisualStyleBackColor = true;
            // 
            // frmLavados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(385, 549);
            Controls.Add(grpDatos);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCalcular);
            Controls.Add(groupBox1);
            Controls.Add(label9);
            Name = "frmLavados";
            Text = "frmLavado";
            Load += frmLavados_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtCliente;
        private ComboBox cmbServicio;
        private Label lblServicio;
        private Label lblPatente;
        private TextBox txtVehículos;
        private TextBox txtPatente;
        private Label lblCantidaddevehículos;
        private GroupBox groupBox1;
        private Label label9;
        private Label lblTotal;
        private Label lblSubtotal;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Label lblDescuento;
        private GroupBox grpDatos;
        private CheckBox chkClienteFrecuente;
        private GroupBox groupBox3;
        private RadioButton rbExpress;
        private RadioButton rbNormal;
        private Label lblRecargo;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}
