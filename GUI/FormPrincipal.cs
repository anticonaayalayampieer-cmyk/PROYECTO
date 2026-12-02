using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Biblioteca_Clases;
using Biblioteca_Clases.Ordenamiento;

namespace GUI
{
    public class FormPrincipal : Form
    {
        private readonly GestorSolicitudes _gestor = new GestorSolicitudes("solicitudes.txt");

        private TextBox txtId, txtDni, txtNombre, txtAsunto;
        private ComboBox cmbEstado;
        private DataGridView dgvTabla;
        private Label lblResumen;

        public FormPrincipal()
        {
            ConfigurarVentana();
            CargarTabla(_gestor.ObtenerComoArreglo());
        }

        private void ConfigurarVentana()
        {
            Text = "Mesa de Partes Digital - Colegio San Ramón";
            Size = new Size(880, 575);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9.5f);

            // Encabezado institucional con escudo
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(127, 29, 29)
            };

            PictureBox picEscudo = new PictureBox
            {
                Location = new Point(18, 7),
                Size = new Size(50, 50),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            string rutaEscudo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "san_ramon.png");
            if (File.Exists(rutaEscudo))
            {
                picEscudo.Image = Image.FromFile(rutaEscudo);
            }

            Label lblTitulo = new Label
            {
                Text = "MESA DE PARTES DIGITAL - COLEGIO SAN RAMÓN",
                Location = new Point(78, 12),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold)
            };

            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Registro y Seguimiento de Trámites",
                Location = new Point(80, 37),
                AutoSize = true,
                ForeColor = Color.FromArgb(254, 226, 226),
                Font = new Font("Segoe UI", 8.5f)
            };

            pnlHeader.Controls.Add(picEscudo);
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblSubtitulo);
            Controls.Add(pnlHeader);

            // Campos
            Controls.Add(new Label { Text = "ID:", Location = new Point(20, 80), AutoSize = true });
            txtId = new TextBox { Location = new Point(20, 100), Width = 180, ReadOnly = true };

            Controls.Add(new Label { Text = "DNI (8 dígitos):", Location = new Point(215, 80), AutoSize = true });
            txtDni = new TextBox { Location = new Point(215, 100), Width = 120, MaxLength = 8 };

            Controls.Add(new Label { Text = "Nombre Completo:", Location = new Point(350, 80), AutoSize = true });
            txtNombre = new TextBox { Location = new Point(350, 100), Width = 310 };

            Controls.Add(new Label { Text = "Estado:", Location = new Point(675, 80), AutoSize = true });
            cmbEstado = new ComboBox { Location = new Point(675, 100), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.AddRange(new object[] { "Pendiente", "En trámite", "Observado", "Aprobado", "Rechazado" });
            cmbEstado.SelectedIndex = 0;

            Controls.Add(new Label { Text = "Asunto:", Location = new Point(20, 134), AutoSize = true });
            txtAsunto = new TextBox { Location = new Point(20, 154), Width = 820 };

            Controls.AddRange(new Control[] { txtId, txtDni, txtNombre, cmbEstado, txtAsunto });

            // Botones principales
            Button btnRegistrar = CrearBoton("Registrar", Color.FromArgb(153, 27, 27), 20, 192, 110);
            btnRegistrar.Click += BtnRegistrar_Click;

            Button btnActualizar = CrearBoton("Actualizar", Color.FromArgb(217, 119, 6), 140, 192, 110);
            btnActualizar.Click += BtnActualizar_Click;

            Button btnBuscar = CrearBoton("Buscar DNI", Color.FromArgb(13, 148, 136), 260, 192, 110);
            btnBuscar.Click += BtnBuscar_Click;

            Button btnOrdenar = CrearBoton("Ordenar A-Z", Color.FromArgb(71, 85, 105), 380, 192, 115);
            // Strategy Pattern: usamos el algoritmo nativo O(n log n) para ordenar por nombre.
            btnOrdenar.Click += (s, e) => CargarTabla(_gestor.Ordenar(OrdenadorFactory.Crear("nativo", "nombre")));

            Button btnTodos = CrearBoton("Ver Todos", Color.FromArgb(71, 85, 105), 505, 192, 105);
            btnTodos.Click += (s, e) => CargarTabla(_gestor.ObtenerComoArreglo());

            Button btnLimpiar = CrearBoton("Limpiar", Color.FromArgb(100, 116, 139), 620, 192, 100);
            btnLimpiar.Click += (s, e) => Limpiar();

            Button btnEliminar = CrearBoton("Eliminar", Color.FromArgb(220, 38, 38), 730, 192, 110);
            btnEliminar.Click += BtnEliminar_Click;

            Controls.AddRange(new Control[] { btnRegistrar, btnActualizar, btnBuscar, btnOrdenar, btnTodos, btnLimpiar, btnEliminar });

            // Tabla
            dgvTabla = new DataGridView
            {
                Location = new Point(20, 237),
                Size = new Size(820, 250),
                BackgroundColor = Color.White,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvTabla.CellClick += DgvTabla_CellClick;
            Controls.Add(dgvTabla);

            // Resumen inferior
            lblResumen = new Label
            {
                Location = new Point(20, 497),
                Size = new Size(820, 25),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            Controls.Add(lblResumen);
        }

        private Button CrearBoton(string texto, Color color, int x, int y, int ancho)
        {
            Button btn = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(ancho, 30),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            if (!GestorSolicitudes.EsDniValido(txtDni.Text))
            {
                MessageBox.Show("Ingrese un DNI válido de 8 dígitos.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtAsunto.Text))
            {
                MessageBox.Show("Complete el nombre y el asunto.");
                return;
            }

            Solicitud s = _gestor.Registrar(txtDni.Text, txtNombre.Text, txtAsunto.Text);
            MessageBox.Show($"Registrado con ID: {s.Id}");
            Limpiar();
            CargarTabla(_gestor.ObtenerComoArreglo());
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (_gestor.ActualizarEstado(txtId.Text, cmbEstado.Text))
            {
                MessageBox.Show("Estado actualizado.");
                CargarTabla(_gestor.ObtenerComoArreglo());
            }
            else
            {
                MessageBox.Show("Seleccione un registro de la tabla.");
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDni.Text))
            {
                MessageBox.Show("Escriba el DNI en la casilla DNI para buscar.");
                return;
            }
            CargarTabla(_gestor.BuscarPorDni(txtDni.Text));
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (_gestor.Eliminar(txtId.Text))
            {
                MessageBox.Show("Solicitud eliminada.");
                Limpiar();
                CargarTabla(_gestor.ObtenerComoArreglo());
            }
            else
            {
                MessageBox.Show("Seleccione un registro de la tabla.");
            }
        }

        private void DgvTabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvTabla.Rows[e.RowIndex].DataBoundItem is Solicitud s)
            {
                txtId.Text = s.Id;
                txtDni.Text = s.Dni;
                txtNombre.Text = s.NombreCompleto;
                txtAsunto.Text = s.Asunto;
                cmbEstado.SelectedItem = s.Estado;
            }
        }

        private void CargarTabla(Solicitud[] lista)
        {
            dgvTabla.DataSource = null;
            dgvTabla.DataSource = lista;

            Dictionary<string, int> r = _gestor.ObtenerResumenPorEstado();
            lblResumen.Text = $"Pendiente: {r["Pendiente"]}  |  En trámite: {r["En trámite"]}  |  Observado: {r["Observado"]}  |  Aprobado: {r["Aprobado"]}  |  Rechazado: {r["Rechazado"]}";
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtDni.Clear();
            txtNombre.Clear();
            txtAsunto.Clear();
            cmbEstado.SelectedIndex = 0;
        }
    }
}