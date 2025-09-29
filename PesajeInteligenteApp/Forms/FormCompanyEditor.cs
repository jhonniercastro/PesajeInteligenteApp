using PesajeInteligenteApp.Forms;
using PesajeInteligenteApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PesajeInteligenteApp
{
    public partial class FormCompanyEditor : Form
    {
        private int? empresaId;
        public FormCompanyEditor(int? id = null)
        {
            InitializeComponent();
            empresaId = id;
            if (empresaId.HasValue)
            {
                btnAgregar.Text = "Editar";
                CargarEmpresa();
            }
            else
            {
                lblTitulo.Text = "Creando nueva Empresa";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            FormCompanyList formCompanyList = new FormCompanyList();
            formCompanyList.Show();
            this.Hide();
        }
        private void CargarEmpresa()
        {
            using (var context = new AppDbContext())
            {
                var empresa = context.Empresa.Find(empresaId);
                if (empresa == null) return;

                txtNombre.Text = empresa.Nombre;
                txtCodigo.Text = empresa.Codigo.ToString();
                txtDireccion.Text = empresa.Dirección;
                txtTelefono.Text = empresa.Telefono;
                txtCiudad.Text = empresa.Ciudad;
                txtDepartamento.Text = empresa.Departamento;
                txtPais.Text = empresa.Pais;

                lblTitulo.Text = "Editando Empresa";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre es obligatorio.");
                    return;
                }

                if (!int.TryParse(txtCodigo.Text, out int codigo))
                {
                    MessageBox.Show("El codigo debe ser un numero valido.");
                    return;
                }

                using (var context = new AppDbContext())
                {
                    Empresa empresa;

                    if (empresaId.HasValue)
                    {
                        empresa = context.Empresa.Find(empresaId);
                        if (empresa == null)
                        {
                            MessageBox.Show("No se encontró la empresa a editar.");
                            return;
                        }

                        empresa.Nombre = txtNombre.Text.Trim();
                        empresa.Codigo = codigo;
                        empresa.Dirección = txtDireccion.Text.Trim();
                        empresa.Telefono = txtTelefono.Text.Trim();
                        empresa.Ciudad = txtCiudad.Text.Trim();
                        empresa.Departamento = txtDepartamento.Text.Trim();
                        empresa.Pais = txtPais.Text.Trim();
                        empresa.FechaModificacion = DateTime.Now;
                    }
                    else
                    {
                        empresa = new Empresa
                        {
                            Nombre = txtNombre.Text.Trim(),
                            Codigo = codigo,
                            Dirección = txtDireccion.Text.Trim(),
                            Telefono = txtTelefono.Text.Trim(),
                            Ciudad = txtCiudad.Text.Trim(),
                            Departamento = txtDepartamento.Text.Trim(),
                            Pais = txtPais.Text.Trim(),
                            FechaCreacion = DateTime.Now,
                            FechaModificacion = DateTime.Now
                        };

                        context.Empresa.Add(empresa);
                    }
                    context.SaveChanges();
                }
                MessageBox.Show("Empresa guardada correctamente.");
                FormCompanyList formCompanyList = new FormCompanyList();
                formCompanyList.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ha ocurrido un error al agregar una nueva empresa.\nError: " + ex.Message);
            }
        }
    }
}
