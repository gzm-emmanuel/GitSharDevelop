/*
 * Creado por SharpDevelop.
 * Usuario: zamud
 * Fecha: 29/11/2025
 * Hora: 07:55 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


namespace ProyectoGit
{
	/// <summary>
	/// Description of AleatoriosForm.
	/// </summary>
	public partial class AleatoriosForm : Form
	{
		public AleatoriosForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnGenerarClick(object sender, EventArgs e)
		{
			 Random rnd = new Random();
            int[] nums = new int[10];

            lstOriginal.Items.Clear();
            lstOrdenado.Items.Clear();

            for (int i = 0; i < 10; i++)
            {
                nums[i] = rnd.Next(0, 100);
                lstOriginal.Items.Add(nums[i]);
            }

            var ordenados = nums.OrderBy(x => x).ToArray();

            foreach (int n in ordenados)
                lstOrdenado.Items.Add(n);
		}
	}
}
