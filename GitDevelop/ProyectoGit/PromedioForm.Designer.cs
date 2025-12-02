/*
 * Creado por SharpDevelop.
 * Usuario: zamud
 * Fecha: 21/11/2025
 * Hora: 08:07 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace programa_22
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lblFecha = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.txtParcial1 = new System.Windows.Forms.TextBox();
			this.txtParcial2 = new System.Windows.Forms.TextBox();
			this.txtParcial3 = new System.Windows.Forms.TextBox();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.cmbGrado = new System.Windows.Forms.ComboBox();
			this.cmbEspecialidad = new System.Windows.Forms.ComboBox();
			this.comboBox3 = new System.Windows.Forms.ComboBox();
			this.btnRegistrar = new System.Windows.Forms.Button();
			this.btnSalir = new System.Windows.Forms.Button();
			this.btnCancelar = new System.Windows.Forms.Button();
			this.lvlDatos = new System.Windows.Forms.ListView();
			this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader6 = new System.Windows.Forms.ColumnHeader();
			this.label3 = new System.Windows.Forms.Label();
			this.txtPromedio = new System.Windows.Forms.TextBox();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Maroon;
			this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(147, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(343, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "BOLETA DE CALIFICACIONES ";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(315, 132);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(73, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Fecha actual:";
			// 
			// lblFecha
			// 
			this.lblFecha.Location = new System.Drawing.Point(394, 132);
			this.lblFecha.Name = "lblFecha";
			this.lblFecha.Size = new System.Drawing.Size(100, 23);
			this.lblFecha.TabIndex = 2;
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(54, 129);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(123, 23);
			this.label4.TabIndex = 3;
			this.label4.Text = "Asignatura o Submodulo";
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(232, 106);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(73, 23);
			this.label5.TabIndex = 4;
			this.label5.Text = "Especialidad:";
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(54, 106);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(48, 23);
			this.label6.TabIndex = 5;
			this.label6.Text = "Grado:";
			// 
			// label7
			// 
			this.label7.Location = new System.Drawing.Point(413, 54);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(100, 23);
			this.label7.TabIndex = 6;
			this.label7.Text = "Parcial 3";
			// 
			// label8
			// 
			this.label8.Location = new System.Drawing.Point(315, 54);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(60, 23);
			this.label8.TabIndex = 7;
			this.label8.Text = "Parcial 2";
			// 
			// label9
			// 
			this.label9.Location = new System.Drawing.Point(232, 54);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(48, 23);
			this.label9.TabIndex = 8;
			this.label9.Text = "Parcial 1";
			// 
			// label10
			// 
			this.label10.Location = new System.Drawing.Point(54, 54);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(100, 23);
			this.label10.TabIndex = 9;
			this.label10.Text = "Nombre de Alumno";
			// 
			// txtParcial1
			// 
			this.txtParcial1.Location = new System.Drawing.Point(232, 80);
			this.txtParcial1.Name = "txtParcial1";
			this.txtParcial1.Size = new System.Drawing.Size(53, 20);
			this.txtParcial1.TabIndex = 10;
			// 
			// txtParcial2
			// 
			this.txtParcial2.Location = new System.Drawing.Point(315, 80);
			this.txtParcial2.Name = "txtParcial2";
			this.txtParcial2.Size = new System.Drawing.Size(52, 20);
			this.txtParcial2.TabIndex = 11;
			// 
			// txtParcial3
			// 
			this.txtParcial3.Location = new System.Drawing.Point(413, 80);
			this.txtParcial3.Name = "txtParcial3";
			this.txtParcial3.Size = new System.Drawing.Size(52, 20);
			this.txtParcial3.TabIndex = 12;
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(54, 80);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(143, 20);
			this.txtNombre.TabIndex = 13;
			// 
			// cmbGrado
			// 
			this.cmbGrado.FormattingEnabled = true;
			this.cmbGrado.Location = new System.Drawing.Point(108, 103);
			this.cmbGrado.Name = "cmbGrado";
			this.cmbGrado.Size = new System.Drawing.Size(45, 21);
			this.cmbGrado.TabIndex = 14;
			// 
			// cmbEspecialidad
			// 
			this.cmbEspecialidad.FormattingEnabled = true;
			this.cmbEspecialidad.Location = new System.Drawing.Point(315, 103);
			this.cmbEspecialidad.Name = "cmbEspecialidad";
			this.cmbEspecialidad.Size = new System.Drawing.Size(45, 21);
			this.cmbEspecialidad.TabIndex = 15;
			// 
			// comboBox3
			// 
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Items.AddRange(new object[] {
									"Formacion Socioemocional ll",
									"Ingles lll",
									"Lengua y comunicacion lll",
									"Ecosistemas: interacciones, energia y dinamica",
									"Pensamiento matematico lll",
									"Aplica metodologias agiles para el desarrollo de software",
									"Emplea frameworks para el desarrollo de software"});
			this.comboBox3.Location = new System.Drawing.Point(201, 126);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new System.Drawing.Size(45, 21);
			this.comboBox3.TabIndex = 16;
			// 
			// btnRegistrar
			// 
			this.btnRegistrar.Location = new System.Drawing.Point(54, 155);
			this.btnRegistrar.Name = "btnRegistrar";
			this.btnRegistrar.Size = new System.Drawing.Size(75, 23);
			this.btnRegistrar.TabIndex = 17;
			this.btnRegistrar.Text = "Registrar";
			this.btnRegistrar.UseVisualStyleBackColor = true;
			this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrarClick);
			// 
			// btnSalir
			// 
			this.btnSalir.Location = new System.Drawing.Point(232, 155);
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.Size = new System.Drawing.Size(75, 23);
			this.btnSalir.TabIndex = 18;
			this.btnSalir.Text = "Salir";
			this.btnSalir.UseVisualStyleBackColor = true;
			this.btnSalir.Click += new System.EventHandler(this.BtnSalirClick);
			// 
			// btnCancelar
			// 
			this.btnCancelar.Location = new System.Drawing.Point(147, 155);
			this.btnCancelar.Name = "btnCancelar";
			this.btnCancelar.Size = new System.Drawing.Size(75, 23);
			this.btnCancelar.TabIndex = 19;
			this.btnCancelar.Text = "Cancelar";
			this.btnCancelar.UseVisualStyleBackColor = true;
			this.btnCancelar.Click += new System.EventHandler(this.BtnCancelarClick);
			// 
			// lvlDatos
			// 
			this.lvlDatos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
									this.columnHeader1,
									this.columnHeader2,
									this.columnHeader3,
									this.columnHeader4,
									this.columnHeader5,
									this.columnHeader6});
			this.lvlDatos.Location = new System.Drawing.Point(54, 194);
			this.lvlDatos.Name = "lvlDatos";
			this.lvlDatos.Size = new System.Drawing.Size(586, 121);
			this.lvlDatos.TabIndex = 20;
			this.lvlDatos.UseCompatibleStateImageBehavior = false;
			this.lvlDatos.View = System.Windows.Forms.View.Details;
			// 
			// columnHeader1
			// 
			this.columnHeader1.Text = "Asignatura o Submodulo";
			// 
			// columnHeader2
			// 
			this.columnHeader2.Text = "Parcial 1";
			// 
			// columnHeader3
			// 
			this.columnHeader3.Text = "Parcial 2";
			// 
			// columnHeader4
			// 
			this.columnHeader4.Text = "Parcial 3";
			// 
			// columnHeader5
			// 
			this.columnHeader5.Text = "Promedio";
			// 
			// columnHeader6
			// 
			this.columnHeader6.Text = "Aprobado/Reprobado";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(54, 336);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(113, 23);
			this.label3.TabIndex = 21;
			this.label3.Text = "PROMEDIO FINAL:";
			// 
			// txtPromedio
			// 
			this.txtPromedio.Location = new System.Drawing.Point(174, 336);
			this.txtPromedio.Name = "txtPromedio";
			this.txtPromedio.Size = new System.Drawing.Size(100, 20);
			this.txtPromedio.TabIndex = 22;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(519, 31);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(100, 93);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox1.TabIndex = 23;
			this.pictureBox1.TabStop = false;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.ClientSize = new System.Drawing.Size(666, 396);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.txtPromedio);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.lvlDatos);
			this.Controls.Add(this.btnCancelar);
			this.Controls.Add(this.btnSalir);
			this.Controls.Add(this.btnRegistrar);
			this.Controls.Add(this.comboBox3);
			this.Controls.Add(this.cmbEspecialidad);
			this.Controls.Add(this.cmbGrado);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.txtParcial3);
			this.Controls.Add(this.txtParcial2);
			this.Controls.Add(this.txtParcial1);
			this.Controls.Add(this.label10);
			this.Controls.Add(this.label9);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.lblFecha);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "MainForm";
			this.Text = "programa 22";
			this.Load += new System.EventHandler(this.MainFormLoad);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.TextBox txtPromedio;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.ColumnHeader columnHeader6;
		private System.Windows.Forms.ColumnHeader columnHeader5;
		private System.Windows.Forms.ColumnHeader columnHeader4;
		private System.Windows.Forms.ColumnHeader columnHeader3;
		private System.Windows.Forms.ColumnHeader columnHeader2;
		private System.Windows.Forms.ColumnHeader columnHeader1;
		private System.Windows.Forms.ListView lvlDatos;
		private System.Windows.Forms.Button btnCancelar;
		private System.Windows.Forms.Button btnSalir;
		private System.Windows.Forms.Button btnRegistrar;
		private System.Windows.Forms.ComboBox comboBox3;
		private System.Windows.Forms.ComboBox cmbEspecialidad;
		private System.Windows.Forms.ComboBox cmbGrado;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.TextBox txtParcial3;
		private System.Windows.Forms.TextBox txtParcial2;
		private System.Windows.Forms.TextBox txtParcial1;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label lblFecha;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}
