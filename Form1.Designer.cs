
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace nomina_quicenal
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpEmpleado;
        private GroupBox grpPago;
        private GroupBox grpNomina;
        private GroupBox grpResumen;

        private TextBox txtEmpleado;
        private TextBox txtHoras;

        private RadioButton rdbFijo;
        private RadioButton rdbTemporal;

        private ComboBox cmbCargo;
        private CheckBox chkTransporte;
        private ListBox lstNomina;

        private Label lblEmpleados;
        private Label lblBruto;
        private Label lblDeducciones;
        private Label lblNeto;

        private Button btnRegistrar;
        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpEmpleado = new GroupBox();
            grpPago = new GroupBox();
            grpNomina = new GroupBox();
            grpResumen = new GroupBox();

            txtEmpleado = new TextBox();
            txtHoras = new TextBox();

            rdbFijo = new RadioButton();
            rdbTemporal = new RadioButton();

            cmbCargo = new ComboBox();
            chkTransporte = new CheckBox();
            lstNomina = new ListBox();

            lblEmpleados = new Label();
            lblBruto = new Label();
            lblDeducciones = new Label();
            lblNeto = new Label();

            btnRegistrar = new Button();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();

            Label lblNombre = new Label();
            Label lblContrato = new Label();
            Label lblCargo = new Label();
            Label lblHoras = new Label();

            Label lblTituloEmpleados = new Label();
            Label lblTituloBruto = new Label();
            Label lblTituloDeducciones = new Label();
            Label lblTituloNeto = new Label();

            SuspendLayout();

            // FORMULARIO PRINCIPAL

            Name = "Form1";
            Text = "Nómina Quincenal";
            ClientSize = new Size(900, 540);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new System.Drawing.Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // GROUPBOX DATOS DEL EMPLEADO

            grpEmpleado.Name = "grpEmpleado";
            grpEmpleado.Text = "Datos del empleado";
            grpEmpleado.Location = new Point(20, 20);
            grpEmpleado.Size = new Size(420, 150);

            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(20, 35);
            lblNombre.AutoSize = true;

            txtEmpleado.Name = "txtEmpleado";
            txtEmpleado.Location = new Point(105, 32);
            txtEmpleado.Size = new Size(290, 27);

            lblContrato.Text = "Contrato:";
            lblContrato.Location = new Point(20, 90);
            lblContrato.AutoSize = true;

            rdbFijo.Name = "rdbFijo";
            rdbFijo.Text = "Fijo";
            rdbFijo.Location = new Point(110, 87);
            rdbFijo.AutoSize = true;
            rdbFijo.Checked = true;

            rdbTemporal.Name = "rdbTemporal";
            rdbTemporal.Text = "Temporal";
            rdbTemporal.Location = new Point(220, 87);
            rdbTemporal.AutoSize = true;

            grpEmpleado.Controls.Add(lblNombre);
            grpEmpleado.Controls.Add(txtEmpleado);
            grpEmpleado.Controls.Add(lblContrato);
            grpEmpleado.Controls.Add(rdbFijo);
            grpEmpleado.Controls.Add(rdbTemporal);

            // GROUPBOX REGISTRO DE PAGO

            grpPago.Name = "grpPago";
            grpPago.Text = "Registro de pago";
            grpPago.Location = new Point(20, 185);
            grpPago.Size = new Size(420, 275);

            lblCargo.Text = "Cargo:";
            lblCargo.Location = new Point(20, 40);
            lblCargo.AutoSize = true;

            cmbCargo.Name = "cmbCargo";
            cmbCargo.Location = new Point(105, 37);
            cmbCargo.Size = new Size(290, 28);
            cmbCargo.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbCargo.Items.AddRange(new object[]
            {
                "Auxiliar",
                "Técnico",
                "Supervisor",
                "Gerente"
            });

            lblHoras.Text = "Horas trabajadas en la quincena:";
            lblHoras.Location = new Point(20, 90);
            lblHoras.AutoSize = true;

            txtHoras.Name = "txtHoras";
            txtHoras.Location = new Point(20, 120);
            txtHoras.Size = new Size(180, 27);

            chkTransporte.Name = "chkTransporte";
            chkTransporte.Text =
                "Recibe incentivo de transporte";
            chkTransporte.Location = new Point(20, 165);
            chkTransporte.AutoSize = true;

            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Text = "Registrar empleado";
            btnRegistrar.Location = new Point(20, 210);
            btnRegistrar.Size = new Size(375, 40);
            btnRegistrar.BackColor = Color.RoyalBlue;
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;

            grpPago.Controls.Add(lblCargo);
            grpPago.Controls.Add(cmbCargo);
            grpPago.Controls.Add(lblHoras);
            grpPago.Controls.Add(txtHoras);
            grpPago.Controls.Add(chkTransporte);
            grpPago.Controls.Add(btnRegistrar);

            // GROUPBOX NOMINA REGISTRADA

            grpNomina.Name = "grpNomina";
            grpNomina.Text = "Nómina registrada";
            grpNomina.Location = new Point(460, 20);
            grpNomina.Size = new Size(420, 220);

            lstNomina.Name = "lstNomina";
            lstNomina.Location = new Point(15, 30);
            lstNomina.Size = new Size(390, 175);
            lstNomina.HorizontalScrollbar = true;

            grpNomina.Controls.Add(lstNomina);

            // GROUPBOX RESUMEN

            grpResumen.Name = "grpResumen";
            grpResumen.Text = "Resumen";
            grpResumen.Location = new Point(460, 255);
            grpResumen.Size = new Size(420, 205);

            lblTituloEmpleados.Text = "Empleados registrados:";
            lblTituloEmpleados.Location = new Point(15, 35);
            lblTituloEmpleados.AutoSize = true;

            lblEmpleados.Name = "lblEmpleados";
            lblEmpleados.Text = "0";
            lblEmpleados.Location = new Point(240, 35);
            lblEmpleados.Size = new Size(160, 25);
            lblEmpleados.TextAlign =
                ContentAlignment.MiddleRight;

            lblTituloBruto.Text = "Total bruto:";
            lblTituloBruto.Location = new Point(15, 75);
            lblTituloBruto.AutoSize = true;

            lblBruto.Name = "lblBruto";
            lblBruto.Text = "RD$ 0.00";
            lblBruto.Location = new Point(240, 75);
            lblBruto.Size = new Size(160, 25);
            lblBruto.TextAlign =
                ContentAlignment.MiddleRight;

            lblTituloDeducciones.Text = "Total deducciones:";
            lblTituloDeducciones.Location = new Point(15, 115);
            lblTituloDeducciones.AutoSize = true;

            lblDeducciones.Name = "lblDeducciones";
            lblDeducciones.Text = "RD$ 0.00";
            lblDeducciones.Location = new Point(240, 115);
            lblDeducciones.Size = new Size(160, 25);
            lblDeducciones.TextAlign =
                ContentAlignment.MiddleRight;

            lblTituloNeto.Text = "Total neto:";
            lblTituloNeto.Location = new Point(15, 155);
            lblTituloNeto.AutoSize = true;

            lblNeto.Name = "lblNeto";
            lblNeto.Text = "RD$ 0.00";
            lblNeto.Location = new Point(240, 155);
            lblNeto.Size = new Size(160, 25);
            lblNeto.TextAlign =
                ContentAlignment.MiddleRight;
            lblNeto.Font =
                Font = new System.Drawing.Font("Segoe UI", 10F);
            lblNeto.ForeColor = Color.DarkGreen;

            grpResumen.Controls.Add(lblTituloEmpleados);
            grpResumen.Controls.Add(lblEmpleados);
            grpResumen.Controls.Add(lblTituloBruto);
            grpResumen.Controls.Add(lblBruto);
            grpResumen.Controls.Add(lblTituloDeducciones);
            grpResumen.Controls.Add(lblDeducciones);
            grpResumen.Controls.Add(lblTituloNeto);
            grpResumen.Controls.Add(lblNeto);

            // BOTON MOSTRAR RESUMEN

            btnResumen.Name = "btnResumen";
            btnResumen.Text = "Mostrar resumen";
            btnResumen.Location = new Point(20, 480);
            btnResumen.Size = new Size(270, 40);

            // BOTON LIMPIAR

            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(315, 480);
            btnLimpiar.Size = new Size(270, 40);

            // BOTON SALIR

            btnSalir.Name = "btnSalir";
            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(610, 480);
            btnSalir.Size = new Size(270, 40);

            // AGREGAR CONTROLES AL FORMULARIO

            Controls.Add(grpEmpleado);
            Controls.Add(grpPago);
            Controls.Add(grpNomina);
            Controls.Add(grpResumen);

            Controls.Add(btnResumen);
            Controls.Add(btnLimpiar);
            Controls.Add(btnSalir);

            ResumeLayout(false);
        }
    }
}
