
namespace CapaVista_Menu
{
    partial class frmMantenimiento
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tituloMantenimiento = new System.Windows.Forms.Label();
            this.Gpb_datos_empleados = new System.Windows.Forms.GroupBox();
            this.lbl_fechaNac_empleado = new System.Windows.Forms.Label();
            this.lbl_telefono_empl = new System.Windows.Forms.Label();
            this.Txt_salario = new System.Windows.Forms.TextBox();
            this.lbl_dpi_empleado = new System.Windows.Forms.Label();
            this.Txt_nombre_puesto = new System.Windows.Forms.TextBox();
            this.lbl_nombre_puesto = new System.Windows.Forms.Label();
            this.Txt_id_tipopuesto = new System.Windows.Forms.TextBox();
            this.lbl_id_empleado = new System.Windows.Forms.Label();
            this.Gpb_opciones_empleados = new System.Windows.Forms.GroupBox();
            this.Btn_cancelar = new System.Windows.Forms.Button();
            this.Btn_nuevo_empleado = new System.Windows.Forms.Button();
            this.Btn_guardar_empleado = new System.Windows.Forms.Button();
            this.Btn_eliminar_empleado = new System.Windows.Forms.Button();
            this.Btn_salir_empleado = new System.Windows.Forms.Button();
            this.Btn_modificar_empleado = new System.Windows.Forms.Button();
            this.Btn_reporte = new System.Windows.Forms.Button();
            this.lbl_salario = new System.Windows.Forms.Label();
            this.Gpb_datos_empleados.SuspendLayout();
            this.Gpb_opciones_empleados.SuspendLayout();
            this.SuspendLayout();
            // 
            // tituloMantenimiento
            // 
            this.tituloMantenimiento.AutoSize = true;
            this.tituloMantenimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tituloMantenimiento.Location = new System.Drawing.Point(16, 24);
            this.tituloMantenimiento.Name = "tituloMantenimiento";
            this.tituloMantenimiento.Size = new System.Drawing.Size(387, 32);
            this.tituloMantenimiento.TabIndex = 0;
            this.tituloMantenimiento.Text = "Mantenimiento Tipo Puesto";
            // 
            // Gpb_datos_empleados
            // 
            this.Gpb_datos_empleados.Controls.Add(this.lbl_salario);
            this.Gpb_datos_empleados.Controls.Add(this.lbl_fechaNac_empleado);
            this.Gpb_datos_empleados.Controls.Add(this.lbl_telefono_empl);
            this.Gpb_datos_empleados.Controls.Add(this.Txt_salario);
            this.Gpb_datos_empleados.Controls.Add(this.lbl_dpi_empleado);
            this.Gpb_datos_empleados.Controls.Add(this.Txt_nombre_puesto);
            this.Gpb_datos_empleados.Controls.Add(this.lbl_nombre_puesto);
            this.Gpb_datos_empleados.Controls.Add(this.Txt_id_tipopuesto);
            this.Gpb_datos_empleados.Controls.Add(this.lbl_id_empleado);
            this.Gpb_datos_empleados.Font = new System.Drawing.Font("Rockwell", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gpb_datos_empleados.Location = new System.Drawing.Point(12, 75);
            this.Gpb_datos_empleados.Name = "Gpb_datos_empleados";
            this.Gpb_datos_empleados.Size = new System.Drawing.Size(479, 215);
            this.Gpb_datos_empleados.TabIndex = 4;
            this.Gpb_datos_empleados.TabStop = false;
            this.Gpb_datos_empleados.Text = "Datos";
            // 
            // lbl_fechaNac_empleado
            // 
            this.lbl_fechaNac_empleado.AutoSize = true;
            this.lbl_fechaNac_empleado.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fechaNac_empleado.Location = new System.Drawing.Point(6, 218);
            this.lbl_fechaNac_empleado.Name = "lbl_fechaNac_empleado";
            this.lbl_fechaNac_empleado.Size = new System.Drawing.Size(0, 20);
            this.lbl_fechaNac_empleado.TabIndex = 11;
            // 
            // lbl_telefono_empl
            // 
            this.lbl_telefono_empl.AutoSize = true;
            this.lbl_telefono_empl.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_telefono_empl.Location = new System.Drawing.Point(6, 167);
            this.lbl_telefono_empl.Name = "lbl_telefono_empl";
            this.lbl_telefono_empl.Size = new System.Drawing.Size(0, 20);
            this.lbl_telefono_empl.TabIndex = 9;
            // 
            // Txt_salario
            // 
            this.Txt_salario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(236)))), ((int)(((byte)(238)))));
            this.Txt_salario.Location = new System.Drawing.Point(167, 126);
            this.Txt_salario.Name = "Txt_salario";
            this.Txt_salario.Size = new System.Drawing.Size(205, 29);
            this.Txt_salario.TabIndex = 8;
            this.Txt_salario.TextChanged += new System.EventHandler(this.Txt_salario_TextChanged);
            // 
            // lbl_dpi_empleado
            // 
            this.lbl_dpi_empleado.AutoSize = true;
            this.lbl_dpi_empleado.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dpi_empleado.Location = new System.Drawing.Point(6, 126);
            this.lbl_dpi_empleado.Name = "lbl_dpi_empleado";
            this.lbl_dpi_empleado.Size = new System.Drawing.Size(0, 20);
            this.lbl_dpi_empleado.TabIndex = 7;
            // 
            // Txt_nombre_puesto
            // 
            this.Txt_nombre_puesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(236)))), ((int)(((byte)(238)))));
            this.Txt_nombre_puesto.Location = new System.Drawing.Point(167, 76);
            this.Txt_nombre_puesto.Name = "Txt_nombre_puesto";
            this.Txt_nombre_puesto.Size = new System.Drawing.Size(205, 29);
            this.Txt_nombre_puesto.TabIndex = 4;
            this.Txt_nombre_puesto.TextChanged += new System.EventHandler(this.Txt_nombre_puesto_TextChanged);
            // 
            // lbl_nombre_puesto
            // 
            this.lbl_nombre_puesto.AutoSize = true;
            this.lbl_nombre_puesto.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nombre_puesto.Location = new System.Drawing.Point(6, 78);
            this.lbl_nombre_puesto.Name = "lbl_nombre_puesto";
            this.lbl_nombre_puesto.Size = new System.Drawing.Size(135, 20);
            this.lbl_nombre_puesto.TabIndex = 3;
            this.lbl_nombre_puesto.Text = "Nombre Puesto:";
            // 
            // Txt_id_tipopuesto
            // 
            this.Txt_id_tipopuesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(236)))), ((int)(((byte)(238)))));
            this.Txt_id_tipopuesto.Location = new System.Drawing.Point(166, 28);
            this.Txt_id_tipopuesto.Name = "Txt_id_tipopuesto";
            this.Txt_id_tipopuesto.Size = new System.Drawing.Size(205, 29);
            this.Txt_id_tipopuesto.TabIndex = 2;
            this.Txt_id_tipopuesto.TextChanged += new System.EventHandler(this.Txt_id_tipopuesto_TextChanged);
            // 
            // lbl_id_empleado
            // 
            this.lbl_id_empleado.AutoSize = true;
            this.lbl_id_empleado.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_id_empleado.Location = new System.Drawing.Point(6, 37);
            this.lbl_id_empleado.Name = "lbl_id_empleado";
            this.lbl_id_empleado.Size = new System.Drawing.Size(127, 20);
            this.lbl_id_empleado.TabIndex = 1;
            this.lbl_id_empleado.Text = "ID Tipo puesto:";
            // 
            // Gpb_opciones_empleados
            // 
            this.Gpb_opciones_empleados.Controls.Add(this.Btn_cancelar);
            this.Gpb_opciones_empleados.Controls.Add(this.Btn_nuevo_empleado);
            this.Gpb_opciones_empleados.Controls.Add(this.Btn_guardar_empleado);
            this.Gpb_opciones_empleados.Controls.Add(this.Btn_eliminar_empleado);
            this.Gpb_opciones_empleados.Controls.Add(this.Btn_salir_empleado);
            this.Gpb_opciones_empleados.Controls.Add(this.Btn_modificar_empleado);
            this.Gpb_opciones_empleados.Font = new System.Drawing.Font("Rockwell", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gpb_opciones_empleados.Location = new System.Drawing.Point(543, 24);
            this.Gpb_opciones_empleados.Name = "Gpb_opciones_empleados";
            this.Gpb_opciones_empleados.Size = new System.Drawing.Size(195, 463);
            this.Gpb_opciones_empleados.TabIndex = 6;
            this.Gpb_opciones_empleados.TabStop = false;
            this.Gpb_opciones_empleados.Text = "Opciones";
            // 
            // Btn_cancelar
            // 
            this.Btn_cancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(78)))), ((int)(((byte)(88)))));
            this.Btn_cancelar.Font = new System.Drawing.Font("Rockwell", 9.5F);
            this.Btn_cancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(214)))), ((int)(((byte)(221)))));
            this.Btn_cancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_cancelar.Location = new System.Drawing.Point(22, 297);
            this.Btn_cancelar.Name = "Btn_cancelar";
            this.Btn_cancelar.Size = new System.Drawing.Size(136, 52);
            this.Btn_cancelar.TabIndex = 12;
            this.Btn_cancelar.Text = "Cancelar";
            this.Btn_cancelar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btn_cancelar.UseVisualStyleBackColor = false;
            // 
            // Btn_nuevo_empleado
            // 
            this.Btn_nuevo_empleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(78)))), ((int)(((byte)(88)))));
            this.Btn_nuevo_empleado.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_nuevo_empleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(214)))), ((int)(((byte)(221)))));
            this.Btn_nuevo_empleado.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_nuevo_empleado.Location = new System.Drawing.Point(22, 37);
            this.Btn_nuevo_empleado.Name = "Btn_nuevo_empleado";
            this.Btn_nuevo_empleado.Size = new System.Drawing.Size(136, 55);
            this.Btn_nuevo_empleado.TabIndex = 6;
            this.Btn_nuevo_empleado.Text = "Nuevo";
            this.Btn_nuevo_empleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btn_nuevo_empleado.UseVisualStyleBackColor = false;
            // 
            // Btn_guardar_empleado
            // 
            this.Btn_guardar_empleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(78)))), ((int)(((byte)(88)))));
            this.Btn_guardar_empleado.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_guardar_empleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(214)))), ((int)(((byte)(221)))));
            this.Btn_guardar_empleado.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_guardar_empleado.Location = new System.Drawing.Point(22, 103);
            this.Btn_guardar_empleado.Name = "Btn_guardar_empleado";
            this.Btn_guardar_empleado.Size = new System.Drawing.Size(136, 55);
            this.Btn_guardar_empleado.TabIndex = 9;
            this.Btn_guardar_empleado.Text = "Guardar";
            this.Btn_guardar_empleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btn_guardar_empleado.UseVisualStyleBackColor = false;
            // 
            // Btn_eliminar_empleado
            // 
            this.Btn_eliminar_empleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(78)))), ((int)(((byte)(88)))));
            this.Btn_eliminar_empleado.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_eliminar_empleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(214)))), ((int)(((byte)(221)))));
            this.Btn_eliminar_empleado.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_eliminar_empleado.Location = new System.Drawing.Point(22, 225);
            this.Btn_eliminar_empleado.Name = "Btn_eliminar_empleado";
            this.Btn_eliminar_empleado.Size = new System.Drawing.Size(136, 55);
            this.Btn_eliminar_empleado.TabIndex = 8;
            this.Btn_eliminar_empleado.Text = "Eliminar";
            this.Btn_eliminar_empleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btn_eliminar_empleado.UseVisualStyleBackColor = false;
            // 
            // Btn_salir_empleado
            // 
            this.Btn_salir_empleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(78)))), ((int)(((byte)(88)))));
            this.Btn_salir_empleado.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_salir_empleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(214)))), ((int)(((byte)(221)))));
            this.Btn_salir_empleado.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_salir_empleado.Location = new System.Drawing.Point(22, 365);
            this.Btn_salir_empleado.Name = "Btn_salir_empleado";
            this.Btn_salir_empleado.Size = new System.Drawing.Size(136, 52);
            this.Btn_salir_empleado.TabIndex = 9;
            this.Btn_salir_empleado.Text = "   Salir";
            this.Btn_salir_empleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btn_salir_empleado.UseVisualStyleBackColor = false;
            // 
            // Btn_modificar_empleado
            // 
            this.Btn_modificar_empleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(78)))), ((int)(((byte)(88)))));
            this.Btn_modificar_empleado.Font = new System.Drawing.Font("Rockwell", 9F);
            this.Btn_modificar_empleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(214)))), ((int)(((byte)(221)))));
            this.Btn_modificar_empleado.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_modificar_empleado.Location = new System.Drawing.Point(22, 164);
            this.Btn_modificar_empleado.Name = "Btn_modificar_empleado";
            this.Btn_modificar_empleado.Size = new System.Drawing.Size(136, 55);
            this.Btn_modificar_empleado.TabIndex = 7;
            this.Btn_modificar_empleado.Text = "Modificar";
            this.Btn_modificar_empleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btn_modificar_empleado.UseVisualStyleBackColor = false;
            // 
            // Btn_reporte
            // 
            this.Btn_reporte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(78)))), ((int)(((byte)(88)))));
            this.Btn_reporte.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_reporte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(214)))), ((int)(((byte)(221)))));
            this.Btn_reporte.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_reporte.Location = new System.Drawing.Point(364, 330);
            this.Btn_reporte.Name = "Btn_reporte";
            this.Btn_reporte.Size = new System.Drawing.Size(136, 55);
            this.Btn_reporte.TabIndex = 97;
            this.Btn_reporte.Text = "Reporte";
            this.Btn_reporte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btn_reporte.UseVisualStyleBackColor = false;
            // 
            // lbl_salario
            // 
            this.lbl_salario.AutoSize = true;
            this.lbl_salario.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_salario.Location = new System.Drawing.Point(6, 130);
            this.lbl_salario.Name = "lbl_salario";
            this.lbl_salario.Size = new System.Drawing.Size(68, 20);
            this.lbl_salario.TabIndex = 12;
            this.lbl_salario.Text = "Salario:";
            // 
            // frmMantenimiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(774, 489);
            this.Controls.Add(this.Btn_reporte);
            this.Controls.Add(this.Gpb_opciones_empleados);
            this.Controls.Add(this.Gpb_datos_empleados);
            this.Controls.Add(this.tituloMantenimiento);
            this.Name = "frmMantenimiento";
            this.Text = "frmMantenimiento";
            this.Gpb_datos_empleados.ResumeLayout(false);
            this.Gpb_datos_empleados.PerformLayout();
            this.Gpb_opciones_empleados.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label tituloMantenimiento;
        private System.Windows.Forms.GroupBox Gpb_datos_empleados;
        private System.Windows.Forms.Label lbl_fechaNac_empleado;
        private System.Windows.Forms.Label lbl_telefono_empl;
        private System.Windows.Forms.TextBox Txt_salario;
        private System.Windows.Forms.Label lbl_dpi_empleado;
        private System.Windows.Forms.TextBox Txt_nombre_puesto;
        private System.Windows.Forms.Label lbl_nombre_puesto;
        private System.Windows.Forms.TextBox Txt_id_tipopuesto;
        private System.Windows.Forms.Label lbl_id_empleado;
        private System.Windows.Forms.GroupBox Gpb_opciones_empleados;
        private System.Windows.Forms.Button Btn_cancelar;
        private System.Windows.Forms.Button Btn_nuevo_empleado;
        private System.Windows.Forms.Button Btn_guardar_empleado;
        private System.Windows.Forms.Button Btn_eliminar_empleado;
        private System.Windows.Forms.Button Btn_salir_empleado;
        private System.Windows.Forms.Button Btn_modificar_empleado;
        private System.Windows.Forms.Button Btn_reporte;
        private System.Windows.Forms.Label lbl_salario;
    }
}