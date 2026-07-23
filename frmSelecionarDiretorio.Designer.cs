namespace MapeadorProjetos
{
    partial class frmSelecionarDiretorio
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSelecionarDiretorio));
            lblDiretorioMapear = new Label();
            txtDiretorioSelecionado = new TextBox();
            btnSelecionarDiretorio = new Button();
            btnConfirmar = new Button();
            SuspendLayout();
            // 
            // lblDiretorioMapear
            // 
            lblDiretorioMapear.AutoSize = true;
            lblDiretorioMapear.Location = new Point(12, 9);
            lblDiretorioMapear.Name = "lblDiretorioMapear";
            lblDiretorioMapear.Size = new Size(175, 20);
            lblDiretorioMapear.TabIndex = 0;
            lblDiretorioMapear.Text = "Diretório a ser mapeado:";
            // 
            // txtDiretorioSelecionado
            // 
            txtDiretorioSelecionado.Enabled = false;
            txtDiretorioSelecionado.Location = new Point(15, 39);
            txtDiretorioSelecionado.Name = "txtDiretorioSelecionado";
            txtDiretorioSelecionado.Size = new Size(383, 27);
            txtDiretorioSelecionado.TabIndex = 1;
            // 
            // btnSelecionarDiretorio
            // 
            btnSelecionarDiretorio.BackColor = SystemColors.ButtonFace;
            btnSelecionarDiretorio.FlatAppearance.BorderSize = 0;
            btnSelecionarDiretorio.Image = (Image)resources.GetObject("btnSelecionarDiretorio.Image");
            btnSelecionarDiretorio.Location = new Point(404, 39);
            btnSelecionarDiretorio.Name = "btnSelecionarDiretorio";
            btnSelecionarDiretorio.Size = new Size(44, 29);
            btnSelecionarDiretorio.TabIndex = 2;
            btnSelecionarDiretorio.UseVisualStyleBackColor = false;
            btnSelecionarDiretorio.Click += btnSelecionarDiretorio_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(454, 39);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(94, 29);
            btnConfirmar.TabIndex = 3;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // frmSelecionarDiretorio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(569, 91);
            Controls.Add(btnConfirmar);
            Controls.Add(btnSelecionarDiretorio);
            Controls.Add(txtDiretorioSelecionado);
            Controls.Add(lblDiretorioMapear);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmSelecionarDiretorio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Selecionar diretório";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDiretorioMapear;
        private TextBox txtDiretorioSelecionado;
        private Button btnSelecionarDiretorio;
        private Button btnConfirmar;
    }
}
