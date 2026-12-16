namespace Vip.ElginTEF.Demo
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            System.Windows.Forms.ListViewGroup lvgResposta = new System.Windows.Forms.ListViewGroup("Resposta da operação", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup lvgTef = new System.Windows.Forms.ListViewGroup("Dados da transação (TEF)", System.Windows.Forms.HorizontalAlignment.Left);
            this.splPrincipal = new System.Windows.Forms.SplitContainer();
            this.tbcOperacoes = new System.Windows.Forms.TabControl();
            this.tbpPagamento = new System.Windows.Forms.TabPage();
            this.tlpPagamento = new System.Windows.Forms.TableLayoutPanel();
            this.lblTipoOperacao = new System.Windows.Forms.Label();
            this.cboTipoOperacao = new System.Windows.Forms.ComboBox();
            this.lblValor = new System.Windows.Forms.Label();
            this.nudValor = new System.Windows.Forms.NumericUpDown();
            this.lblParcelas = new System.Windows.Forms.Label();
            this.nudParcelas = new System.Windows.Forms.NumericUpDown();
            this.btnExecutarPagamento = new System.Windows.Forms.Button();
            this.tbpPix = new System.Windows.Forms.TabPage();
            this.tlpPix = new System.Windows.Forms.TableLayoutPanel();
            this.lblValorPix = new System.Windows.Forms.Label();
            this.nudValorPix = new System.Windows.Forms.NumericUpDown();
            this.ptbQrCode = new System.Windows.Forms.PictureBox();
            this.btnExecutarPix = new System.Windows.Forms.Button();
            this.tbpAdministracao = new System.Windows.Forms.TabPage();
            this.tlpAdministracao = new System.Windows.Forms.TableLayoutPanel();
            this.lblTipoOperacaoAdm = new System.Windows.Forms.Label();
            this.cboTipoOperacaoAdm = new System.Windows.Forms.ComboBox();
            this.grpTransacaoOriginal = new System.Windows.Forms.GroupBox();
            this.tlpTransacaoOriginal = new System.Windows.Forms.TableLayoutPanel();
            this.lblDataTransacao = new System.Windows.Forms.Label();
            this.dtpDataTransacao = new System.Windows.Forms.DateTimePicker();
            this.lblNsuTransacao = new System.Windows.Forms.Label();
            this.txtNsuTransacao = new System.Windows.Forms.TextBox();
            this.lblValorTransacao = new System.Windows.Forms.Label();
            this.nudValorTransacao = new System.Windows.Forms.NumericUpDown();
            this.lblDicaAdm = new System.Windows.Forms.Label();
            this.btnExecutarAdm = new System.Windows.Forms.Button();
            this.tbpConfiguracao = new System.Windows.Forms.TabPage();
            this.tlpConfiguracao = new System.Windows.Forms.TableLayoutPanel();
            this.lblCaminhoLib = new System.Windows.Forms.Label();
            this.txtCaminhoLib = new System.Windows.Forms.TextBox();
            this.btnProcurarLib = new System.Windows.Forms.Button();
            this.lblModeloLib = new System.Windows.Forms.Label();
            this.cboModeloLib = new System.Windows.Forms.ComboBox();
            this.lblIpClientTCP = new System.Windows.Forms.Label();
            this.txtIpClientTCP = new System.Windows.Forms.TextBox();
            this.lblPortaClientTCP = new System.Windows.Forms.Label();
            this.nudPortaClientTCP = new System.Windows.Forms.NumericUpDown();
            this.lblTextoPinpad = new System.Windows.Forms.Label();
            this.txtTextoPinpad = new System.Windows.Forms.TextBox();
            this.lblVersaoAC = new System.Windows.Forms.Label();
            this.txtVersaoAC = new System.Windows.Forms.TextBox();
            this.lblNomeEstabelecimento = new System.Windows.Forms.Label();
            this.txtNomeEstabelecimento = new System.Windows.Forms.TextBox();
            this.lblLoja = new System.Windows.Forms.Label();
            this.txtLoja = new System.Windows.Forms.TextBox();
            this.lblIdentificadorPontoCaptura = new System.Windows.Forms.Label();
            this.txtIdentificadorPontoCaptura = new System.Windows.Forms.TextBox();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.nudTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblUsuarioAdm = new System.Windows.Forms.Label();
            this.txtUsuarioAdm = new System.Windows.Forms.TextBox();
            this.lblSenhaAdm = new System.Windows.Forms.Label();
            this.txtSenhaAdm = new System.Windows.Forms.TextBox();
            this.flpConfiguracaoBotoes = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSalvarConfiguracao = new System.Windows.Forms.Button();
            this.btnTestarConfiguracao = new System.Windows.Forms.Button();
            this.pnlCancelar = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.tlpRetornos = new System.Windows.Forms.TableLayoutPanel();
            this.pnlMensagem = new System.Windows.Forms.Panel();
            this.lblMensagemOperador = new System.Windows.Forms.Label();
            this.lblMensagemTitulo = new System.Windows.Forms.Label();
            this.tbcRetornos = new System.Windows.Forms.TabControl();
            this.tbpLinhaTempo = new System.Windows.Forms.TabPage();
            this.lsvLinhaTempo = new System.Windows.Forms.ListView();
            this.colHora = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTipo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDescricao = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.flpLinhaTempoBotoes = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLimparLinhaTempo = new System.Windows.Forms.Button();
            this.tbpTransacao = new System.Windows.Forms.TabPage();
            this.lsvTransacao = new System.Windows.Forms.ListView();
            this.colCampo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colValor = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tbpComprovantes = new System.Windows.Forms.TabPage();
            this.tlpComprovantes = new System.Windows.Forms.TableLayoutPanel();
            this.grpComprovanteLoja = new System.Windows.Forms.GroupBox();
            this.txtComprovanteLoja = new System.Windows.Forms.TextBox();
            this.grpComprovanteCliente = new System.Windows.Forms.GroupBox();
            this.txtComprovanteCliente = new System.Windows.Forms.TextBox();
            this.sttStatus = new System.Windows.Forms.StatusStrip();
            this.lblStatusEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusDll = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.splPrincipal)).BeginInit();
            this.splPrincipal.Panel1.SuspendLayout();
            this.splPrincipal.Panel2.SuspendLayout();
            this.splPrincipal.SuspendLayout();
            this.tbcOperacoes.SuspendLayout();
            this.tbpPagamento.SuspendLayout();
            this.tlpPagamento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudValor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParcelas)).BeginInit();
            this.tbpPix.SuspendLayout();
            this.tlpPix.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudValorPix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbQrCode)).BeginInit();
            this.tbpAdministracao.SuspendLayout();
            this.tlpAdministracao.SuspendLayout();
            this.grpTransacaoOriginal.SuspendLayout();
            this.tlpTransacaoOriginal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudValorTransacao)).BeginInit();
            this.tbpConfiguracao.SuspendLayout();
            this.tlpConfiguracao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPortaClientTCP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimeout)).BeginInit();
            this.flpConfiguracaoBotoes.SuspendLayout();
            this.pnlCancelar.SuspendLayout();
            this.tlpRetornos.SuspendLayout();
            this.pnlMensagem.SuspendLayout();
            this.tbcRetornos.SuspendLayout();
            this.tbpLinhaTempo.SuspendLayout();
            this.flpLinhaTempoBotoes.SuspendLayout();
            this.tbpTransacao.SuspendLayout();
            this.tbpComprovantes.SuspendLayout();
            this.tlpComprovantes.SuspendLayout();
            this.grpComprovanteLoja.SuspendLayout();
            this.grpComprovanteCliente.SuspendLayout();
            this.sttStatus.SuspendLayout();
            this.SuspendLayout();
            //
            // splPrincipal
            //
            this.splPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splPrincipal.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splPrincipal.Location = new System.Drawing.Point(0, 0);
            this.splPrincipal.Name = "splPrincipal";
            //
            // splPrincipal.Panel1
            //
            this.splPrincipal.Panel1.Controls.Add(this.tbcOperacoes);
            this.splPrincipal.Panel1.Controls.Add(this.pnlCancelar);
            this.splPrincipal.Panel1.Padding = new System.Windows.Forms.Padding(10, 10, 4, 10);
            //
            // splPrincipal.Panel2
            //
            this.splPrincipal.Panel2.Controls.Add(this.tlpRetornos);
            this.splPrincipal.Panel2.Padding = new System.Windows.Forms.Padding(4, 10, 10, 10);
            this.splPrincipal.Size = new System.Drawing.Size(1084, 659);
            this.splPrincipal.SplitterDistance = 400;
            this.splPrincipal.Panel1MinSize = 360;
            this.splPrincipal.Panel2MinSize = 480;
            this.splPrincipal.SplitterWidth = 6;
            this.splPrincipal.TabIndex = 0;
            //
            // tbcOperacoes
            //
            this.tbcOperacoes.Controls.Add(this.tbpPagamento);
            this.tbcOperacoes.Controls.Add(this.tbpPix);
            this.tbcOperacoes.Controls.Add(this.tbpAdministracao);
            this.tbcOperacoes.Controls.Add(this.tbpConfiguracao);
            this.tbcOperacoes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcOperacoes.Location = new System.Drawing.Point(10, 10);
            this.tbcOperacoes.Name = "tbcOperacoes";
            this.tbcOperacoes.Padding = new System.Drawing.Point(12, 5);
            this.tbcOperacoes.SelectedIndex = 0;
            this.tbcOperacoes.Size = new System.Drawing.Size(386, 587);
            this.tbcOperacoes.TabIndex = 0;
            //
            // tbpPagamento
            //
            this.tbpPagamento.Controls.Add(this.tlpPagamento);
            this.tbpPagamento.Location = new System.Drawing.Point(4, 28);
            this.tbpPagamento.Name = "tbpPagamento";
            this.tbpPagamento.Padding = new System.Windows.Forms.Padding(12);
            this.tbpPagamento.Size = new System.Drawing.Size(378, 555);
            this.tbpPagamento.TabIndex = 0;
            this.tbpPagamento.Text = "Pagamento";
            this.tbpPagamento.UseVisualStyleBackColor = true;
            //
            // tlpPagamento
            //
            this.tlpPagamento.ColumnCount = 2;
            this.tlpPagamento.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpPagamento.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPagamento.Controls.Add(this.lblTipoOperacao, 0, 0);
            this.tlpPagamento.Controls.Add(this.cboTipoOperacao, 1, 0);
            this.tlpPagamento.Controls.Add(this.lblValor, 0, 1);
            this.tlpPagamento.Controls.Add(this.nudValor, 1, 1);
            this.tlpPagamento.Controls.Add(this.lblParcelas, 0, 2);
            this.tlpPagamento.Controls.Add(this.nudParcelas, 1, 2);
            this.tlpPagamento.Controls.Add(this.btnExecutarPagamento, 0, 4);
            this.tlpPagamento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPagamento.Location = new System.Drawing.Point(12, 12);
            this.tlpPagamento.Name = "tlpPagamento";
            this.tlpPagamento.RowCount = 5;
            this.tlpPagamento.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpPagamento.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpPagamento.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpPagamento.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPagamento.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPagamento.Size = new System.Drawing.Size(354, 531);
            this.tlpPagamento.TabIndex = 0;
            //
            // lblTipoOperacao
            //
            this.lblTipoOperacao.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTipoOperacao.AutoSize = true;
            this.lblTipoOperacao.Location = new System.Drawing.Point(3, 10);
            this.lblTipoOperacao.Name = "lblTipoOperacao";
            this.lblTipoOperacao.Size = new System.Drawing.Size(30, 15);
            this.lblTipoOperacao.TabIndex = 0;
            this.lblTipoOperacao.Text = "Tipo";
            //
            // cboTipoOperacao
            //
            this.cboTipoOperacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTipoOperacao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoOperacao.FormattingEnabled = true;
            this.cboTipoOperacao.Location = new System.Drawing.Point(113, 6);
            this.cboTipoOperacao.Name = "cboTipoOperacao";
            this.cboTipoOperacao.Size = new System.Drawing.Size(238, 23);
            this.cboTipoOperacao.TabIndex = 1;
            //
            // lblValor
            //
            this.lblValor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblValor.AutoSize = true;
            this.lblValor.Location = new System.Drawing.Point(3, 46);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(55, 15);
            this.lblValor.TabIndex = 2;
            this.lblValor.Text = "Valor (R$)";
            //
            // nudValor
            //
            this.nudValor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudValor.DecimalPlaces = 2;
            this.nudValor.Location = new System.Drawing.Point(113, 42);
            this.nudValor.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            131072});
            this.nudValor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudValor.Name = "nudValor";
            this.nudValor.Size = new System.Drawing.Size(238, 23);
            this.nudValor.TabIndex = 3;
            this.nudValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudValor.ThousandsSeparator = true;
            this.nudValor.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            //
            // lblParcelas
            //
            this.lblParcelas.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblParcelas.AutoSize = true;
            this.lblParcelas.Location = new System.Drawing.Point(3, 82);
            this.lblParcelas.Name = "lblParcelas";
            this.lblParcelas.Size = new System.Drawing.Size(50, 15);
            this.lblParcelas.TabIndex = 4;
            this.lblParcelas.Text = "Parcelas";
            //
            // nudParcelas
            //
            this.nudParcelas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudParcelas.Location = new System.Drawing.Point(113, 78);
            this.nudParcelas.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.nudParcelas.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudParcelas.Name = "nudParcelas";
            this.nudParcelas.Size = new System.Drawing.Size(238, 23);
            this.nudParcelas.TabIndex = 5;
            this.nudParcelas.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudParcelas.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btnExecutarPagamento
            //
            this.btnExecutarPagamento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.tlpPagamento.SetColumnSpan(this.btnExecutarPagamento, 2);
            this.btnExecutarPagamento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExecutarPagamento.FlatAppearance.BorderSize = 0;
            this.btnExecutarPagamento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExecutarPagamento.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExecutarPagamento.ForeColor = System.Drawing.Color.White;
            this.btnExecutarPagamento.Location = new System.Drawing.Point(3, 486);
            this.btnExecutarPagamento.Name = "btnExecutarPagamento";
            this.btnExecutarPagamento.Size = new System.Drawing.Size(348, 42);
            this.btnExecutarPagamento.TabIndex = 6;
            this.btnExecutarPagamento.Text = "Realizar pagamento";
            this.btnExecutarPagamento.UseVisualStyleBackColor = false;
            this.btnExecutarPagamento.Click += new System.EventHandler(this.btnExecutarPagamento_Click);
            //
            // tbpPix
            //
            this.tbpPix.Controls.Add(this.tlpPix);
            this.tbpPix.Location = new System.Drawing.Point(4, 28);
            this.tbpPix.Name = "tbpPix";
            this.tbpPix.Padding = new System.Windows.Forms.Padding(12);
            this.tbpPix.Size = new System.Drawing.Size(378, 555);
            this.tbpPix.TabIndex = 1;
            this.tbpPix.Text = "PIX";
            this.tbpPix.UseVisualStyleBackColor = true;
            //
            // tlpPix
            //
            this.tlpPix.ColumnCount = 2;
            this.tlpPix.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpPix.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPix.Controls.Add(this.lblValorPix, 0, 0);
            this.tlpPix.Controls.Add(this.nudValorPix, 1, 0);
            this.tlpPix.Controls.Add(this.ptbQrCode, 0, 1);
            this.tlpPix.Controls.Add(this.btnExecutarPix, 0, 2);
            this.tlpPix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPix.Location = new System.Drawing.Point(12, 12);
            this.tlpPix.Name = "tlpPix";
            this.tlpPix.RowCount = 3;
            this.tlpPix.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpPix.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPix.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPix.Size = new System.Drawing.Size(354, 531);
            this.tlpPix.TabIndex = 0;
            //
            // lblValorPix
            //
            this.lblValorPix.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblValorPix.AutoSize = true;
            this.lblValorPix.Location = new System.Drawing.Point(3, 10);
            this.lblValorPix.Name = "lblValorPix";
            this.lblValorPix.Size = new System.Drawing.Size(55, 15);
            this.lblValorPix.TabIndex = 0;
            this.lblValorPix.Text = "Valor (R$)";
            //
            // nudValorPix
            //
            this.nudValorPix.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudValorPix.DecimalPlaces = 2;
            this.nudValorPix.Location = new System.Drawing.Point(113, 6);
            this.nudValorPix.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            131072});
            this.nudValorPix.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudValorPix.Name = "nudValorPix";
            this.nudValorPix.Size = new System.Drawing.Size(238, 23);
            this.nudValorPix.TabIndex = 1;
            this.nudValorPix.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudValorPix.ThousandsSeparator = true;
            this.nudValorPix.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            //
            // ptbQrCode
            //
            this.ptbQrCode.BackColor = System.Drawing.Color.White;
            this.ptbQrCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpPix.SetColumnSpan(this.ptbQrCode, 2);
            this.ptbQrCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ptbQrCode.Location = new System.Drawing.Point(3, 45);
            this.ptbQrCode.Margin = new System.Windows.Forms.Padding(3, 9, 3, 9);
            this.ptbQrCode.Name = "ptbQrCode";
            this.ptbQrCode.Size = new System.Drawing.Size(348, 429);
            this.ptbQrCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ptbQrCode.TabIndex = 2;
            this.ptbQrCode.TabStop = false;
            //
            // btnExecutarPix
            //
            this.btnExecutarPix.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.tlpPix.SetColumnSpan(this.btnExecutarPix, 2);
            this.btnExecutarPix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExecutarPix.FlatAppearance.BorderSize = 0;
            this.btnExecutarPix.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExecutarPix.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExecutarPix.ForeColor = System.Drawing.Color.White;
            this.btnExecutarPix.Location = new System.Drawing.Point(3, 486);
            this.btnExecutarPix.Name = "btnExecutarPix";
            this.btnExecutarPix.Size = new System.Drawing.Size(348, 42);
            this.btnExecutarPix.TabIndex = 3;
            this.btnExecutarPix.Text = "Gerar cobrança PIX";
            this.btnExecutarPix.UseVisualStyleBackColor = false;
            this.btnExecutarPix.Click += new System.EventHandler(this.btnExecutarPix_Click);
            //
            // tbpAdministracao
            //
            this.tbpAdministracao.Controls.Add(this.tlpAdministracao);
            this.tbpAdministracao.Location = new System.Drawing.Point(4, 28);
            this.tbpAdministracao.Name = "tbpAdministracao";
            this.tbpAdministracao.Padding = new System.Windows.Forms.Padding(12);
            this.tbpAdministracao.Size = new System.Drawing.Size(378, 555);
            this.tbpAdministracao.TabIndex = 2;
            this.tbpAdministracao.Text = "Administração";
            this.tbpAdministracao.UseVisualStyleBackColor = true;
            //
            // tlpAdministracao
            //
            this.tlpAdministracao.ColumnCount = 2;
            this.tlpAdministracao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpAdministracao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAdministracao.Controls.Add(this.lblTipoOperacaoAdm, 0, 0);
            this.tlpAdministracao.Controls.Add(this.cboTipoOperacaoAdm, 1, 0);
            this.tlpAdministracao.Controls.Add(this.grpTransacaoOriginal, 0, 1);
            this.tlpAdministracao.Controls.Add(this.lblDicaAdm, 0, 2);
            this.tlpAdministracao.Controls.Add(this.btnExecutarAdm, 0, 3);
            this.tlpAdministracao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAdministracao.Location = new System.Drawing.Point(12, 12);
            this.tlpAdministracao.Name = "tlpAdministracao";
            this.tlpAdministracao.RowCount = 4;
            this.tlpAdministracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpAdministracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 142F));
            this.tlpAdministracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAdministracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpAdministracao.Size = new System.Drawing.Size(354, 531);
            this.tlpAdministracao.TabIndex = 0;
            //
            // lblTipoOperacaoAdm
            //
            this.lblTipoOperacaoAdm.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTipoOperacaoAdm.AutoSize = true;
            this.lblTipoOperacaoAdm.Location = new System.Drawing.Point(3, 10);
            this.lblTipoOperacaoAdm.Name = "lblTipoOperacaoAdm";
            this.lblTipoOperacaoAdm.Size = new System.Drawing.Size(55, 15);
            this.lblTipoOperacaoAdm.TabIndex = 0;
            this.lblTipoOperacaoAdm.Text = "Operação";
            //
            // cboTipoOperacaoAdm
            //
            this.cboTipoOperacaoAdm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTipoOperacaoAdm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoOperacaoAdm.FormattingEnabled = true;
            this.cboTipoOperacaoAdm.Location = new System.Drawing.Point(113, 6);
            this.cboTipoOperacaoAdm.Name = "cboTipoOperacaoAdm";
            this.cboTipoOperacaoAdm.Size = new System.Drawing.Size(238, 23);
            this.cboTipoOperacaoAdm.TabIndex = 1;
            //
            // grpTransacaoOriginal
            //
            this.tlpAdministracao.SetColumnSpan(this.grpTransacaoOriginal, 2);
            this.grpTransacaoOriginal.Controls.Add(this.tlpTransacaoOriginal);
            this.grpTransacaoOriginal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTransacaoOriginal.Location = new System.Drawing.Point(3, 39);
            this.grpTransacaoOriginal.Name = "grpTransacaoOriginal";
            this.grpTransacaoOriginal.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.grpTransacaoOriginal.Size = new System.Drawing.Size(348, 136);
            this.grpTransacaoOriginal.TabIndex = 2;
            this.grpTransacaoOriginal.TabStop = false;
            this.grpTransacaoOriginal.Text = "Dados da transação original (opcionais)";
            //
            // tlpTransacaoOriginal
            //
            this.tlpTransacaoOriginal.ColumnCount = 2;
            this.tlpTransacaoOriginal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpTransacaoOriginal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTransacaoOriginal.Controls.Add(this.lblDataTransacao, 0, 0);
            this.tlpTransacaoOriginal.Controls.Add(this.dtpDataTransacao, 1, 0);
            this.tlpTransacaoOriginal.Controls.Add(this.lblNsuTransacao, 0, 1);
            this.tlpTransacaoOriginal.Controls.Add(this.txtNsuTransacao, 1, 1);
            this.tlpTransacaoOriginal.Controls.Add(this.lblValorTransacao, 0, 2);
            this.tlpTransacaoOriginal.Controls.Add(this.nudValorTransacao, 1, 2);
            this.tlpTransacaoOriginal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTransacaoOriginal.Location = new System.Drawing.Point(8, 22);
            this.tlpTransacaoOriginal.Name = "tlpTransacaoOriginal";
            this.tlpTransacaoOriginal.RowCount = 3;
            this.tlpTransacaoOriginal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpTransacaoOriginal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpTransacaoOriginal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpTransacaoOriginal.Size = new System.Drawing.Size(332, 108);
            this.tlpTransacaoOriginal.TabIndex = 0;
            //
            // lblDataTransacao
            //
            this.lblDataTransacao.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDataTransacao.AutoSize = true;
            this.lblDataTransacao.Location = new System.Drawing.Point(3, 9);
            this.lblDataTransacao.Name = "lblDataTransacao";
            this.lblDataTransacao.Size = new System.Drawing.Size(31, 15);
            this.lblDataTransacao.TabIndex = 0;
            this.lblDataTransacao.Text = "Data";
            //
            // dtpDataTransacao
            //
            this.dtpDataTransacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpDataTransacao.Checked = false;
            this.dtpDataTransacao.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataTransacao.Location = new System.Drawing.Point(99, 5);
            this.dtpDataTransacao.Name = "dtpDataTransacao";
            this.dtpDataTransacao.ShowCheckBox = true;
            this.dtpDataTransacao.Size = new System.Drawing.Size(230, 23);
            this.dtpDataTransacao.TabIndex = 1;
            //
            // lblNsuTransacao
            //
            this.lblNsuTransacao.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNsuTransacao.AutoSize = true;
            this.lblNsuTransacao.Location = new System.Drawing.Point(3, 43);
            this.lblNsuTransacao.Name = "lblNsuTransacao";
            this.lblNsuTransacao.Size = new System.Drawing.Size(30, 15);
            this.lblNsuTransacao.TabIndex = 2;
            this.lblNsuTransacao.Text = "NSU";
            //
            // txtNsuTransacao
            //
            this.txtNsuTransacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNsuTransacao.Location = new System.Drawing.Point(99, 39);
            this.txtNsuTransacao.Name = "txtNsuTransacao";
            this.txtNsuTransacao.Size = new System.Drawing.Size(230, 23);
            this.txtNsuTransacao.TabIndex = 3;
            //
            // lblValorTransacao
            //
            this.lblValorTransacao.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblValorTransacao.AutoSize = true;
            this.lblValorTransacao.Location = new System.Drawing.Point(3, 77);
            this.lblValorTransacao.Name = "lblValorTransacao";
            this.lblValorTransacao.Size = new System.Drawing.Size(55, 15);
            this.lblValorTransacao.TabIndex = 4;
            this.lblValorTransacao.Text = "Valor (R$)";
            //
            // nudValorTransacao
            //
            this.nudValorTransacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudValorTransacao.DecimalPlaces = 2;
            this.nudValorTransacao.Location = new System.Drawing.Point(99, 73);
            this.nudValorTransacao.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            131072});
            this.nudValorTransacao.Name = "nudValorTransacao";
            this.nudValorTransacao.Size = new System.Drawing.Size(230, 23);
            this.nudValorTransacao.TabIndex = 5;
            this.nudValorTransacao.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudValorTransacao.ThousandsSeparator = true;
            //
            // lblDicaAdm
            //
            this.tlpAdministracao.SetColumnSpan(this.lblDicaAdm, 2);
            this.lblDicaAdm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDicaAdm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.lblDicaAdm.Location = new System.Drawing.Point(3, 184);
            this.lblDicaAdm.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.lblDicaAdm.Name = "lblDicaAdm";
            this.lblDicaAdm.Size = new System.Drawing.Size(348, 299);
            this.lblDicaAdm.TabIndex = 3;
            this.lblDicaAdm.Text = "Deixe a data desmarcada, o NSU vazio e o valor zerado para que o TEF pergunte esses dados durante a operação.\r\n\r\nUsuário e senha do ADM ficam na aba Configuração.";
            //
            // btnExecutarAdm
            //
            this.btnExecutarAdm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.tlpAdministracao.SetColumnSpan(this.btnExecutarAdm, 2);
            this.btnExecutarAdm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExecutarAdm.FlatAppearance.BorderSize = 0;
            this.btnExecutarAdm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExecutarAdm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExecutarAdm.ForeColor = System.Drawing.Color.White;
            this.btnExecutarAdm.Location = new System.Drawing.Point(3, 486);
            this.btnExecutarAdm.Name = "btnExecutarAdm";
            this.btnExecutarAdm.Size = new System.Drawing.Size(348, 42);
            this.btnExecutarAdm.TabIndex = 4;
            this.btnExecutarAdm.Text = "Executar administração";
            this.btnExecutarAdm.UseVisualStyleBackColor = false;
            this.btnExecutarAdm.Click += new System.EventHandler(this.btnExecutarAdm_Click);
            //
            // tbpConfiguracao
            //
            this.tbpConfiguracao.Controls.Add(this.tlpConfiguracao);
            this.tbpConfiguracao.Location = new System.Drawing.Point(4, 28);
            this.tbpConfiguracao.Name = "tbpConfiguracao";
            this.tbpConfiguracao.Padding = new System.Windows.Forms.Padding(12);
            this.tbpConfiguracao.Size = new System.Drawing.Size(378, 555);
            this.tbpConfiguracao.TabIndex = 3;
            this.tbpConfiguracao.Text = "Configuração";
            this.tbpConfiguracao.UseVisualStyleBackColor = true;
            //
            // tlpConfiguracao
            //
            this.tlpConfiguracao.AutoScroll = true;
            this.tlpConfiguracao.ColumnCount = 3;
            this.tlpConfiguracao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpConfiguracao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConfiguracao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpConfiguracao.Controls.Add(this.lblCaminhoLib, 0, 0);
            this.tlpConfiguracao.Controls.Add(this.txtCaminhoLib, 1, 0);
            this.tlpConfiguracao.Controls.Add(this.btnProcurarLib, 2, 0);
            this.tlpConfiguracao.Controls.Add(this.lblModeloLib, 0, 1);
            this.tlpConfiguracao.Controls.Add(this.cboModeloLib, 1, 1);
            this.tlpConfiguracao.Controls.Add(this.lblIpClientTCP, 0, 2);
            this.tlpConfiguracao.Controls.Add(this.txtIpClientTCP, 1, 2);
            this.tlpConfiguracao.Controls.Add(this.lblPortaClientTCP, 0, 3);
            this.tlpConfiguracao.Controls.Add(this.nudPortaClientTCP, 1, 3);
            this.tlpConfiguracao.Controls.Add(this.lblTextoPinpad, 0, 4);
            this.tlpConfiguracao.Controls.Add(this.txtTextoPinpad, 1, 4);
            this.tlpConfiguracao.Controls.Add(this.lblVersaoAC, 0, 5);
            this.tlpConfiguracao.Controls.Add(this.txtVersaoAC, 1, 5);
            this.tlpConfiguracao.Controls.Add(this.lblNomeEstabelecimento, 0, 6);
            this.tlpConfiguracao.Controls.Add(this.txtNomeEstabelecimento, 1, 6);
            this.tlpConfiguracao.Controls.Add(this.lblLoja, 0, 7);
            this.tlpConfiguracao.Controls.Add(this.txtLoja, 1, 7);
            this.tlpConfiguracao.Controls.Add(this.lblIdentificadorPontoCaptura, 0, 8);
            this.tlpConfiguracao.Controls.Add(this.txtIdentificadorPontoCaptura, 1, 8);
            this.tlpConfiguracao.Controls.Add(this.lblTimeout, 0, 9);
            this.tlpConfiguracao.Controls.Add(this.nudTimeout, 1, 9);
            this.tlpConfiguracao.Controls.Add(this.lblUsuarioAdm, 0, 10);
            this.tlpConfiguracao.Controls.Add(this.txtUsuarioAdm, 1, 10);
            this.tlpConfiguracao.Controls.Add(this.lblSenhaAdm, 0, 11);
            this.tlpConfiguracao.Controls.Add(this.txtSenhaAdm, 1, 11);
            this.tlpConfiguracao.Controls.Add(this.flpConfiguracaoBotoes, 0, 13);
            this.tlpConfiguracao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpConfiguracao.Location = new System.Drawing.Point(12, 12);
            this.tlpConfiguracao.Name = "tlpConfiguracao";
            this.tlpConfiguracao.RowCount = 14;
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConfiguracao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpConfiguracao.Size = new System.Drawing.Size(354, 531);
            this.tlpConfiguracao.TabIndex = 0;
            //
            // lblCaminhoLib
            //
            this.lblCaminhoLib.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCaminhoLib.AutoSize = true;
            this.lblCaminhoLib.Location = new System.Drawing.Point(3, 8);
            this.lblCaminhoLib.Name = "lblCaminhoLib";
            this.lblCaminhoLib.Size = new System.Drawing.Size(85, 15);
            this.lblCaminhoLib.TabIndex = 0;
            this.lblCaminhoLib.Text = "DLL do TEF";
            //
            // txtCaminhoLib
            //
            this.txtCaminhoLib.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCaminhoLib.Location = new System.Drawing.Point(121, 4);
            this.txtCaminhoLib.Name = "txtCaminhoLib";
            this.txtCaminhoLib.Size = new System.Drawing.Size(194, 23);
            this.txtCaminhoLib.TabIndex = 1;
            this.txtCaminhoLib.TextChanged += new System.EventHandler(this.txtCaminhoLib_TextChanged);
            //
            // btnProcurarLib
            //
            this.btnProcurarLib.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProcurarLib.Location = new System.Drawing.Point(321, 3);
            this.btnProcurarLib.Name = "btnProcurarLib";
            this.btnProcurarLib.Size = new System.Drawing.Size(30, 25);
            this.btnProcurarLib.TabIndex = 2;
            this.btnProcurarLib.Text = "...";
            this.btnProcurarLib.UseVisualStyleBackColor = true;
            this.btnProcurarLib.Click += new System.EventHandler(this.btnProcurarLib_Click);
            //
            // lblModeloLib
            //
            this.lblModeloLib.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblModeloLib.AutoSize = true;
            this.lblModeloLib.Location = new System.Drawing.Point(3, 40);
            this.lblModeloLib.Name = "lblModeloLib";
            this.lblModeloLib.Size = new System.Drawing.Size(79, 15);
            this.lblModeloLib.TabIndex = 3;
            this.lblModeloLib.Text = "Modelo da lib";
            //
            // cboModeloLib
            //
            this.cboModeloLib.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.cboModeloLib, 2);
            this.cboModeloLib.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModeloLib.FormattingEnabled = true;
            this.cboModeloLib.Location = new System.Drawing.Point(121, 36);
            this.cboModeloLib.Name = "cboModeloLib";
            this.cboModeloLib.Size = new System.Drawing.Size(230, 23);
            this.cboModeloLib.TabIndex = 4;
            //
            // lblIpClientTCP
            //
            this.lblIpClientTCP.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIpClientTCP.AutoSize = true;
            this.lblIpClientTCP.Location = new System.Drawing.Point(3, 72);
            this.lblIpClientTCP.Name = "lblIpClientTCP";
            this.lblIpClientTCP.Size = new System.Drawing.Size(87, 15);
            this.lblIpClientTCP.TabIndex = 5;
            this.lblIpClientTCP.Text = "IP do ElginTef";
            //
            // txtIpClientTCP
            //
            this.txtIpClientTCP.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.txtIpClientTCP, 2);
            this.txtIpClientTCP.Location = new System.Drawing.Point(121, 68);
            this.txtIpClientTCP.Name = "txtIpClientTCP";
            this.txtIpClientTCP.Size = new System.Drawing.Size(230, 23);
            this.txtIpClientTCP.TabIndex = 6;
            //
            // lblPortaClientTCP
            //
            this.lblPortaClientTCP.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPortaClientTCP.AutoSize = true;
            this.lblPortaClientTCP.Location = new System.Drawing.Point(3, 104);
            this.lblPortaClientTCP.Name = "lblPortaClientTCP";
            this.lblPortaClientTCP.Size = new System.Drawing.Size(35, 15);
            this.lblPortaClientTCP.TabIndex = 7;
            this.lblPortaClientTCP.Text = "Porta";
            //
            // nudPortaClientTCP
            //
            this.nudPortaClientTCP.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.nudPortaClientTCP, 2);
            this.nudPortaClientTCP.Location = new System.Drawing.Point(121, 100);
            this.nudPortaClientTCP.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.nudPortaClientTCP.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPortaClientTCP.Name = "nudPortaClientTCP";
            this.nudPortaClientTCP.Size = new System.Drawing.Size(230, 23);
            this.nudPortaClientTCP.TabIndex = 8;
            this.nudPortaClientTCP.Value = new decimal(new int[] {
            60906,
            0,
            0,
            0});
            //
            // lblTextoPinpad
            //
            this.lblTextoPinpad.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTextoPinpad.AutoSize = true;
            this.lblTextoPinpad.Location = new System.Drawing.Point(3, 136);
            this.lblTextoPinpad.Name = "lblTextoPinpad";
            this.lblTextoPinpad.Size = new System.Drawing.Size(88, 15);
            this.lblTextoPinpad.TabIndex = 9;
            this.lblTextoPinpad.Text = "Texto do PINPad";
            //
            // txtTextoPinpad
            //
            this.txtTextoPinpad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.txtTextoPinpad, 2);
            this.txtTextoPinpad.Location = new System.Drawing.Point(121, 132);
            this.txtTextoPinpad.Name = "txtTextoPinpad";
            this.txtTextoPinpad.Size = new System.Drawing.Size(230, 23);
            this.txtTextoPinpad.TabIndex = 10;
            //
            // lblVersaoAC
            //
            this.lblVersaoAC.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblVersaoAC.AutoSize = true;
            this.lblVersaoAC.Location = new System.Drawing.Point(3, 168);
            this.lblVersaoAC.Name = "lblVersaoAC";
            this.lblVersaoAC.Size = new System.Drawing.Size(70, 15);
            this.lblVersaoAC.TabIndex = 11;
            this.lblVersaoAC.Text = "Versão da AC";
            //
            // txtVersaoAC
            //
            this.txtVersaoAC.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.txtVersaoAC, 2);
            this.txtVersaoAC.Location = new System.Drawing.Point(121, 164);
            this.txtVersaoAC.Name = "txtVersaoAC";
            this.txtVersaoAC.Size = new System.Drawing.Size(230, 23);
            this.txtVersaoAC.TabIndex = 12;
            //
            // lblNomeEstabelecimento
            //
            this.lblNomeEstabelecimento.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNomeEstabelecimento.AutoSize = true;
            this.lblNomeEstabelecimento.Location = new System.Drawing.Point(3, 200);
            this.lblNomeEstabelecimento.Name = "lblNomeEstabelecimento";
            this.lblNomeEstabelecimento.Size = new System.Drawing.Size(92, 15);
            this.lblNomeEstabelecimento.TabIndex = 13;
            this.lblNomeEstabelecimento.Text = "Estabelecimento";
            //
            // txtNomeEstabelecimento
            //
            this.txtNomeEstabelecimento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.txtNomeEstabelecimento, 2);
            this.txtNomeEstabelecimento.Location = new System.Drawing.Point(121, 196);
            this.txtNomeEstabelecimento.Name = "txtNomeEstabelecimento";
            this.txtNomeEstabelecimento.Size = new System.Drawing.Size(230, 23);
            this.txtNomeEstabelecimento.TabIndex = 14;
            //
            // lblLoja
            //
            this.lblLoja.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLoja.AutoSize = true;
            this.lblLoja.Location = new System.Drawing.Point(3, 232);
            this.lblLoja.Name = "lblLoja";
            this.lblLoja.Size = new System.Drawing.Size(29, 15);
            this.lblLoja.TabIndex = 15;
            this.lblLoja.Text = "Loja";
            //
            // txtLoja
            //
            this.txtLoja.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.txtLoja, 2);
            this.txtLoja.Location = new System.Drawing.Point(121, 228);
            this.txtLoja.Name = "txtLoja";
            this.txtLoja.Size = new System.Drawing.Size(230, 23);
            this.txtLoja.TabIndex = 16;
            //
            // lblIdentificadorPontoCaptura
            //
            this.lblIdentificadorPontoCaptura.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIdentificadorPontoCaptura.AutoSize = true;
            this.lblIdentificadorPontoCaptura.Location = new System.Drawing.Point(3, 264);
            this.lblIdentificadorPontoCaptura.Name = "lblIdentificadorPontoCaptura";
            this.lblIdentificadorPontoCaptura.Size = new System.Drawing.Size(98, 15);
            this.lblIdentificadorPontoCaptura.TabIndex = 17;
            this.lblIdentificadorPontoCaptura.Text = "Ponto de captura";
            //
            // txtIdentificadorPontoCaptura
            //
            this.txtIdentificadorPontoCaptura.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.txtIdentificadorPontoCaptura, 2);
            this.txtIdentificadorPontoCaptura.Location = new System.Drawing.Point(121, 260);
            this.txtIdentificadorPontoCaptura.Name = "txtIdentificadorPontoCaptura";
            this.txtIdentificadorPontoCaptura.Size = new System.Drawing.Size(230, 23);
            this.txtIdentificadorPontoCaptura.TabIndex = 18;
            //
            // lblTimeout
            //
            this.lblTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.Location = new System.Drawing.Point(3, 296);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Size = new System.Drawing.Size(97, 15);
            this.lblTimeout.TabIndex = 19;
            this.lblTimeout.Text = "Timeout PIX (s)";
            //
            // nudTimeout
            //
            this.nudTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.nudTimeout, 2);
            this.nudTimeout.Location = new System.Drawing.Point(121, 292);
            this.nudTimeout.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.nudTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTimeout.Name = "nudTimeout";
            this.nudTimeout.Size = new System.Drawing.Size(230, 23);
            this.nudTimeout.TabIndex = 20;
            this.nudTimeout.Value = new decimal(new int[] {
            240,
            0,
            0,
            0});
            //
            // lblUsuarioAdm
            //
            this.lblUsuarioAdm.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUsuarioAdm.AutoSize = true;
            this.lblUsuarioAdm.Location = new System.Drawing.Point(3, 328);
            this.lblUsuarioAdm.Name = "lblUsuarioAdm";
            this.lblUsuarioAdm.Size = new System.Drawing.Size(76, 15);
            this.lblUsuarioAdm.TabIndex = 21;
            this.lblUsuarioAdm.Text = "Usuário ADM";
            //
            // txtUsuarioAdm
            //
            this.txtUsuarioAdm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.txtUsuarioAdm, 2);
            this.txtUsuarioAdm.Location = new System.Drawing.Point(121, 324);
            this.txtUsuarioAdm.Name = "txtUsuarioAdm";
            this.txtUsuarioAdm.Size = new System.Drawing.Size(230, 23);
            this.txtUsuarioAdm.TabIndex = 22;
            //
            // lblSenhaAdm
            //
            this.lblSenhaAdm.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSenhaAdm.AutoSize = true;
            this.lblSenhaAdm.Location = new System.Drawing.Point(3, 360);
            this.lblSenhaAdm.Name = "lblSenhaAdm";
            this.lblSenhaAdm.Size = new System.Drawing.Size(67, 15);
            this.lblSenhaAdm.TabIndex = 23;
            this.lblSenhaAdm.Text = "Senha ADM";
            //
            // txtSenhaAdm
            //
            this.txtSenhaAdm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpConfiguracao.SetColumnSpan(this.txtSenhaAdm, 2);
            this.txtSenhaAdm.Location = new System.Drawing.Point(121, 356);
            this.txtSenhaAdm.Name = "txtSenhaAdm";
            this.txtSenhaAdm.Size = new System.Drawing.Size(230, 23);
            this.txtSenhaAdm.TabIndex = 24;
            this.txtSenhaAdm.UseSystemPasswordChar = true;
            //
            // flpConfiguracaoBotoes
            //
            this.tlpConfiguracao.SetColumnSpan(this.flpConfiguracaoBotoes, 3);
            this.flpConfiguracaoBotoes.Controls.Add(this.btnSalvarConfiguracao);
            this.flpConfiguracaoBotoes.Controls.Add(this.btnTestarConfiguracao);
            this.flpConfiguracaoBotoes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpConfiguracaoBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpConfiguracaoBotoes.Location = new System.Drawing.Point(0, 483);
            this.flpConfiguracaoBotoes.Margin = new System.Windows.Forms.Padding(0);
            this.flpConfiguracaoBotoes.Name = "flpConfiguracaoBotoes";
            this.flpConfiguracaoBotoes.Size = new System.Drawing.Size(354, 48);
            this.flpConfiguracaoBotoes.TabIndex = 25;
            //
            // btnSalvarConfiguracao
            //
            this.btnSalvarConfiguracao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.btnSalvarConfiguracao.FlatAppearance.BorderSize = 0;
            this.btnSalvarConfiguracao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvarConfiguracao.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSalvarConfiguracao.ForeColor = System.Drawing.Color.White;
            this.btnSalvarConfiguracao.Location = new System.Drawing.Point(254, 3);
            this.btnSalvarConfiguracao.Name = "btnSalvarConfiguracao";
            this.btnSalvarConfiguracao.Size = new System.Drawing.Size(97, 42);
            this.btnSalvarConfiguracao.TabIndex = 0;
            this.btnSalvarConfiguracao.Text = "Salvar";
            this.btnSalvarConfiguracao.UseVisualStyleBackColor = false;
            this.btnSalvarConfiguracao.Click += new System.EventHandler(this.btnSalvarConfiguracao_Click);
            //
            // btnTestarConfiguracao
            //
            this.btnTestarConfiguracao.Location = new System.Drawing.Point(74, 3);
            this.btnTestarConfiguracao.Name = "btnTestarConfiguracao";
            this.btnTestarConfiguracao.Size = new System.Drawing.Size(174, 42);
            this.btnTestarConfiguracao.TabIndex = 1;
            this.btnTestarConfiguracao.Text = "Testar / Configurar PDV";
            this.btnTestarConfiguracao.UseVisualStyleBackColor = true;
            this.btnTestarConfiguracao.Click += new System.EventHandler(this.btnTestarConfiguracao_Click);
            //
            // pnlCancelar
            //
            this.pnlCancelar.Controls.Add(this.btnCancelar);
            this.pnlCancelar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCancelar.Location = new System.Drawing.Point(10, 597);
            this.pnlCancelar.Name = "pnlCancelar";
            this.pnlCancelar.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlCancelar.Size = new System.Drawing.Size(386, 52);
            this.pnlCancelar.TabIndex = 1;
            //
            // btnCancelar
            //
            this.btnCancelar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancelar.Enabled = false;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnCancelar.Location = new System.Drawing.Point(0, 8);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(386, 44);
            this.btnCancelar.TabIndex = 0;
            this.btnCancelar.Text = "Cancelar operação";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            //
            // tlpRetornos
            //
            this.tlpRetornos.ColumnCount = 1;
            this.tlpRetornos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRetornos.Controls.Add(this.pnlMensagem, 0, 0);
            this.tlpRetornos.Controls.Add(this.tbcRetornos, 0, 1);
            this.tlpRetornos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRetornos.Location = new System.Drawing.Point(4, 10);
            this.tlpRetornos.Name = "tlpRetornos";
            this.tlpRetornos.RowCount = 2;
            this.tlpRetornos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tlpRetornos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRetornos.Size = new System.Drawing.Size(664, 639);
            this.tlpRetornos.TabIndex = 0;
            //
            // pnlMensagem
            //
            this.pnlMensagem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(33)))), ((int)(((byte)(52)))));
            this.pnlMensagem.Controls.Add(this.lblMensagemOperador);
            this.pnlMensagem.Controls.Add(this.lblMensagemTitulo);
            this.pnlMensagem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMensagem.Location = new System.Drawing.Point(0, 0);
            this.pnlMensagem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlMensagem.Name = "pnlMensagem";
            this.pnlMensagem.Padding = new System.Windows.Forms.Padding(18, 10, 18, 10);
            this.pnlMensagem.Size = new System.Drawing.Size(664, 96);
            this.pnlMensagem.TabIndex = 0;
            //
            // lblMensagemOperador
            //
            this.lblMensagemOperador.AutoEllipsis = true;
            this.lblMensagemOperador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMensagemOperador.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblMensagemOperador.ForeColor = System.Drawing.Color.White;
            this.lblMensagemOperador.Location = new System.Drawing.Point(18, 28);
            this.lblMensagemOperador.Name = "lblMensagemOperador";
            this.lblMensagemOperador.Size = new System.Drawing.Size(628, 58);
            this.lblMensagemOperador.TabIndex = 1;
            this.lblMensagemOperador.Text = "Livre";
            this.lblMensagemOperador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMensagemTitulo
            //
            this.lblMensagemTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMensagemTitulo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMensagemTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(210)))));
            this.lblMensagemTitulo.Location = new System.Drawing.Point(18, 10);
            this.lblMensagemTitulo.Name = "lblMensagemTitulo";
            this.lblMensagemTitulo.Size = new System.Drawing.Size(628, 18);
            this.lblMensagemTitulo.TabIndex = 0;
            this.lblMensagemTitulo.Text = "MENSAGEM AO OPERADOR";
            //
            // tbcRetornos
            //
            this.tbcRetornos.Controls.Add(this.tbpLinhaTempo);
            this.tbcRetornos.Controls.Add(this.tbpTransacao);
            this.tbcRetornos.Controls.Add(this.tbpComprovantes);
            this.tbcRetornos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcRetornos.Location = new System.Drawing.Point(0, 104);
            this.tbcRetornos.Margin = new System.Windows.Forms.Padding(0);
            this.tbcRetornos.Name = "tbcRetornos";
            this.tbcRetornos.Padding = new System.Drawing.Point(12, 5);
            this.tbcRetornos.SelectedIndex = 0;
            this.tbcRetornos.Size = new System.Drawing.Size(664, 535);
            this.tbcRetornos.TabIndex = 1;
            //
            // tbpLinhaTempo
            //
            this.tbpLinhaTempo.Controls.Add(this.lsvLinhaTempo);
            this.tbpLinhaTempo.Controls.Add(this.flpLinhaTempoBotoes);
            this.tbpLinhaTempo.Location = new System.Drawing.Point(4, 28);
            this.tbpLinhaTempo.Name = "tbpLinhaTempo";
            this.tbpLinhaTempo.Padding = new System.Windows.Forms.Padding(6);
            this.tbpLinhaTempo.Size = new System.Drawing.Size(656, 503);
            this.tbpLinhaTempo.TabIndex = 0;
            this.tbpLinhaTempo.Text = "Linha do tempo";
            this.tbpLinhaTempo.UseVisualStyleBackColor = true;
            //
            // lsvLinhaTempo
            //
            this.lsvLinhaTempo.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colHora,
            this.colTipo,
            this.colDescricao});
            this.lsvLinhaTempo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvLinhaTempo.FullRowSelect = true;
            this.lsvLinhaTempo.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lsvLinhaTempo.HideSelection = false;
            this.lsvLinhaTempo.Location = new System.Drawing.Point(6, 6);
            this.lsvLinhaTempo.Name = "lsvLinhaTempo";
            this.lsvLinhaTempo.ShowItemToolTips = true;
            this.lsvLinhaTempo.Size = new System.Drawing.Size(644, 451);
            this.lsvLinhaTempo.TabIndex = 0;
            this.lsvLinhaTempo.UseCompatibleStateImageBehavior = false;
            this.lsvLinhaTempo.View = System.Windows.Forms.View.Details;
            this.lsvLinhaTempo.Resize += new System.EventHandler(this.lsvRetorno_Resize);
            //
            // colHora
            //
            this.colHora.Text = "Hora";
            this.colHora.Width = 70;
            //
            // colTipo
            //
            this.colTipo.Text = "Tipo";
            this.colTipo.Width = 110;
            //
            // colDescricao
            //
            this.colDescricao.Text = "Descrição";
            this.colDescricao.Width = 440;
            //
            // flpLinhaTempoBotoes
            //
            this.flpLinhaTempoBotoes.Controls.Add(this.btnLimparLinhaTempo);
            this.flpLinhaTempoBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpLinhaTempoBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpLinhaTempoBotoes.Location = new System.Drawing.Point(6, 457);
            this.flpLinhaTempoBotoes.Name = "flpLinhaTempoBotoes";
            this.flpLinhaTempoBotoes.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flpLinhaTempoBotoes.Size = new System.Drawing.Size(644, 40);
            this.flpLinhaTempoBotoes.TabIndex = 1;
            //
            // btnLimparLinhaTempo
            //
            this.btnLimparLinhaTempo.Location = new System.Drawing.Point(544, 7);
            this.btnLimparLinhaTempo.Name = "btnLimparLinhaTempo";
            this.btnLimparLinhaTempo.Size = new System.Drawing.Size(97, 30);
            this.btnLimparLinhaTempo.TabIndex = 0;
            this.btnLimparLinhaTempo.Text = "Limpar";
            this.btnLimparLinhaTempo.UseVisualStyleBackColor = true;
            this.btnLimparLinhaTempo.Click += new System.EventHandler(this.btnLimparLinhaTempo_Click);
            //
            // tbpTransacao
            //
            this.tbpTransacao.Controls.Add(this.lsvTransacao);
            this.tbpTransacao.Location = new System.Drawing.Point(4, 28);
            this.tbpTransacao.Name = "tbpTransacao";
            this.tbpTransacao.Padding = new System.Windows.Forms.Padding(6);
            this.tbpTransacao.Size = new System.Drawing.Size(656, 503);
            this.tbpTransacao.TabIndex = 1;
            this.tbpTransacao.Text = "Transação";
            this.tbpTransacao.UseVisualStyleBackColor = true;
            //
            // lsvTransacao
            //
            this.lsvTransacao.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colCampo,
            this.colValor});
            this.lsvTransacao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvTransacao.FullRowSelect = true;
            this.lsvTransacao.GridLines = true;
            lvgResposta.Header = "Resposta da operação";
            lvgResposta.Name = "lvgResposta";
            lvgTef.Header = "Dados da transação (TEF)";
            lvgTef.Name = "lvgTef";
            this.lsvTransacao.Groups.AddRange(new System.Windows.Forms.ListViewGroup[] {
            lvgResposta,
            lvgTef});
            this.lsvTransacao.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lsvTransacao.HideSelection = false;
            this.lsvTransacao.Location = new System.Drawing.Point(6, 6);
            this.lsvTransacao.Name = "lsvTransacao";
            this.lsvTransacao.Size = new System.Drawing.Size(644, 491);
            this.lsvTransacao.TabIndex = 0;
            this.lsvTransacao.UseCompatibleStateImageBehavior = false;
            this.lsvTransacao.View = System.Windows.Forms.View.Details;
            this.lsvTransacao.Resize += new System.EventHandler(this.lsvRetorno_Resize);
            //
            // colCampo
            //
            this.colCampo.Text = "Campo";
            this.colCampo.Width = 210;
            //
            // colValor
            //
            this.colValor.Text = "Valor";
            this.colValor.Width = 410;
            //
            // tbpComprovantes
            //
            this.tbpComprovantes.Controls.Add(this.tlpComprovantes);
            this.tbpComprovantes.Location = new System.Drawing.Point(4, 28);
            this.tbpComprovantes.Name = "tbpComprovantes";
            this.tbpComprovantes.Padding = new System.Windows.Forms.Padding(6);
            this.tbpComprovantes.Size = new System.Drawing.Size(656, 503);
            this.tbpComprovantes.TabIndex = 2;
            this.tbpComprovantes.Text = "Comprovantes";
            this.tbpComprovantes.UseVisualStyleBackColor = true;
            //
            // tlpComprovantes
            //
            this.tlpComprovantes.ColumnCount = 2;
            this.tlpComprovantes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpComprovantes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpComprovantes.Controls.Add(this.grpComprovanteLoja, 0, 0);
            this.tlpComprovantes.Controls.Add(this.grpComprovanteCliente, 1, 0);
            this.tlpComprovantes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpComprovantes.Location = new System.Drawing.Point(6, 6);
            this.tlpComprovantes.Name = "tlpComprovantes";
            this.tlpComprovantes.RowCount = 1;
            this.tlpComprovantes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpComprovantes.Size = new System.Drawing.Size(644, 491);
            this.tlpComprovantes.TabIndex = 0;
            //
            // grpComprovanteLoja
            //
            this.grpComprovanteLoja.Controls.Add(this.txtComprovanteLoja);
            this.grpComprovanteLoja.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpComprovanteLoja.Location = new System.Drawing.Point(3, 3);
            this.grpComprovanteLoja.Name = "grpComprovanteLoja";
            this.grpComprovanteLoja.Padding = new System.Windows.Forms.Padding(8);
            this.grpComprovanteLoja.Size = new System.Drawing.Size(316, 485);
            this.grpComprovanteLoja.TabIndex = 0;
            this.grpComprovanteLoja.TabStop = false;
            this.grpComprovanteLoja.Text = "Via da loja";
            //
            // txtComprovanteLoja
            //
            this.txtComprovanteLoja.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(242)))));
            this.txtComprovanteLoja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComprovanteLoja.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtComprovanteLoja.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtComprovanteLoja.Location = new System.Drawing.Point(8, 24);
            this.txtComprovanteLoja.Multiline = true;
            this.txtComprovanteLoja.Name = "txtComprovanteLoja";
            this.txtComprovanteLoja.ReadOnly = true;
            this.txtComprovanteLoja.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtComprovanteLoja.Size = new System.Drawing.Size(300, 453);
            this.txtComprovanteLoja.TabIndex = 0;
            this.txtComprovanteLoja.WordWrap = false;
            //
            // grpComprovanteCliente
            //
            this.grpComprovanteCliente.Controls.Add(this.txtComprovanteCliente);
            this.grpComprovanteCliente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpComprovanteCliente.Location = new System.Drawing.Point(325, 3);
            this.grpComprovanteCliente.Name = "grpComprovanteCliente";
            this.grpComprovanteCliente.Padding = new System.Windows.Forms.Padding(8);
            this.grpComprovanteCliente.Size = new System.Drawing.Size(316, 485);
            this.grpComprovanteCliente.TabIndex = 1;
            this.grpComprovanteCliente.TabStop = false;
            this.grpComprovanteCliente.Text = "Via do cliente";
            //
            // txtComprovanteCliente
            //
            this.txtComprovanteCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(242)))));
            this.txtComprovanteCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComprovanteCliente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtComprovanteCliente.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtComprovanteCliente.Location = new System.Drawing.Point(8, 24);
            this.txtComprovanteCliente.Multiline = true;
            this.txtComprovanteCliente.Name = "txtComprovanteCliente";
            this.txtComprovanteCliente.ReadOnly = true;
            this.txtComprovanteCliente.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtComprovanteCliente.Size = new System.Drawing.Size(300, 453);
            this.txtComprovanteCliente.TabIndex = 0;
            this.txtComprovanteCliente.WordWrap = false;
            //
            // sttStatus
            //
            this.sttStatus.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusEstado,
            this.lblStatusDll});
            this.sttStatus.Location = new System.Drawing.Point(0, 659);
            this.sttStatus.Name = "sttStatus";
            this.sttStatus.Size = new System.Drawing.Size(1084, 22);
            this.sttStatus.TabIndex = 1;
            //
            // lblStatusEstado
            //
            this.lblStatusEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusEstado.Name = "lblStatusEstado";
            this.lblStatusEstado.Padding = new System.Windows.Forms.Padding(4, 0, 12, 0);
            this.lblStatusEstado.Size = new System.Drawing.Size(60, 17);
            this.lblStatusEstado.Text = "●  Livre";
            //
            // lblStatusDll
            //
            this.lblStatusDll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(98)))), ((int)(((byte)(110)))));
            this.lblStatusDll.Name = "lblStatusDll";
            this.lblStatusDll.Size = new System.Drawing.Size(1009, 17);
            this.lblStatusDll.Spring = true;
            this.lblStatusDll.Text = "DLL:";
            this.lblStatusDll.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // frmPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 681);
            this.Controls.Add(this.splPrincipal);
            this.Controls.Add(this.sttStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vip.ElginTEF - Teste e Demonstração - Contato: Leandro 17.99176-5035";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPrincipal_FormClosing);
            this.splPrincipal.Panel1.ResumeLayout(false);
            this.splPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splPrincipal)).EndInit();
            this.splPrincipal.ResumeLayout(false);
            this.tbcOperacoes.ResumeLayout(false);
            this.tbpPagamento.ResumeLayout(false);
            this.tlpPagamento.ResumeLayout(false);
            this.tlpPagamento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudValor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParcelas)).EndInit();
            this.tbpPix.ResumeLayout(false);
            this.tlpPix.ResumeLayout(false);
            this.tlpPix.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudValorPix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbQrCode)).EndInit();
            this.tbpAdministracao.ResumeLayout(false);
            this.tlpAdministracao.ResumeLayout(false);
            this.tlpAdministracao.PerformLayout();
            this.grpTransacaoOriginal.ResumeLayout(false);
            this.tlpTransacaoOriginal.ResumeLayout(false);
            this.tlpTransacaoOriginal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudValorTransacao)).EndInit();
            this.tbpConfiguracao.ResumeLayout(false);
            this.tlpConfiguracao.ResumeLayout(false);
            this.tlpConfiguracao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPortaClientTCP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimeout)).EndInit();
            this.flpConfiguracaoBotoes.ResumeLayout(false);
            this.pnlCancelar.ResumeLayout(false);
            this.tlpRetornos.ResumeLayout(false);
            this.pnlMensagem.ResumeLayout(false);
            this.tbcRetornos.ResumeLayout(false);
            this.tbpLinhaTempo.ResumeLayout(false);
            this.flpLinhaTempoBotoes.ResumeLayout(false);
            this.tbpTransacao.ResumeLayout(false);
            this.tbpComprovantes.ResumeLayout(false);
            this.tlpComprovantes.ResumeLayout(false);
            this.grpComprovanteLoja.ResumeLayout(false);
            this.grpComprovanteLoja.PerformLayout();
            this.grpComprovanteCliente.ResumeLayout(false);
            this.grpComprovanteCliente.PerformLayout();
            this.sttStatus.ResumeLayout(false);
            this.sttStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splPrincipal;
        private System.Windows.Forms.TabControl tbcOperacoes;
        private System.Windows.Forms.TabPage tbpPagamento;
        private System.Windows.Forms.TableLayoutPanel tlpPagamento;
        private System.Windows.Forms.Label lblTipoOperacao;
        private System.Windows.Forms.ComboBox cboTipoOperacao;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.NumericUpDown nudValor;
        private System.Windows.Forms.Label lblParcelas;
        private System.Windows.Forms.NumericUpDown nudParcelas;
        private System.Windows.Forms.Button btnExecutarPagamento;
        private System.Windows.Forms.TabPage tbpPix;
        private System.Windows.Forms.TableLayoutPanel tlpPix;
        private System.Windows.Forms.Label lblValorPix;
        private System.Windows.Forms.NumericUpDown nudValorPix;
        private System.Windows.Forms.PictureBox ptbQrCode;
        private System.Windows.Forms.Button btnExecutarPix;
        private System.Windows.Forms.TabPage tbpAdministracao;
        private System.Windows.Forms.TableLayoutPanel tlpAdministracao;
        private System.Windows.Forms.Label lblTipoOperacaoAdm;
        private System.Windows.Forms.ComboBox cboTipoOperacaoAdm;
        private System.Windows.Forms.GroupBox grpTransacaoOriginal;
        private System.Windows.Forms.TableLayoutPanel tlpTransacaoOriginal;
        private System.Windows.Forms.Label lblDataTransacao;
        private System.Windows.Forms.DateTimePicker dtpDataTransacao;
        private System.Windows.Forms.Label lblNsuTransacao;
        private System.Windows.Forms.TextBox txtNsuTransacao;
        private System.Windows.Forms.Label lblValorTransacao;
        private System.Windows.Forms.NumericUpDown nudValorTransacao;
        private System.Windows.Forms.Label lblDicaAdm;
        private System.Windows.Forms.Button btnExecutarAdm;
        private System.Windows.Forms.TabPage tbpConfiguracao;
        private System.Windows.Forms.TableLayoutPanel tlpConfiguracao;
        private System.Windows.Forms.Label lblCaminhoLib;
        private System.Windows.Forms.TextBox txtCaminhoLib;
        private System.Windows.Forms.Button btnProcurarLib;
        private System.Windows.Forms.Label lblModeloLib;
        private System.Windows.Forms.ComboBox cboModeloLib;
        private System.Windows.Forms.Label lblIpClientTCP;
        private System.Windows.Forms.TextBox txtIpClientTCP;
        private System.Windows.Forms.Label lblPortaClientTCP;
        private System.Windows.Forms.NumericUpDown nudPortaClientTCP;
        private System.Windows.Forms.Label lblTextoPinpad;
        private System.Windows.Forms.TextBox txtTextoPinpad;
        private System.Windows.Forms.Label lblVersaoAC;
        private System.Windows.Forms.TextBox txtVersaoAC;
        private System.Windows.Forms.Label lblNomeEstabelecimento;
        private System.Windows.Forms.TextBox txtNomeEstabelecimento;
        private System.Windows.Forms.Label lblLoja;
        private System.Windows.Forms.TextBox txtLoja;
        private System.Windows.Forms.Label lblIdentificadorPontoCaptura;
        private System.Windows.Forms.TextBox txtIdentificadorPontoCaptura;
        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown nudTimeout;
        private System.Windows.Forms.Label lblUsuarioAdm;
        private System.Windows.Forms.TextBox txtUsuarioAdm;
        private System.Windows.Forms.Label lblSenhaAdm;
        private System.Windows.Forms.TextBox txtSenhaAdm;
        private System.Windows.Forms.FlowLayoutPanel flpConfiguracaoBotoes;
        private System.Windows.Forms.Button btnSalvarConfiguracao;
        private System.Windows.Forms.Button btnTestarConfiguracao;
        private System.Windows.Forms.Panel pnlCancelar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.TableLayoutPanel tlpRetornos;
        private System.Windows.Forms.Panel pnlMensagem;
        private System.Windows.Forms.Label lblMensagemOperador;
        private System.Windows.Forms.Label lblMensagemTitulo;
        private System.Windows.Forms.TabControl tbcRetornos;
        private System.Windows.Forms.TabPage tbpLinhaTempo;
        private System.Windows.Forms.ListView lsvLinhaTempo;
        private System.Windows.Forms.ColumnHeader colHora;
        private System.Windows.Forms.ColumnHeader colTipo;
        private System.Windows.Forms.ColumnHeader colDescricao;
        private System.Windows.Forms.FlowLayoutPanel flpLinhaTempoBotoes;
        private System.Windows.Forms.Button btnLimparLinhaTempo;
        private System.Windows.Forms.TabPage tbpTransacao;
        private System.Windows.Forms.ListView lsvTransacao;
        private System.Windows.Forms.ColumnHeader colCampo;
        private System.Windows.Forms.ColumnHeader colValor;
        private System.Windows.Forms.TabPage tbpComprovantes;
        private System.Windows.Forms.TableLayoutPanel tlpComprovantes;
        private System.Windows.Forms.GroupBox grpComprovanteLoja;
        private System.Windows.Forms.TextBox txtComprovanteLoja;
        private System.Windows.Forms.GroupBox grpComprovanteCliente;
        private System.Windows.Forms.TextBox txtComprovanteCliente;
        private System.Windows.Forms.StatusStrip sttStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusEstado;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusDll;
    }
}
