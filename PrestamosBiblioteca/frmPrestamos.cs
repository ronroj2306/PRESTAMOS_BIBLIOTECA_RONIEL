using System.Text.RegularExpressions;

namespace PrestamosBiblioteca
{
    public partial class frmPrestamos : Form
    {
        // ====== Constantes y variables del formulario ======
        private const decimal MORA_POR_DIA = 25m;   // RD$25 por cada día de retraso

        private decimal moraAcumulada = 0m;          // ACUMULADOR de la mora cobrada
        private bool prestamoActivo = false;         // true = hay un préstamo registrado
        private DateTime fechaLimite;                // fecha del préstamo + días
        private DateTime fechaPrestamo;              // fecha en que se prestó el libro

        public frmPrestamos()
        {
            InitializeComponent();
        }

        // ====== BOTÓN PRESTAR ======
        private void btnPrestar_Click(object sender, EventArgs e)
        {
            // 1. Validar los campos del préstamo
            if (!ValidarPrestamo())
            {
                MessageBox.Show("Hay campos inválidos. Revise los íconos de error.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            // 2. Calcular y mostrar la fecha límite = fecha del préstamo + días
            fechaPrestamo = dtpFecha.Value.Date;
            int dias = int.Parse(txtDias.Text.Trim());
            fechaLimite = fechaPrestamo.AddDays(dias);
            lblFechaLimite.Text = "Fecha límite: " + fechaLimite.ToString("dd/MM/yyyy");

            // 3. Bloquear los datos del préstamo
            BloquearDatosPrestamo(true);
            prestamoActivo = true;

            // La devolución no puede ser anterior al préstamo
            dtpDevolucion.Value = fechaPrestamo;
            lblResultado.Text = "Retraso: 0 días   Mora: RD$ 0.00";
        }

        // ====== BOTÓN DEVOLVER ======
        private void btnDevolver_Click(object sender, EventArgs e)
        {
            // 1. No se puede devolver si no hay préstamo registrado
            if (!prestamoActivo)
            {
                MessageBox.Show("No hay un préstamo registrado. Primero debe prestar el libro.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // 2. Validar la fecha de devolución
            errorProvider1.SetError(dtpDevolucion, "");
            if (dtpDevolucion.Value.Date < fechaPrestamo)
            {
                errorProvider1.SetError(dtpDevolucion,
                    "La devolución no puede ser anterior al préstamo");
                MessageBox.Show("Hay campos inválidos. La fecha de devolución es anterior a la del préstamo.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            // 3. Confirmar la devolución (Sí/No)
            DialogResult respuesta = MessageBox.Show("¿Desea confirmar la devolución del libro?",
                                                     "Confirmar devolución",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question);
            if (respuesta == DialogResult.No)
            {
                return;
            }

            // 4. Calcular días de retraso y mora
            int diasRetraso = (dtpDevolucion.Value.Date - fechaLimite).Days;
            if (diasRetraso < 0)
            {
                diasRetraso = 0;   // entregó a tiempo
            }
            decimal mora = diasRetraso * MORA_POR_DIA;

            // 5. Acumular la mora cobrada
            moraAcumulada += mora;

            // 6. Mostrar resultados
            lblResultado.Text = "Retraso: " + diasRetraso + " días   Mora: RD$ " + mora.ToString("N2");
            lblAcumulado.Text = "Mora acumulada cobrada: RD$ " + moraAcumulada.ToString("N2");

            if (diasRetraso > 0)
            {
                MessageBox.Show("El libro fue entregado con retraso.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }

            MessageBox.Show("Días de retraso: " + diasRetraso + "\nMora a pagar: RD$ " + mora.ToString("N2"),
                            "Información",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            // 7. Desbloquear los campos para un nuevo préstamo
            BloquearDatosPrestamo(false);
            prestamoActivo = false;
        }

        // ====== BOTÓN SALIR ======
        private void btnSalir_Click(object sender, EventArgs e)
        {
            string mensaje = "¿Desea salir de la aplicación?";
            if (prestamoActivo)
            {
                mensaje = "Hay un préstamo sin devolver. ¿Desea salir de todas formas?";
            }

            DialogResult respuesta = MessageBox.Show(mensaje,
                                                     "Salir",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ====== VALIDACIONES CON ERRORPROVIDER ======
        private bool ValidarPrestamo()
        {
            bool valido = true;

            // Limpiar errores anteriores
            errorProvider1.SetError(txtEstudiante, "");
            errorProvider1.SetError(txtCodigo, "");
            errorProvider1.SetError(txtTitulo, "");
            errorProvider1.SetError(txtDias, "");

            // txtEstudiante: vacío o con números/símbolos
            string estudiante = txtEstudiante.Text.Trim();
            if (estudiante == "" || !Regex.IsMatch(estudiante, @"^[\p{L} ]+$"))
            {
                errorProvider1.SetError(txtEstudiante, "Solo letras y no puede estar vacío");
                valido = false;
            }

            // txtCodigo: debe tener exactamente 4 dígitos
            if (!Regex.IsMatch(txtCodigo.Text.Trim(), @"^\d{4}$"))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener 4 dígitos");
                valido = false;
            }

            // txtTitulo: no puede estar vacío
            if (txtTitulo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTitulo, "El título no puede estar vacío");
                valido = false;
            }

            // txtDias: entero entre 1 y 15
            int dias;
            if (!int.TryParse(txtDias.Text.Trim(), out dias) || dias < 1 || dias > 15)
            {
                errorProvider1.SetError(txtDias, "Debe ser un entero entre 1 y 15");
                valido = false;
            }

            return valido;
        }

        // ====== BLOQUEAR / DESBLOQUEAR CAMPOS ======
        private void BloquearDatosPrestamo(bool bloquear)
        {
            txtEstudiante.Enabled = !bloquear;
            txtCodigo.Enabled = !bloquear;
            txtTitulo.Enabled = !bloquear;
            dtpFecha.Enabled = !bloquear;
            txtDias.Enabled = !bloquear;
            btnPrestar.Enabled = !bloquear;
        }
    }
}
