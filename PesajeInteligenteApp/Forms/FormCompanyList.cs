using PesajeInteligenteApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PesajeInteligenteApp.Forms
{
    public partial class FormCompanyList : Form
    {
        public FormCompanyList()
        {
            InitializeComponent();

            btnAgregar.BackColor = Color.SeaGreen;
            btnAgregar.ForeColor = Color.White;

            btnEditar.BackColor = Color.RoyalBlue;
            btnEditar.ForeColor = Color.White;

            btnEliminar.BackColor = Color.Firebrick;
            btnEliminar.ForeColor = Color.White;

            CargarEmpresas();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var formEditor = new FormCompanyEditor();
            formEditor.Show();
            this.Hide();
        }
        private void CargarEmpresas()
        {
            using (var context = new AppDbContext())
            {
                var empresas = context.Empresa
                                      .OrderBy(e => e.Nombre)
                                      .ToList();

                dgvEmpresas.DataSource = empresas;
                dgvEmpresas.Columns["EmpresaID"].Visible = false;
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            using (var context = new AppDbContext())
            {
                var filtro = txtBuscar.Text.Trim();

                var empresas = context.Empresa
                                      .Where(x => x.Nombre.Contains(filtro))
                                      .OrderBy(x => x.Nombre)
                                      .ToList();

                dgvEmpresas.DataSource = empresas;
                dgvEmpresas.Columns["EmpresaID"].Visible = false;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvEmpresas.SelectedRows.Count != 1)
            {
                MessageBox.Show("Por favor, selecciona una sola empresa para editar.");
                return;
            }

            int empresaId = (int)dgvEmpresas.SelectedRows[0].Cells["EmpresaID"].Value;
            var formEditor = new FormCompanyEditor(empresaId);
            formEditor.Show();
            this.Hide();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEmpresas.SelectedRows.Count != 1)
            {
                MessageBox.Show("Selecciona una empresa para eliminar.");
                return;
            }

            var confirm = MessageBox.Show("¿Seguro que deseas eliminar esta empresa?",
                                          "Confirmar eliminación",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                int id = (int)dgvEmpresas.SelectedRows[0].Cells["EmpresaID"].Value;
                var empresa = context.Empresa.Find(id);

                if (empresa != null)
                {
                    context.Empresa.Remove(empresa);
                    context.SaveChanges();
                    MessageBox.Show("Empresa eliminada correctamente.");
                    CargarEmpresas();
                }
                else
                {
                    MessageBox.Show("No se encontro la empresa a eliminar.");
                }
            }
        }
    }
}
