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
	/// Description of MenuForm.
	/// </summary>
	public partial class MenuForm : Form
	{
		public MenuForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void DatosAlumnosToolStripMenuItemClick(object sender, EventArgs e)
		{
			new DatosAlumnoForm().ShowDialog();
		}
		
		void PromedioToolStripMenuItemClick(object sender, EventArgs e)
		{
			new PromediosForm().ShowDialog();
		}
		
		void AleatoriosToolStripMenuItemClick(object sender, EventArgs e)
		{
			 new AleatoriosForm().ShowDialog();
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			 Application.Exit();
		}
	}
}
