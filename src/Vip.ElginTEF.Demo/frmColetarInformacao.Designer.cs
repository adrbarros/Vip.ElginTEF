namespace Vip.ElginTEF.Demo
{
    partial class frmColetarInformacao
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
            this.pnlCabecalho = new System.Windows.Forms.Panel();
            this.lblMensagemUsuario = new System.Windows.Forms.Label();
            this.lblTituloCabecalho = new System.Windows.Forms.Label();
            this.pnlConteudo = new System.Windows.Forms.Panel();
            this.ltbOpcoes = new System.Windows.Forms.ListBox();
            this.txtInformacao = new System.Windows.Forms.TextBox();
            this.lblDica = new System.Windows.Forms.Label();
            this.flpBotoes = new System.Windows.Forms.FlowLayoutPanel();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pnlCabecalho.SuspendLayout();
            this.pnlConteudo.SuspendLayout();
            this.flpBotoes.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlCabecalho
            //
            this.pnlCabecalho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(33)))), ((int)(((byte)(52)))));
            this.pnlCabecalho.Controls.Add(this.lblMensagemUsuario);
            this.pnlCabecalho.Controls.Add(this.lblTituloCabecalho);
            this.pnlCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCabecalho.Location = new System.Drawing.Point(0, 0);
            this.pnlCabecalho.Name = "pnlCabecalho";
            this.pnlCabecalho.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlCabecalho.Size = new System.Drawing.Size(480, 96);
            this.pnlCabecalho.TabIndex = 0;
            //
            // lblMensagemUsuario
            //
            this.lblMensagemUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMensagemUsuario.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblMensagemUsuario.ForeColor = System.Drawing.Color.White;
            this.lblMensagemUsuario.Location = new System.Drawing.Point(16, 28);
            this.lblMensagemUsuario.Name = "lblMensagemUsuario";
            this.lblMensagemUsuario.Size = new System.Drawing.Size(448, 58);
            this.lblMensagemUsuario.TabIndex = 1;
            this.lblMensagemUsuario.Text = "Mensagem do TEF";
            this.lblMensagemUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTituloCabecalho
            //
            this.lblTituloCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloCabecalho.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTituloCabecalho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(210)))));
            this.lblTituloCabecalho.Location = new System.Drawing.Point(16, 10);
            this.lblTituloCabecalho.Name = "lblTituloCabecalho";
            this.lblTituloCabecalho.Size = new System.Drawing.Size(448, 18);
            this.lblTituloCabecalho.TabIndex = 0;
            this.lblTituloCabecalho.Text = "O TEF SOLICITA";
            //
            // pnlConteudo
            //
            this.pnlConteudo.Controls.Add(this.ltbOpcoes);
            this.pnlConteudo.Controls.Add(this.txtInformacao);
            this.pnlConteudo.Controls.Add(this.lblDica);
            this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConteudo.Location = new System.Drawing.Point(0, 96);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this.pnlConteudo.Size = new System.Drawing.Size(480, 236);
            this.pnlConteudo.TabIndex = 1;
            //
            // ltbOpcoes
            //
            this.ltbOpcoes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ltbOpcoes.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ltbOpcoes.FormattingEnabled = true;
            this.ltbOpcoes.IntegralHeight = false;
            this.ltbOpcoes.ItemHeight = 20;
            this.ltbOpcoes.Location = new System.Drawing.Point(16, 62);
            this.ltbOpcoes.Name = "ltbOpcoes";
            this.ltbOpcoes.Size = new System.Drawing.Size(448, 166);
            this.ltbOpcoes.TabIndex = 2;
            this.ltbOpcoes.DoubleClick += new System.EventHandler(this.ltbOpcoes_DoubleClick);
            //
            // txtInformacao
            //
            this.txtInformacao.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtInformacao.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtInformacao.Location = new System.Drawing.Point(16, 32);
            this.txtInformacao.Name = "txtInformacao";
            this.txtInformacao.Size = new System.Drawing.Size(448, 30);
            this.txtInformacao.TabIndex = 1;
            this.txtInformacao.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInformacao_KeyPress);
            //
            // lblDica
            //
            this.lblDica.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDica.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.lblDica.Location = new System.Drawing.Point(16, 12);
            this.lblDica.Name = "lblDica";
            this.lblDica.Size = new System.Drawing.Size(448, 20);
            this.lblDica.TabIndex = 0;
            this.lblDica.Text = "Enter confirma, Esc cancela.";
            //
            // flpBotoes
            //
            this.flpBotoes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.flpBotoes.Controls.Add(this.btnConfirmar);
            this.flpBotoes.Controls.Add(this.btnCancelar);
            this.flpBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpBotoes.Location = new System.Drawing.Point(0, 332);
            this.flpBotoes.Name = "flpBotoes";
            this.flpBotoes.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.flpBotoes.Size = new System.Drawing.Size(480, 52);
            this.flpBotoes.TabIndex = 2;
            //
            // btnConfirmar
            //
            this.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.btnConfirmar.FlatAppearance.BorderSize = 0;
            this.btnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnConfirmar.ForeColor = System.Drawing.Color.White;
            this.btnConfirmar.Location = new System.Drawing.Point(355, 11);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(110, 32);
            this.btnConfirmar.TabIndex = 0;
            this.btnConfirmar.Text = "Confirmar";
            this.btnConfirmar.UseVisualStyleBackColor = false;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            //
            // btnCancelar
            //
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(239, 11);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(110, 32);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            //
            // frmColetarInformacao
            //
            this.AcceptButton = this.btnConfirmar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(480, 384);
            this.Controls.Add(this.pnlConteudo);
            this.Controls.Add(this.flpBotoes);
            this.Controls.Add(this.pnlCabecalho);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmColetarInformacao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Coleta de informação - TEF";
            this.pnlCabecalho.ResumeLayout(false);
            this.pnlConteudo.ResumeLayout(false);
            this.pnlConteudo.PerformLayout();
            this.flpBotoes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCabecalho;
        private System.Windows.Forms.Label lblMensagemUsuario;
        private System.Windows.Forms.Label lblTituloCabecalho;
        private System.Windows.Forms.Panel pnlConteudo;
        private System.Windows.Forms.ListBox ltbOpcoes;
        private System.Windows.Forms.TextBox txtInformacao;
        private System.Windows.Forms.Label lblDica;
        private System.Windows.Forms.FlowLayoutPanel flpBotoes;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
