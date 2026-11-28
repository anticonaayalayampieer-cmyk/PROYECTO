using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Biblioteca_Clases;

namespace GUI
{
    public class FormPrincipal : Form
    {
        private readonly GestorSolicitudes _gestor;

        private TextBox txtId;
        private TextBox txtDni;
        private TextBox txtNombre;
        private TextBox txtAsunto;
        private ComboBox cmbEstado;
        private DataGridView dgvSolicitudes;
        private Label lblResumen;

        public FormPrincipal()
        {
            _gestor = new GestorSolicitudes("solicitudes.txt");
            InicializarComponentes();
            CargarTabla(_gestor.ObtenerComoArreglo());
        }

        private void InicializarComponentes()
        {
            this.Text = "Mesa de Partes Digital - Prototipo (Ley N.º 31170)";
            this.Size = new Size(960, 620);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitulo = new Label
            {
                Text = "MESA DE PARTES DIGITAL - GESTIÓN DE EXPEDIENTES",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(20, 15),
                Size = new Size(650, 28)
            };
            this.Controls.Add(lblTitulo);

            GroupBox grpRegistro = new GroupBox
            {
                Text = "Registrar / Actualizar Expediente",
                Location = new Point(20, 52),
                Size = new Size(905, 155)
            };

            Label lblId = new Label { Text = "ID Expediente:", Location = new Point(15, 28), Size = new Size(100, 20) };
            txtId = new TextBox { Location = new Point(120, 25), Size = new Size(210, 24), ReadOnly = true };

            Label lblDni = new Label { Text = "DNI (8 dígitos):", Location = new Point(345, 28), Size = new Size(100, 20) };
            txtDni = new TextBox { Location = new Point(450, 25), Size = new Size(130, 24), MaxLength = 8 };

            Label lblEstado = new Label { Text = "Estado:", Location = new Point(595, 28), Size = new Size(55, 20) };
            cmbEstado = new ComboBox
            {
                Location = new Point(655, 25),
                Size = new Size(225, 24),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbEstado.Items.AddRange(new object[] { "Pendiente", "En trámite", "Observado", "Aprobado", "Rechazado" });
            cmbEstado.SelectedIndex = 0;

            Label lblNombre = new Label { Text = "Nombre Completo:", Location = new Point(15, 65), Size = new Size(110, 20) };
            txtNombre = new TextBox { Location = new Point(125, 62), Size = new Size(320, 24) };

            Label lblAsunto = new Label { Text = "Asunto:", Location = new Point(460, 65), Size = new Size(55, 20) };
            txtAsunto = new TextBox { Location = new Point(520, 62), Size = new Size(360, 24) };

            Button btnRegistrar = new Button
            {
                Text = "Registrar",
                Location = new Point(125, 105),
                Size = new Size(120, 30)
            };
            btnRegistrar.Click += BtnRegistrar_Click;

            Button btnActualizar = new Button
            {
                Text = "Actualizar Estado",
                Location = new Point(255, 105),
                Size = new Size(140, 30)
            };
            btnActualizar.Click += BtnActualizar_Click;

            Button btnLimpiar = new Button
            {
                Text = "Limpiar Campos",
                Location = new Point(405, 105),
                Size = new Size(120, 30)
            };
            btnLimpiar.Click += (s, e) => LimpiarCampos();

            grpRegistro.Controls.AddRange(new Control[]
            {
                lblId, txtId, lblDni, txtDni, lblEstado, cmbEstado,
                lblNombre, txtNombre, lblAsunto, txtAsunto,
                btnRegistrar, btnActualizar, btnLimpiar
            });
            this.Controls.Add(grpRegistro);

            Button btnBuscarDni = new Button { Text = "Buscar por DNI", Location = new Point(20, 218), Size = new Size(125, 30) };
            btnBuscarDni.Click += BtnBuscarDni_Click;

            Button btnOrdenarNombre = new Button { Text = "Ordenar Nombre", Location = new Point(155, 218), Size = new Size(130, 30) };
            btnOrdenarNombre.Click += (s, e) => CargarTabla(_gestor.OrdenarBurbuja("nombre"));

            Button btnOrdenarId = new Button { Text = "Ordenar ID", Location = new Point(295, 218), Size = new Size(110, 30) };
            btnOrdenarId.Click += (s, e) => CargarTabla(_gestor.OrdenarBurbuja("id"));

            Button btnEliminar = new Button { Text = "Eliminar", Location = new Point(415, 218), Size = new Size(100, 30) };
            btnEliminar.Click += BtnEliminar_Click;

            Button btnVerTodo = new Button { Text = "Ver Todo", Location = new Point(525, 218), Size = new Size(100, 30) };
            btnVerTodo.Click += (s, e) => CargarTabla(_gestor.ObtenerComoArreglo());

            this.Controls.AddRange(new Control[] { btnBuscarDni, btnOrdenarNombre, btnOrdenarId, btnEliminar, btnVerTodo });

            dgvSolicitudes = new DataGridView
            {
                Location = new Point(20, 258),
                Size = new Size(905, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvSolicitudes.CellClick += DgvSolicitudes_CellClick;
            this.Controls.Add(dgvSolicitudes);

            lblResumen = new Label
            {
                Location = new Point(20, 538),
                Size = new Size(905, 30),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            this.Controls.Add(lblResumen);
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            string dni = txtDni.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string asunto = txtAsunto.Text.Trim();

            if (!GestorSolicitudes.EsDniValido(dni))
            {
                MessageBox.Show("El DNI debe tener exactamente 8 dígitos numéricos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(asunto))
            {
                MessageBox.Show("Complete el nombre completo y el asunto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Solicitud creada = _gestor.Registrar(dni, nombre, asunto);
            MessageBox.Show($"Solicitud registrada con ID: {creada.Id}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            CargarTabla(_gestor.ObtenerComoArreglo());
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (string.IsNullOrWhiteSpace(id) && dgvSolicitudes.CurrentRow != null)
            {
                id = dgvSolicitudes.CurrentRow.Cells["Id"].Value?.ToString();
            }

            string estado = cmbEstado.SelectedItem?.ToString();
            if (_gestor.ActualizarEstado(id, estado))
            {
                MessageBox.Show("Estado actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarTabla(_gestor.ObtenerComoArreglo());
            }
            else
            {
                MessageBox.Show("Seleccione un expediente de la tabla para actualizar su estado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBuscarDni_Click(object sender, EventArgs e)
        {
            string dni = txtDni.Text.Trim();
            if (string.IsNullOrWhiteSpace(dni))
            {
                MessageBox.Show("Ingrese un DNI para buscar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Solicitud[] encontrados = _gestor.BuscarPorDni(dni);
            CargarTabla(encontrados);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (string.IsNullOrWhiteSpace(id) && dgvSolicitudes.CurrentRow != null)
            {
                id = dgvSolicitudes.CurrentRow.Cells["Id"].Value?.ToString();
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Seleccione una solicitud para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_gestor.Eliminar(id))
            {
                MessageBox.Show("Solicitud eliminada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarTabla(_gestor.ObtenerComoArreglo());
            }
            else
            {
                MessageBox.Show("No se pudo eliminar la solicitud.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvSolicitudes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSolicitudes.Rows[e.RowIndex].DataBoundItem == null) return;

            Solicitud sol = dgvSolicitudes.Rows[e.RowIndex].DataBoundItem as Solicitud;
            if (sol != null)
            {
                txtId.Text = sol.Id;
                txtDni.Text = sol.Dni;
                txtNombre.Text = sol.NombreCompleto;
                txtAsunto.Text = sol.Asunto;
                if (cmbEstado.Items.Contains(sol.Estado))
                {
                    cmbEstado.SelectedItem = sol.Estado;
                }
            }
        }

        private void CargarTabla(Solicitud[] datos)
        {
            dgvSolicitudes.DataSource = null;
            dgvSolicitudes.DataSource = datos ?? Array.Empty<Solicitud>();
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            Dictionary<string, int> r = _gestor.ObtenerResumenPorEstado();
            lblResumen.Text = $"Resumen -> Pendiente: {r["Pendiente"]} | En trámite: {r["En trámite"]} | Observado: {r["Observado"]} | Aprobado: {r["Aprobado"]} | Rechazado: {r["Rechazado"]}";
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtDni.Clear();
            txtNombre.Clear();
            txtAsunto.Clear();
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
        }
    }
}