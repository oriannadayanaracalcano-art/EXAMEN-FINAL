namespace registro_de_calificacionesss
{
    partial class frmNotas
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label lblMatricula;
        private TextBox txtMatricula;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblNota1;
        private TextBox txtNota1;
        private Label lblNota2;
        private TextBox txtNota2;
        private Label lblNota3;
        private TextBox txtNota3;
        private Label lblPromedioTitulo;
        private Label lblPromedio;
        private Label lblEstadoTitulo;
        private Label lblEstado;
        private Label lblAprobados;
        private Label lblReprobados;
        private Label lblPromedioCurso;
        private Label lblPromedioMayor;
        private Button btnRegistrar;
        private Button btnNuevo;
        private Button btnResumen;
        private Button btnSalir;
        private ErrorProvider errorProvider;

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
            components = new System.ComponentModel.Container();
            lblMatricula = new Label();
            txtMatricula = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblNota1 = new Label();
            txtNota1 = new TextBox();
            lblNota2 = new Label();
            txtNota2 = new TextBox();
            lblNota3 = new Label();
            txtNota3 = new TextBox();
            lblPromedioTitulo = new Label();
            lblPromedio = new Label();
            lblEstadoTitulo = new Label();
            lblEstado = new Label();
            lblAprobados = new Label();
            lblReprobados = new Label();
            lblPromedioCurso = new Label();
            lblPromedioMayor = new Label();
            btnRegistrar = new Button();
            btnNuevo = new Button();
            btnResumen = new Button();
            btnSalir = new Button();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();

            Text = "Registro de calificaciones (frmNotas)";
            ClientSize = new Size(820, 470);
            MinimumSize = new Size(820, 470);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(35, 35);
            lblMatricula.Text = "Matrícula:";
            txtMatricula.Location = new Point(135, 31);
            txtMatricula.Size = new Size(190, 25);
            txtMatricula.Name = "txtMatricula";

            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(370, 35);
            lblNombre.Text = "Nombre:";
            txtNombre.Location = new Point(445, 31);
            txtNombre.Size = new Size(320, 25);
            txtNombre.Name = "txtNombre";

            lblNota1.AutoSize = true;
            lblNota1.Location = new Point(35, 90);
            lblNota1.Text = "Nota 1:";
            txtNota1.Location = new Point(105, 86);
            txtNota1.Size = new Size(90, 25);
            txtNota1.Name = "txtNota1";

            lblNota2.AutoSize = true;
            lblNota2.Location = new Point(245, 90);
            lblNota2.Text = "Nota 2:";
            txtNota2.Location = new Point(315, 86);
            txtNota2.Size = new Size(90, 25);
            txtNota2.Name = "txtNota2";

            lblNota3.AutoSize = true;
            lblNota3.Location = new Point(455, 90);
            lblNota3.Text = "Nota 3:";
            txtNota3.Location = new Point(525, 86);
            txtNota3.Size = new Size(90, 25);
            txtNota3.Name = "txtNota3";

            lblPromedioTitulo.AutoSize = true;
            lblPromedioTitulo.Location = new Point(35, 145);
            lblPromedioTitulo.Text = "Promedio:";
            lblPromedio = new Label { AutoSize = true, Location = new Point(120, 145), Text = "" };
            lblPromedio.Name = "lblPromedio";
            lblEstadoTitulo.AutoSize = true;
            lblEstadoTitulo.Location = new Point(245, 145);
            lblEstadoTitulo.Text = "Estado:";
            lblEstado = new Label { AutoSize = true, Location = new Point(310, 145), Text = "" };
            lblEstado.Name = "lblEstado";

            lblAprobados.AutoSize = true;
            lblAprobados.Location = new Point(35, 205);
            lblAprobados.Text = "Aprobados: 0";
            lblReprobados.AutoSize = true;
            lblReprobados.Location = new Point(205, 205);
            lblReprobados.Text = "Reprobados: 0";
            lblPromedioCurso.AutoSize = true;
            lblPromedioCurso.Location = new Point(390, 205);
            lblPromedioCurso.Text = "Promedio del curso: 0.00";
            lblPromedioMayor.AutoSize = true;
            lblPromedioMayor.Location = new Point(625, 205);
            lblPromedioMayor.Text = "Mayor: 0.00";

            btnRegistrar.Location = new Point(35, 315);
            btnRegistrar.Size = new Size(150, 45);
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Click += btnRegistrar_Click;
            btnNuevo.Location = new Point(205, 315);
            btnNuevo.Size = new Size(150, 45);
            btnNuevo.Text = "Nuevo";
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Click += btnNuevo_Click;
            btnResumen.Location = new Point(375, 315);
            btnResumen.Size = new Size(150, 45);
            btnResumen.Text = "Resumen";
            btnResumen.Name = "btnResumen";
            btnResumen.Click += btnResumen_Click;
            btnSalir.Location = new Point(615, 315);
            btnSalir.Size = new Size(150, 45);
            btnSalir.Text = "Salir";
            btnSalir.Name = "btnSalir";
            btnSalir.Click += btnSalir_Click;

            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            Controls.AddRange(new Control[] { lblMatricula, txtMatricula, lblNombre, txtNombre,
                lblNota1, txtNota1, lblNota2, txtNota2, lblNota3, txtNota3,
                lblPromedioTitulo, lblPromedio, lblEstadoTitulo, lblEstado,
                lblAprobados, lblReprobados, lblPromedioCurso, lblPromedioMayor,
                btnRegistrar, btnNuevo, btnResumen, btnSalir });
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
