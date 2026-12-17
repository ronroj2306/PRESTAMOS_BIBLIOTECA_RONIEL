namespace PrestamosBiblioteca
{
    partial class frmPrestamos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblEstudiante = new Label();
            txtEstudiante = new TextBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblTitulo = new Label();
            txtTitulo = new TextBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblDias = new Label();
            txtDias = new TextBox();
            lblFechaLimite = new Label();
            lblDevuelto = new Label();
            dtpDevolucion = new DateTimePicker();
            lblResultado = new Label();
            lblAcumulado = new Label();
            btnPrestar = new Button();
            btnDevolver = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new Point(20, 25);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Text = "Estudiante:";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(110, 22);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(240, 23);
            txtEstudiante.TabIndex = 0;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(380, 25);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(440, 22);
            txtCodigo.MaxLength = 10;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 65);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Título:";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(110, 62);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(240, 23);
            txtTitulo.TabIndex = 2;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(380, 65);
            lblFecha.Name = "lblFecha";
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Location = new Point(440, 62);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(105, 23);
            dtpFecha.TabIndex = 3;
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(565, 65);
            lblDias.Name = "lblDias";
            lblDias.Text = "Días:";
            // 
            // txtDias
            // 
            txtDias.Location = new Point(605, 62);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(50, 23);
            txtDias.TabIndex = 4;
            // 
            // lblFechaLimite
            // 
            lblFechaLimite.AutoSize = true;
            lblFechaLimite.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFechaLimite.Location = new Point(20, 108);
            lblFechaLimite.Name = "lblFechaLimite";
            lblFechaLimite.Text = "Fecha límite:";
            // 
            // lblDevuelto
            // 
            lblDevuelto.AutoSize = true;
            lblDevuelto.Location = new Point(20, 150);
            lblDevuelto.Name = "lblDevuelto";
            lblDevuelto.Text = "Devuelto el:";
            // 
            // dtpDevolucion
            // 
            dtpDevolucion.Format = DateTimePickerFormat.Custom;
            dtpDevolucion.CustomFormat = "dd/MM/yyyy";
            dtpDevolucion.Location = new Point(110, 146);
            dtpDevolucion.Name = "dtpDevolucion";
            dtpDevolucion.Size = new Size(105, 23);
            dtpDevolucion.TabIndex = 5;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(250, 150);
            lblResultado.Name = "lblResultado";
            lblResultado.Text = "Retraso: 0 días   Mora: RD$ 0.00";
            // 
            // lblAcumulado
            // 
            lblAcumulado.AutoSize = true;
            lblAcumulado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAcumulado.Location = new Point(20, 192);
            lblAcumulado.Name = "lblAcumulado";
            lblAcumulado.Text = "Mora acumulada cobrada: RD$ 0.00";
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(20, 240);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(110, 32);
            btnPrestar.TabIndex = 6;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(145, 240);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(110, 32);
            btnDevolver.TabIndex = 7;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(545, 240);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(110, 32);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmPrestamos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 300);
            Controls.Add(btnSalir);
            Controls.Add(btnDevolver);
            Controls.Add(btnPrestar);
            Controls.Add(lblAcumulado);
            Controls.Add(lblResultado);
            Controls.Add(dtpDevolucion);
            Controls.Add(lblDevuelto);
            Controls.Add(lblFechaLimite);
            Controls.Add(txtDias);
            Controls.Add(lblDias);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(txtTitulo);
            Controls.Add(lblTitulo);
            Controls.Add(txtCodigo);
            Controls.Add(lblCodigo);
            Controls.Add(txtEstudiante);
            Controls.Add(lblEstudiante);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmPrestamos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Biblioteca - Préstamos (frmPrestamos)";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEstudiante;
        private TextBox txtEstudiante;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblTitulo;
        private TextBox txtTitulo;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblDias;
        private TextBox txtDias;
        private Label lblFechaLimite;
        private Label lblDevuelto;
        private DateTimePicker dtpDevolucion;
        private Label lblResultado;
        private Label lblAcumulado;
        private Button btnPrestar;
        private Button btnDevolver;
        private Button btnSalir;
        private ErrorProvider errorProvider1;
    }
}
