/*
 * Creado por SharpDevelop.
 * Usuario: zamud
 * Fecha: 21/11/2025
 * Hora: 08:07 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace programa_22
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnRegistrarClick(object sender, EventArgs e)
		{
			// Capturar datos
    string asignatura=comboBox3.Text;
    double p1 = double.Parse(txtParcial1.Text);
    double p2 = double.Parse(txtParcial2.Text);
    double p3 = double.Parse(txtParcial3.Text);

    // Obtener grado y especialidad desde combo box
    string grado = cmbGrado.Text;
    string especialidad = cmbEspecialidad.Text;

    // Calcular promedio
    double promedio = (p1 + p2 + p3) / 3;

    // Estado
    string estado = (promedio >= 6) ? "Aprobado" : "Reprobado";
    
    txtPromedio.Text = promedio.ToString("0.0");
    // Crear fila para el ListView
    ListViewItem fila = new ListViewItem(asignatura);
    fila.SubItems.Add(p1 .ToString());
    fila.SubItems.Add(p2.ToString());
    fila.SubItems.Add(p3.ToString());
    fila.SubItems.Add(promedio.ToString("0.0"));
    fila.SubItems.Add(estado);
    fila.SubItems.Add(grado);
    fila.SubItems.Add(especialidad);

    // Agregar a la lista
    lvlDatos.Items.Add(fila);

    MessageBox.Show("Registro añadido correctamente.");
		}
		
		void MainFormLoad(object sender, EventArgs e)
		{
			lblFecha.Text=DateTime.Today.Date.ToString("d");
			// Grados
            cmbGrado.Items.Add("1");
            cmbGrado.Items.Add("2");
            cmbGrado.Items.Add("3");
            cmbGrado.Items.Add("4");
            cmbGrado.Items.Add("5");
            cmbGrado.Items.Add("6");

            // Especialidad
            cmbEspecialidad.Items.Add("Alimentos");
            cmbEspecialidad.Items.Add("Macanica");
            cmbEspecialidad.Items.Add("Soporte");
            cmbEspecialidad.Items.Add("Programacion");
            cmbEspecialidad.Items.Add("Ciberseguridad");
            cmbEspecialidad.Items.Add("Administracion");
            
		}
		
		void BtnCancelarClick(object sender, EventArgs e)
		{
			txtNombre.Clear();
            txtParcial1.Clear();
            txtParcial2.Clear();
            txtParcial3.Clear();
            txtPromedio.Clear();

            cmbGrado.SelectedIndex = -1;
            cmbEspecialidad.SelectedIndex = -1;
		}
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
