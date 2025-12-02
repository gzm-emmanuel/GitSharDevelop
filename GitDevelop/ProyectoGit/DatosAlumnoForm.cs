/*
 * Creado por SharpDevelop.
 * Usuario: zamud
 * Fecha: 29/11/2025
 * Hora: 07:53 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoGit
{
	/// <summary>
	/// Description of DatosAlumnoForm.
	/// </summary>
	public partial class DatosAlumnoForm : Form
	{
		public DatosAlumnoForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		
		
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			lstDatos.Items.Clear();

            lstDatos.Items.Add("Nombre: " + txt1.Text);
            lstDatos.Items.Add("Apellido Paterno: " + txt2.Text);
            lstDatos.Items.Add("Apellido Materno: " + txt3.Text);
            lstDatos.Items.Add("Edad: " + txt4.Text);
            lstDatos.Items.Add("Dirección: " + txt5.Text);
            lstDatos.Items.Add("Teléfono: " + txt6.Text);
            lstDatos.Items.Add("Correo: " + txt7.Text);
            lstDatos.Items.Add("Turno: " + txt8.Text);
            lstDatos.Items.Add("Grupo: " + txt9.Text);
            lstDatos.Items.Add("Especialidad: " + txt10.Text);

            MessageBox.Show("Datos guardados y mostrados");
		}
	}
}
