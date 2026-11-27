
using System;
using System.Windows.Forms;

namespace nomina_quicenal
{
    public partial class Form1 : Form
    {
        // Constantes
        const int HORAS_REGULARES = 88;
        const decimal FACTOR_EXTRA = 1.35m;
        const decimal TRANSPORTE = 1500m;
        const decimal AFP = 0.0287m;
        const decimal SFS = 0.0304m;

        // Variables acumuladoras
        int cantidadEmpleados = 0;
        decimal totalBruto = 0;
        decimal totalDeducciones = 0;
        decimal totalNeto = 0;

        public Form1()
        {
            InitializeComponent();

            // Conectar los eventos
            Load += Form1_Load;
            btnRegistrar.Click += btnRegistrar_Click;
            btnResumen.Click += btnResumen_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCargo.Items.Clear();

            cmbCargo.Items.Add("Auxiliar");
            cmbCargo.Items.Add("Técnico");
            cmbCargo.Items.Add("Supervisor");
            cmbCargo.Items.Add("Gerente");

            ReiniciarFormulario();
        }

        
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtEmpleado.Text.Trim();
            int horas;
            decimal tarifa = 0;

            
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese el nombre del empleado.");
                txtEmpleado.Focus();
                return;
            }

            
            if (!rdbFijo.Checked && !rdbTemporal.Checked)
            {
                MessageBox.Show("Seleccione el tipo de contrato.");
                return;
            }

            
            if (cmbCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cargo.");
                cmbCargo.Focus();
                return;
            }

            
            if (!int.TryParse(txtHoras.Text, out horas)
                || horas < 1 || horas > 120)
            {
                MessageBox.Show(
                    "Ingrese una cantidad de horas entre 1 y 120.");

                txtHoras.Focus();
                return;
            }

            
            switch (cmbCargo.Text)
            {
                case "Auxiliar":
                    tarifa = 180m;
                    break;

                case "Técnico":
                    tarifa = 250m;
                    break;

                case "Supervisor":
                    tarifa = 350m;
                    break;

                case "Gerente":
                    tarifa = 500m;
                    break;
            }

            
            int horasRegulares = horas;
            int horasExtras = 0;

            if (horas > HORAS_REGULARES)
            {
                horasRegulares = HORAS_REGULARES;
                horasExtras = horas - HORAS_REGULARES;
            }

            
            decimal salarioRegular = horasRegulares * tarifa;

            decimal salarioExtra =
                horasExtras * tarifa * FACTOR_EXTRA;

            decimal incentivo = 0;

            if (chkTransporte.Checked)
            {
                incentivo = TRANSPORTE;
            }

            decimal salarioBase = salarioRegular + salarioExtra;
            decimal bruto = salarioBase + incentivo;

            // Calcular deducciones
            decimal deducciones = 0;

            if (rdbFijo.Checked)
            {
                deducciones = salarioBase * (AFP + SFS);
            }

            // Calcular salario neto
            decimal neto = bruto - deducciones;

            string contrato;

            if (rdbFijo.Checked)
            {
                contrato = "Fijo";
            }
            else
            {
                contrato = "Temporal";
            }

            // Agregar empleado al ListBox
            lstNomina.Items.Add(
                nombre + " | " +
                cmbCargo.Text + " | " +
                contrato + " | Neto: RD$ " +
                neto.ToString("N2"));

            // Actualizar acumuladores
            cantidadEmpleados++;
            totalBruto += bruto;
            totalDeducciones += deducciones;
            totalNeto += neto;

            MessageBox.Show(
                "Empleado registrado correctamente.");

            // Preparar el siguiente registro
            LimpiarCampos();
        }

        // Mostrar el resumen de la nómina
        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (cantidadEmpleados == 0)
            {
                MessageBox.Show(
                    "No hay empleados registrados.");

                return;
            }

            lblEmpleados.Text =
                cantidadEmpleados.ToString();

            lblBruto.Text =
                "RD$ " + totalBruto.ToString("N2");

            lblDeducciones.Text =
                "RD$ " + totalDeducciones.ToString("N2");

            lblNeto.Text =
                "RD$ " + totalNeto.ToString("N2");
        }

        
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ReiniciarFormulario();
        }

        // Cerrar la aplicación
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Limpiar los datos del empleado
        private void LimpiarCampos()
        {
            txtEmpleado.Clear();
            txtHoras.Clear();

            cmbCargo.SelectedIndex = -1;

            rdbFijo.Checked = true;
            rdbTemporal.Checked = false;

            chkTransporte.Checked = false;

            txtEmpleado.Focus();
        }

        // Restablecer todos los valores iniciales
        private void ReiniciarFormulario()
        {
            LimpiarCampos();

            lstNomina.Items.Clear();

            cantidadEmpleados = 0;
            totalBruto = 0;
            totalDeducciones = 0;
            totalNeto = 0;

            lblEmpleados.Text = "0";
            lblBruto.Text = "RD$ 0.00";
            lblDeducciones.Text = "RD$ 0.00";
            lblNeto.Text = "RD$ 0.00";
        }
    }
}
