namespace Villarroel_Justin_CurvaBezier
{
    partial class frmCurvas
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
            this.grPicture = new System.Windows.Forms.GroupBox();
            this.picBezier = new System.Windows.Forms.PictureBox();
            this.btnDraw = new System.Windows.Forms.Button();
            this.lbGraficar = new System.Windows.Forms.Label();
            this.btnClean = new System.Windows.Forms.Button();
            this.lblLimpiar = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnB_Spline = new System.Windows.Forms.Button();
            this.grPicture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBezier)).BeginInit();
            this.SuspendLayout();
            // 
            // grPicture
            // 
            this.grPicture.Controls.Add(this.picBezier);
            this.grPicture.Location = new System.Drawing.Point(120, 12);
            this.grPicture.Name = "grPicture";
            this.grPicture.Size = new System.Drawing.Size(840, 487);
            this.grPicture.TabIndex = 0;
            this.grPicture.TabStop = false;
            // 
            // picBezier
            // 
            this.picBezier.Location = new System.Drawing.Point(6, 22);
            this.picBezier.Name = "picBezier";
            this.picBezier.Size = new System.Drawing.Size(827, 459);
            this.picBezier.TabIndex = 0;
            this.picBezier.TabStop = false;
            this.picBezier.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picBezier_MouseDown);
            // 
            // btnDraw
            // 
            this.btnDraw.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDraw.Location = new System.Drawing.Point(23, 34);
            this.btnDraw.Name = "btnDraw";
            this.btnDraw.Size = new System.Drawing.Size(75, 64);
            this.btnDraw.TabIndex = 1;
            this.btnDraw.Text = "⚒️";
            this.btnDraw.UseVisualStyleBackColor = true;
            this.btnDraw.Click += new System.EventHandler(this.btnDraw_Click);
            // 
            // lbGraficar
            // 
            this.lbGraficar.AutoSize = true;
            this.lbGraficar.Location = new System.Drawing.Point(12, 101);
            this.lbGraficar.Name = "lbGraficar";
            this.lbGraficar.Size = new System.Drawing.Size(95, 16);
            this.lbGraficar.TabIndex = 2;
            this.lbGraficar.Text = "Graficar Bezier";
            // 
            // btnClean
            // 
            this.btnClean.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClean.Location = new System.Drawing.Point(23, 310);
            this.btnClean.Name = "btnClean";
            this.btnClean.Size = new System.Drawing.Size(75, 64);
            this.btnClean.TabIndex = 3;
            this.btnClean.Text = "🧹";
            this.btnClean.UseVisualStyleBackColor = true;
            this.btnClean.Click += new System.EventHandler(this.btnClean_Click);
            // 
            // lblLimpiar
            // 
            this.lblLimpiar.AutoSize = true;
            this.lblLimpiar.Location = new System.Drawing.Point(36, 377);
            this.lblLimpiar.Name = "lblLimpiar";
            this.lblLimpiar.Size = new System.Drawing.Size(51, 16);
            this.lblLimpiar.TabIndex = 4;
            this.lblLimpiar.Text = "Limpiar";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 236);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Graficar B_Spline";
            // 
            // btnB_Spline
            // 
            this.btnB_Spline.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnB_Spline.Location = new System.Drawing.Point(23, 169);
            this.btnB_Spline.Name = "btnB_Spline";
            this.btnB_Spline.Size = new System.Drawing.Size(75, 64);
            this.btnB_Spline.TabIndex = 5;
            this.btnB_Spline.Text = "⚒️";
            this.btnB_Spline.UseVisualStyleBackColor = true;
            this.btnB_Spline.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmCurvaBezier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 533);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnB_Spline);
            this.Controls.Add(this.lblLimpiar);
            this.Controls.Add(this.btnClean);
            this.Controls.Add(this.lbGraficar);
            this.Controls.Add(this.btnDraw);
            this.Controls.Add(this.grPicture);
            this.Name = "frmCurvaBezier";
            this.Text = "Curva Bezier";
            this.grPicture.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBezier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grPicture;
        private System.Windows.Forms.PictureBox picBezier;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.Label lbGraficar;
        private System.Windows.Forms.Button btnClean;
        private System.Windows.Forms.Label lblLimpiar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnB_Spline;
    }
}

