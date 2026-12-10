using System.Globalization;
using System.Text.RegularExpressions;

namespace registro_de_calificacionesss
{
    public partial class frmNotas : Form
    {
        private int totalEstudiantes;
        private int totalAprobados;
        private int totalReprobados;
        private decimal sumaPromedios;
        private decimal promedioMayor;

        public frmNotas()
        {
            InitializeComponent();
            txtMatricula.TextChanged += LimpiarErrorAlCorregir;
            txtNombre.TextChanged += LimpiarErrorAlCorregir;
            txtNota1.TextChanged += LimpiarErrorAlCorregir;
            txtNota2.TextChanged += LimpiarErrorAlCorregir;
            txtNota3.TextChanged += LimpiarErrorAlCorregir;
            ActiveControl = txtMatricula;
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (!ValidarDatos())
            {
                MessageBox.Show("Hay campos inválidos", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal nota1 = ObtenerNota(txtNota1);
            decimal nota2 = ObtenerNota(txtNota2);
            decimal nota3 = ObtenerNota(txtNota3);
            decimal promedio = (nota1 + nota2 + nota3) / 3m;
            bool aprobado = promedio >= 70m;
            lblPromedio.Text = promedio.ToString("0.00", CultureInfo.CurrentCulture);
            lblEstado.Text = aprobado ? "Aprobado" : "Reprobado";
            totalEstudiantes++;
            sumaPromedios += promedio;
            if (aprobado) totalAprobados++; else totalReprobados++;
            if (totalEstudiantes == 1 || promedio > promedioMayor) promedioMayor = promedio;
            ActualizarResumen();
            btnRegistrar.Enabled = false;

            if (!aprobado)
            {
                MessageBox.Show("El estudiante está reprobado porque su promedio es menor de 70.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            errorProvider.Clear();
            lblPromedio.Text = string.Empty;
            lblEstado.Text = string.Empty;
            btnRegistrar.Enabled = true;
            txtMatricula.Focus();
        }

        private void btnResumen_Click(object? sender, EventArgs e)
        {
            if (totalEstudiantes == 0)
            {
                MessageBox.Show("No hay estudiantes registrados para generar el resumen.",
                    "Resumen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal promedioCurso = sumaPromedios / totalEstudiantes;
            MessageBox.Show($"Aprobados: {totalAprobados}\n" +
                $"Reprobados: {totalReprobados}\n" +
                $"Promedio general del curso: {promedioCurso:0.00}\n" +
                $"Promedio mayor: {promedioMayor:0.00}",
                "Resumen del curso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Está seguro de que desea salir?",
                "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes) Close();
        }

        private bool ValidarDatos()
        {
            bool valido = ValidarMatricula();
            valido &= ValidarNombre();
            valido &= ValidarNota(txtNota1, "La Nota 1 debe ser un número entre 0 y 100.");
            valido &= ValidarNota(txtNota2, "La Nota 2 debe ser un número entre 0 y 100.");
            valido &= ValidarNota(txtNota3, "La Nota 3 debe ser un número entre 0 y 100.");
            return valido;
        }

        private bool ValidarMatricula()
        {
            string mensaje = string.IsNullOrWhiteSpace(txtMatricula.Text) ? "La matrícula es obligatoria." : string.Empty;
            errorProvider.SetError(txtMatricula, mensaje);
            return mensaje.Length == 0;
        }

        private bool ValidarNombre()
        {
            bool valido = Regex.IsMatch(txtNombre.Text.Trim(), @"^[\p{L}]+(?:\s+[\p{L}]+)*$");
            errorProvider.SetError(txtNombre, valido ? string.Empty : "El nombre solo debe contener letras y espacios.");
            return valido;
        }

        private bool ValidarNota(TextBox campo, string mensaje)
        {
            bool valido = decimal.TryParse(campo.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal nota) && nota >= 0m && nota <= 100m;
            errorProvider.SetError(campo, valido ? string.Empty : mensaje);
            return valido;
        }

        private void LimpiarErrorAlCorregir(object? sender, EventArgs e)
        {
            if (sender is TextBox campo && CampoEsValido(campo)) errorProvider.SetError(campo, string.Empty);
        }

        private bool CampoEsValido(TextBox campo)
        {
            if (campo == txtMatricula) return !string.IsNullOrWhiteSpace(campo.Text);
            if (campo == txtNombre) return Regex.IsMatch(campo.Text.Trim(), @"^[\p{L}]+(?:\s+[\p{L}]+)*$");
            return decimal.TryParse(campo.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal nota) && nota >= 0m && nota <= 100m;
        }

        private static decimal ObtenerNota(TextBox campo)
        {
            decimal.TryParse(campo.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal nota);
            return nota;
        }

        private void ActualizarResumen()
        {
            lblAprobados.Text = $"Aprobados: {totalAprobados}";
            lblReprobados.Text = $"Reprobados: {totalReprobados}";
            lblPromedioCurso.Text = $"Promedio del curso: {(sumaPromedios / totalEstudiantes):0.00}";
            lblPromedioMayor.Text = $"Mayor: {promedioMayor:0.00}";
        }
    }
}
