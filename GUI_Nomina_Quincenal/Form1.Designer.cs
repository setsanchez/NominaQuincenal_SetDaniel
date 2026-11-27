namespace GUI_Nomina_Quincenal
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
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            groupBox1 = new GroupBox();
            rdbTemporal = new RadioButton();
            rdbFijo = new RadioButton();
            label2 = new Label();
            txtEmpleado = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            lstNomina = new ListBox();
            groupBox3 = new GroupBox();
            btnRegistrar = new Button();
            txtHoras = new TextBox();
            chkTransporte = new CheckBox();
            label4 = new Label();
            cmbCargo = new ComboBox();
            label3 = new Label();
            groupBox4 = new GroupBox();
            lblNeto = new Label();
            lblDeducciones = new Label();
            lblBruto = new Label();
            lblEmpleados = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(38, 500);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(244, 44);
            btnResumen.TabIndex = 0;
            btnResumen.Text = "Mostrar resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(288, 500);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(244, 44);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(540, 500);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(244, 44);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbTemporal);
            groupBox1.Controls.Add(rdbFijo);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtEmpleado);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(19, 38);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(368, 140);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del empleado";
            // 
            // rdbTemporal
            // 
            rdbTemporal.AutoSize = true;
            rdbTemporal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbTemporal.Location = new Point(161, 92);
            rdbTemporal.Name = "rdbTemporal";
            rdbTemporal.Size = new Size(93, 24);
            rdbTemporal.TabIndex = 4;
            rdbTemporal.TabStop = true;
            rdbTemporal.Text = "Temporal";
            rdbTemporal.UseVisualStyleBackColor = true;
            // 
            // rdbFijo
            // 
            rdbFijo.AutoSize = true;
            rdbFijo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbFijo.Location = new Point(101, 92);
            rdbFijo.Name = "rdbFijo";
            rdbFijo.Size = new Size(54, 24);
            rdbFijo.TabIndex = 3;
            rdbFijo.TabStop = true;
            rdbFijo.Text = "Fijo";
            rdbFijo.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(16, 92);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 2;
            label2.Text = "Contrato:";
            // 
            // txtEmpleado
            // 
            txtEmpleado.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmpleado.ForeColor = Color.Black;
            txtEmpleado.Location = new Point(92, 37);
            txtEmpleado.Name = "txtEmpleado";
            txtEmpleado.Size = new Size(258, 27);
            txtEmpleado.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 37);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstNomina);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(418, 24);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(360, 217);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Nómina registrada";
            // 
            // lstNomina
            // 
            lstNomina.FormattingEnabled = true;
            lstNomina.Location = new Point(20, 26);
            lstNomina.Name = "lstNomina";
            lstNomina.Size = new Size(321, 164);
            lstNomina.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnRegistrar);
            groupBox3.Controls.Add(txtHoras);
            groupBox3.Controls.Add(chkTransporte);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(cmbCargo);
            groupBox3.Controls.Add(label3);
            groupBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(19, 199);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(368, 286);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Registro de pago";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(19, 229);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(331, 32);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "Registrar empleado";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // txtHoras
            // 
            txtHoras.Location = new Point(19, 127);
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(125, 27);
            txtHoras.TabIndex = 9;
            // 
            // chkTransporte
            // 
            chkTransporte.AutoSize = true;
            chkTransporte.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkTransporte.Location = new Point(16, 176);
            chkTransporte.Name = "chkTransporte";
            chkTransporte.Size = new Size(233, 24);
            chkTransporte.TabIndex = 8;
            chkTransporte.Text = "Recibe incentivo de transporte";
            chkTransporte.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 104);
            label4.Name = "label4";
            label4.Size = new Size(225, 20);
            label4.TabIndex = 7;
            label4.Text = "Horas trabajadas en la quincena:";
            // 
            // cmbCargo
            // 
            cmbCargo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCargo.FormattingEnabled = true;
            cmbCargo.Items.AddRange(new object[] { "Auxiliar ", "Tecnico", "Supervisor ", "Gerente" });
            cmbCargo.Location = new Point(115, 36);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new Size(235, 28);
            cmbCargo.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 39);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 5;
            label3.Text = "Cargo:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblNeto);
            groupBox4.Controls.Add(lblDeducciones);
            groupBox4.Controls.Add(lblBruto);
            groupBox4.Controls.Add(lblEmpleados);
            groupBox4.Controls.Add(label8);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(label5);
            groupBox4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(418, 263);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(368, 222);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Resumen";
            // 
            // lblNeto
            // 
            lblNeto.AutoSize = true;
            lblNeto.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNeto.Location = new Point(191, 171);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(21, 20);
            lblNeto.TabIndex = 14;
            lblNeto.Text = "...";
            // 
            // lblDeducciones
            // 
            lblDeducciones.AutoSize = true;
            lblDeducciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeducciones.Location = new Point(191, 116);
            lblDeducciones.Name = "lblDeducciones";
            lblDeducciones.Size = new Size(21, 20);
            lblDeducciones.TabIndex = 13;
            lblDeducciones.Text = "...";
            // 
            // lblBruto
            // 
            lblBruto.AutoSize = true;
            lblBruto.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBruto.Location = new Point(191, 83);
            lblBruto.Name = "lblBruto";
            lblBruto.Size = new Size(21, 20);
            lblBruto.TabIndex = 12;
            lblBruto.Text = "...";
            // 
            // lblEmpleados
            // 
            lblEmpleados.AutoSize = true;
            lblEmpleados.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmpleados.Location = new Point(191, 40);
            lblEmpleados.Name = "lblEmpleados";
            lblEmpleados.Size = new Size(21, 20);
            lblEmpleados.TabIndex = 9;
            lblEmpleados.Text = "...";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(6, 171);
            label8.Name = "label8";
            label8.Size = new Size(79, 20);
            label8.TabIndex = 8;
            label8.Text = "Total neto:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(6, 128);
            label7.Name = "label7";
            label7.Size = new Size(136, 20);
            label7.TabIndex = 8;
            label7.Text = "Total deducciones: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 83);
            label6.Name = "label6";
            label6.Size = new Size(85, 20);
            label6.TabIndex = 8;
            label6.Text = "Total bruto:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 40);
            label5.Name = "label5";
            label5.Size = new Size(164, 20);
            label5.TabIndex = 11;
            label5.Text = "Empleados registrados:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 567);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnResumen);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Nómina Quincenal";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private TextBox txtEmpleado;
        private Label label1;
        private RadioButton rdbTemporal;
        private RadioButton rdbFijo;
        private Label label2;
        private ListBox lstNomina;
        private Button btnRegistrar;
        private TextBox txtHoras;
        private CheckBox chkTransporte;
        private Label label4;
        private ComboBox cmbCargo;
        private Label label3;
        private Label label5;
        private Label label7;
        private Label label6;
        private Label lblEmpleados;
        private Label label8;
        private Label lblNeto;
        private Label lblDeducciones;
        private Label lblBruto;
        private Label label9;
    }
}
