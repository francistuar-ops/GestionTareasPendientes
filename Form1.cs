using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionTareasPendientes
{
    public class Form1 : Form
    {
        // Declaramos controles
        private TextBox txtTarea;
        private Button btnAgregar;
        private ListBox lstTareas;
        private Button btnEliminar;

        public Form1()
        {
            // Configuración ventana
            Text = "Gestión de Tareas";
            Size = new Size(450, 500);
            StartPosition = FormStartPosition.CenterScreen;

            // Caja de texto
            txtTarea = new TextBox();
            txtTarea.Location = new Point(20, 20);
            txtTarea.Size = new Size(380, 25);
            Controls.Add(txtTarea);

            // Botón Agregar
            btnAgregar = new Button();
            btnAgregar.Text = "Agregar Tarea";
            btnAgregar.Location = new Point(20, 60);
            btnAgregar.Size = new Size(120, 35);
            btnAgregar.Click += BtnAgregar_Click;
            Controls.Add(btnAgregar);

            // Lista
            lstTareas = new ListBox();
            lstTareas.Location = new Point(20, 110);
            lstTareas.Size = new Size(380, 300);
            Controls.Add(lstTareas);

            // Botón Eliminar
            btnEliminar = new Button();
            btnEliminar.Text = "Eliminar Tarea";
            btnEliminar.Location = new Point(20, 420);
            btnEliminar.Size = new Size(120, 35);
            btnEliminar.Click += BtnEliminar_Click;
            Controls.Add(btnEliminar);
        }

        // Función Agregar
        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTarea.Text))
            {
                lstTareas.Items.Add(txtTarea.Text);
                txtTarea.Clear();
                txtTarea.Focus();
            }
            else
            {
                MessageBox.Show("Escribe una tarea primero", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Función Eliminar
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (lstTareas.SelectedIndex != -1)
            {
                lstTareas.Items.RemoveAt(lstTareas.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Selecciona una tarea de la lista", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // PUNTO DE ENTRADA (IMPORTANTE, LO QUE TE FALTABA)
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}