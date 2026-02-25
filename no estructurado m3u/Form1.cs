using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace no_estructurado_m3u
{
    public partial class Form1 : Form
    {
        DataTable tabla = new DataTable();
        public Form1()
        {
            InitializeComponent();
            ConfigurarGrid();

            tabla.Columns.Add("Canciones");
            dgvDatos.DataSource = tabla;
        }
        void ConfigurarGrid()
        {
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos M3U (*.m3u)|*.m3u";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                CargarM3U(ofd.FileName);
            }
        }

       private void CargarM3U(string ruta)
       {
            tabla.Rows.Clear();

            string[] lineas = File.ReadAllLines(ruta);

            foreach (string linea in lineas)
            {
                if (!linea.StartsWith("#") && linea.Trim() != "")
                {
                    tabla.Rows.Add(linea);
                }
            }
       }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            tabla.Rows.Add(tabla.NewRow());
        }

        private void btnElimiar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count > 0)
            {
                dgvDatos.EndEdit();
                dgvDatos.Rows.RemoveAt(dgvDatos.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Seleccione una canción");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos M3U (*.m3u)|*.m3u";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                GuardarM3U(sfd.FileName);
            }
        }
        private void GuardarM3U(string ruta)
        {
            using (StreamWriter sw = new StreamWriter(ruta))
            {
                sw.WriteLine("#EXTM3U");//“Este archivo es una lista de reproducción M3U extendida”.

                foreach (DataRow row in tabla.Rows)
                {
                    if (row[0] != null && row[0].ToString() != "")
                    {
                        sw.WriteLine(row[0].ToString());
                    }
                }
            }

            MessageBox.Show("Archivo M3U guardado correctamente");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string buscar = txtBuscar.Text.ToLower();

            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                row.Selected = false;

                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString().ToLower().Contains(buscar))
                {
                    row.Selected = true;
                    dgvDatos.CurrentCell = row.Cells[0];
                    return;
                }
            }

            MessageBox.Show("No encontrado");
        }
    }
    
}
