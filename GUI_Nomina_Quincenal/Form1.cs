namespace GUI_Nomina_Quincenal
{
    public partial class Form1 : Form
    {
        //Contantes 
        const int horas_Limite_Reguntar = 88;
        const double recargo_Extra = 1.35;
        const double incentivo_Tranporte = 1500.00;
        const double AFP = 0.0287;
        const double SFS = 0.0304;

        // Acumuladores para el resumen final
        int totalEmpleados = 0;
        double acumuladorBruto = 0;
        double acumuladorDeducciones = 0;
        double acumuladorNeto = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmpleado.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del empleado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtEmpleado.Focus();
                return;
            }

            if (!rdbFijo.Checked && !rdbTemporal.Checked)
            {
                MessageBox.Show("Seleccione el tipo de contrato (Fijo o Temporal).", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cargo para el empleado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbCargo.Focus();
                return;
            }

            if (!int.TryParse(txtHoras.Text, out int horas) || horas < 1 || horas > 120)
            {
                MessageBox.Show("Ingrese un número válido de horas trabajadas (entre 1 y 120).", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtHoras.Focus();
                return;
            }

            double tarifaHora = 0;
            string cargoSeleccionado = cmbCargo.SelectedItem.ToString();

            switch (cargoSeleccionado)
            {
                case "Auxiliar":
                    tarifaHora = 180;
                    break;
                case "Técnico":
                    tarifaHora = 250;
                    break;
                case "Supervisor":
                    tarifaHora = 350;
                    break;
                case "Gerente":
                    tarifaHora = 500;
                    break;
            }

            double salarioRegular = 0;
            double salarioExtra = 0;

            if (horas <= horas_Limite_Reguntar)
            {
                salarioRegular = horas * tarifaHora;
            }
            else
            {
                salarioRegular = horas_Limite_Reguntar * tarifaHora;
                int horasExtras = horas - horas_Limite_Reguntar;
                salarioExtra = horasExtras * tarifaHora * recargo_Extra;
            }

            // Incentivo de transporte
            double incentivo = chkTransporte.Checked ? incentivo_Tranporte : 0;

            // Sueldo Bruto
            double sueldoBruto = salarioRegular + salarioExtra + incentivo;

            // Deducciones 
            double deducciones = 0;

            if (rdbFijo.Checked)
            {
                double baseImponible = salarioRegular + salarioExtra;
                deducciones = baseImponible * (AFP + SFS);
            }

            // Sueldo Neto
            double sueldoNeto = sueldoBruto - deducciones;

            // Agregar la línea formateada al ListBox
            lstNomina.Items.Add($"{txtEmpleado.Text} · {cargoSeleccionado} · RD$ {sueldoNeto:N2}");

            // Actualizar los acumuladores a nivel de formulario
            totalEmpleados++;
            acumuladorBruto += sueldoBruto;
            acumuladorDeducciones += deducciones;
            acumuladorNeto += sueldoNeto;
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (totalEmpleados == 0)
            {
                MessageBox.Show("No hay empleados registrados para mostrar el resumen.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblEmpleados.Text = totalEmpleados.ToString();
            lblBruto.Text = $"RD$ {acumuladorBruto:N2}";
            lblDeducciones.Text = $"RD$ {acumuladorDeducciones:N2}";
            lblNeto.Text = $"RD$ {acumuladorNeto:N2}";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Vaciar las cajas de texto
            txtEmpleado.Clear();
            txtHoras.Clear();

            // Desseleccionar los RadioButtons y el ComboBox
            rdbFijo.Checked = false;
            rdbTemporal.Checked = false;
            cmbCargo.SelectedIndex = -1;

            // Desmarcar la casilla de transporte
            chkTransporte.Checked = false;

            // Colocar el foco del teclado en el primer campo
            txtEmpleado.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}