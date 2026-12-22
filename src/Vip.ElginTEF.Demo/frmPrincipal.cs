using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vip.ElginTEF.Enums;
using Vip.ElginTEF.Events;
using Vip.ElginTEF.Request;
using Vip.ElginTEF.Response;

namespace Vip.ElginTEF.Demo
{
    public partial class frmPrincipal : Form
    {
        #region Propriedades

        /// <summary>
        ///     Serviço da operação em andamento (um por operação); nulo quando a tela está livre.
        /// </summary>
        private TefService _tefService;

        private static readonly Color CorLivre = Color.FromArgb(22, 128, 61);
        private static readonly Color CorOcupado = Color.FromArgb(180, 100, 0);
        private static readonly Color CorErro = Color.FromArgb(200, 30, 30);
        private static readonly Color CorBotaoPrincipal = Color.FromArgb(0, 99, 177);

        #endregion

        #region Construtores

        public frmPrincipal()
        {
            InitializeComponent();

            CarregarEnum(cboTipoOperacao, TipoOperacao.CartaoCredito);
            CarregarEnum(cboTipoOperacaoAdm, TipoOperacaoAdm.Cancelamento);
            CarregarEnum(cboModeloLib, ModeloLib.StdCall);

            ExibirConfiguracao(ConfiguracaoDemo.Carregar());
            AtualizarEstado(false);
        }

        #endregion

        #region Eventos - Operações

        private async void btnExecutarPagamento_Click(object sender, EventArgs e)
        {
            // valores lidos na thread da UI; o request é montado dentro do lambda, sob o try de ExecutarAsync
            var tipo = ObterEnum<TipoOperacao>(cboTipoOperacao);
            var valor = nudValor.Value;
            var parcelas = (int) nudParcelas.Value;

            await ExecutarAsync($"RealizarPagamento(Tipo: {cboTipoOperacao.Text}, Valor: {valor:N2}, Parcelas: {parcelas})", tef => tef.RealizarPagamento(new PagamentoRequest(tipo, valor, parcelas)));
        }

        private async void btnExecutarPix_Click(object sender, EventArgs e)
        {
            var valor = nudValorPix.Value;
            await ExecutarAsync($"RealizarPagamentoPIX(Valor: {valor:N2})", tef => tef.RealizarPagamentoPIX(valor));
        }

        private async void btnExecutarAdm_Click(object sender, EventArgs e)
        {
            var data = dtpDataTransacao.Checked ? dtpDataTransacao.Value.Date : (DateTime?) null;
            var valor = nudValorTransacao.Value > 0 ? nudValorTransacao.Value : (decimal?) null;
            var nsu = txtNsuTransacao.Text.TrimVip();
            var tipo = ObterEnum<TipoOperacaoAdm>(cboTipoOperacaoAdm);
            var usuario = txtUsuarioAdm.Text.TrimVip();
            var senha = txtSenhaAdm.Text;

            await ExecutarAsync($"RealizarAdm(Tipo: {cboTipoOperacaoAdm.Text}, Data: {data:dd/MM/yyyy}, NSU: {nsu}, Valor: {valor:N2})",
                tef => tef.RealizarAdm(new AdmRequest(tipo, usuario, senha, data, nsu, valor)));
        }

        private async void btnTestarConfiguracao_Click(object sender, EventArgs e)
        {
            await ExecutarAsync("ConfigurarDados() + ObterProdutoTEF()", tef =>
            {
                var response = tef.ConfigurarDados();
                Registrar("Resultado", $"ObterProdutoTEF() = {tef.ObterProdutoTEF()}");
                return response;
            });
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (_tefService == null) return;

            Registrar("Chamada", "CancelarOperacaoTEF()");
            _tefService.CancelarOperacaoTEF();
        }

        #endregion

        #region Eventos - Configuração

        private void btnProcurarLib_Click(object sender, EventArgs e)
        {
            using (var dialogo = new OpenFileDialog())
            {
                dialogo.Title = "Selecione a DLL do TEF Elgin";
                dialogo.Filter = "DLL do TEF (*.dll)|*.dll";
                dialogo.InitialDirectory = Directory.Exists(@"C:\Elgin\TEF") ? @"C:\Elgin\TEF" : AppDomain.CurrentDomain.BaseDirectory;

                if (dialogo.ShowDialog(this) == DialogResult.OK)
                    txtCaminhoLib.Text = dialogo.FileName;
            }
        }

        private void btnSalvarConfiguracao_Click(object sender, EventArgs e)
        {
            try
            {
                ObterConfiguracaoTela().Salvar();
                Registrar("Resultado", $"Configuração salva em {ConfiguracaoDemo.CaminhoArquivo}");
            }
            catch (Exception exception)
            {
                Registrar("Erro", $"Não foi possível salvar a configuração: {exception.Message}");
            }
        }

        private void txtCaminhoLib_TextChanged(object sender, EventArgs e)
        {
            lblStatusDll.Text = $"DLL: {(txtCaminhoLib.Text.IsNullOrEmpty() ? "(não informada)" : txtCaminhoLib.Text)}";
        }

        #endregion

        #region Eventos - Tela

        private void btnLimparLinhaTempo_Click(object sender, EventArgs e)
        {
            lsvLinhaTempo.Items.Clear();
        }

        private void lsvRetorno_Resize(object sender, EventArgs e)
        {
            var lista = (ListView) sender;
            var ultima = lista.Columns[lista.Columns.Count - 1];
            var ocupado = lista.Columns.Cast<ColumnHeader>().Where(x => x != ultima).Sum(x => x.Width);
            ultima.Width = Math.Max(120, lista.ClientSize.Width - ocupado);
        }

        private void frmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_tefService == null) return;

            e.Cancel = true;
            MessageBox.Show(this, "Há uma operação TEF em andamento. Aguarde o término ou use Cancelar operação.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion

        #region Eventos - TefService

        private void TefService_OnMensagemRetorno(object sender, MensagemRetornoEventArgs e)
        {
            Registrar("Retorno DLL", $"{e.Codigo} - {e.Mensagem}");
        }

        private void TefService_OnMensagemUsuario(object sender, MensagemUsuarioEventArgs e)
        {
            var mensagem = e?.Mensagem.TrimVip();
            Registrar("Mensagem", mensagem);
            NaTela(() => lblMensagemOperador.Text = mensagem);
        }

        private void TefService_OnReceberInformacao(object sender, ReceberInformacaoEventArgs e)
        {
            // Contrato da lib: InformacaoColeta precisa estar preenchida quando o handler retornar (Invoke síncrono).
            // null = operador cancelou; "" = confirmou resposta vazia.
            string resposta = null;
            Invoke(new Action(() => resposta = frmColetarInformacao.Coletar(this, e)));
            ((TefService) sender).InformacaoColeta = resposta;

            var descricao = resposta == null ? "cancelada" : resposta.Length == 0 ? "(vazio)" : resposta;
            Registrar("Coleta", $"{e.MensagemUsuario.TrimVip()} → {descricao}");
        }

        private void TefService_OnExibirQrCodePix(object sender, ExibirQrCodePixEventArgs e)
        {
            if (e.QrCode == null)
            {
                Registrar("Erro", "QR Code PIX não recebido ou inválido");
                return;
            }

            NaTela(() =>
            {
                try
                {
                    ptbQrCode.Image?.Dispose();
                    ptbQrCode.Image = ByteArrayToImage(e.QrCode);
                    tbcOperacoes.SelectedTab = tbpPix;
                    Registrar("Mensagem", "QR Code PIX exibido");
                }
                catch (Exception exception)
                {
                    Registrar("Erro", $"Falha ao exibir o QR Code: {exception.Message}");
                }
            });
        }

        private void TefService_AguardandoComandoChanged(object sender, EventArgs e)
        {
            var aguardando = ((TefService) sender).AguardandoComando;
            NaTela(() => AtualizarEstado(true, aguardando));
        }

        #endregion

        #region Métodos - Execução

        /// <summary>
        ///     Fluxo único das operações: cria o serviço com a configuração da tela, assina os eventos, executa fora da UI
        ///     thread, exibe o resultado e sempre descarta o serviço.
        /// </summary>
        private async Task ExecutarAsync(string chamada, Func<TefService, BaseResponse> operacao)
        {
            if (_tefService != null) return;

            HabilitarOperacao(false);
            LimparResultado();
            lblMensagemOperador.Text = "Iniciando operação...";
            tbcRetornos.SelectedTab = tbpLinhaTempo;
            Registrar("Chamada", chamada);

            try
            {
                var tef = ObterConfiguracaoTela().CriarServico();
                _tefService = tef;
                AssinarEventos(tef, true);

                var response = await Task.Run(() => operacao(tef));
                ExibirResultado(response);
            }
            catch (Exception exception)
            {
                Registrar("Erro", $"{exception.GetType().Name}: {exception.Message}");
                lblMensagemOperador.Text = exception.Message;
            }
            finally
            {
                if (_tefService != null)
                {
                    AssinarEventos(_tefService, false);
                    _tefService.Dispose();
                    _tefService = null;
                }

                ptbQrCode.Image?.Dispose();
                ptbQrCode.Image = null;
                HabilitarOperacao(true);
            }
        }

        private void AssinarEventos(TefService tef, bool assinar)
        {
            if (assinar)
            {
                tef.OnMensagemRetorno += TefService_OnMensagemRetorno;
                tef.OnMensagemUsuario += TefService_OnMensagemUsuario;
                tef.OnReceberInformacao += TefService_OnReceberInformacao;
                tef.OnExibirQrCodePix += TefService_OnExibirQrCodePix;
                tef.AguardandoComandoChanged += TefService_AguardandoComandoChanged;
            }
            else
            {
                tef.OnMensagemRetorno -= TefService_OnMensagemRetorno;
                tef.OnMensagemUsuario -= TefService_OnMensagemUsuario;
                tef.OnReceberInformacao -= TefService_OnReceberInformacao;
                tef.OnExibirQrCodePix -= TefService_OnExibirQrCodePix;
                tef.AguardandoComandoChanged -= TefService_AguardandoComandoChanged;
            }
        }

        private void HabilitarOperacao(bool livre)
        {
            foreach (var botao in new[] {btnExecutarPagamento, btnExecutarPix, btnExecutarAdm})
            {
                botao.Enabled = livre;
                botao.BackColor = livre ? CorBotaoPrincipal : SystemColors.ControlDark;
            }

            btnTestarConfiguracao.Enabled = livre;
            btnCancelar.Enabled = !livre;
            AtualizarEstado(!livre);
        }

        #endregion

        #region Métodos - Exibição

        private void Registrar(string tipo, string descricao, Color? cor = null)
        {
            var hora = DateTime.Now;
            NaTela(() =>
            {
                var item = new ListViewItem(hora.ToString("HH:mm:ss"))
                {
                    ForeColor = cor ?? ObterCor(tipo),
                    ToolTipText = descricao
                };
                item.SubItems.Add($"{ObterSimbolo(tipo)}  {tipo}");
                item.SubItems.Add((descricao ?? "").Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' '));

                lsvLinhaTempo.Items.Add(item);
                item.EnsureVisible();
            });
        }

        private void ExibirResultado(BaseResponse response)
        {
            if (response == null)
            {
                Registrar("Erro", "A operação não retornou resposta");
                return;
            }

            var resultado = $"{response.Codigo} - {response.DescricaoRetorno}";
            if (response.Mensagem.IsNotEmpty()) resultado += $" | {response.Mensagem.TrimVip()}";
            Registrar("Resultado", resultado, response.Retorno ? (Color?) null : CorErro);

            var tef = (response as BaseResponse<TransacaoResponse>)?.Tef;
            PreencherTransacao(response, tef);

            txtComprovanteLoja.Text = FormatarComprovante(tef?.ComprovanteDiferenciadoLoja);
            txtComprovanteCliente.Text = FormatarComprovante(tef?.ComprovanteDiferenciadoPortador);

            if (txtComprovanteLoja.Text.IsNotEmpty() || txtComprovanteCliente.Text.IsNotEmpty())
                tbcRetornos.SelectedTab = tbpComprovantes;
            else if (response is BaseResponse<TransacaoResponse>)
                tbcRetornos.SelectedTab = tbpTransacao;
        }

        private void PreencherTransacao(BaseResponse response, TransacaoResponse tef)
        {
            lsvTransacao.BeginUpdate();
            lsvTransacao.Items.Clear();

            var grupoResposta = lsvTransacao.Groups["lvgResposta"];
            foreach (var nome in new[] {nameof(BaseResponse.Codigo), nameof(BaseResponse.DescricaoRetorno), nameof(BaseResponse.Mensagem), nameof(BaseResponse.Retorno)})
                AdicionarCampo(grupoResposta, nome, LerPropriedade(response, typeof(BaseResponse).GetProperty(nome)));

            if (tef != null)
            {
                var grupoTef = lsvTransacao.Groups["lvgTef"];
                foreach (var propriedade in typeof(TransacaoResponse).GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    var valor = LerPropriedade(tef, propriedade);
                    if (propriedade.Name.StartsWith("Comprovante") && valor.IsNotEmpty()) valor = "(ver aba Comprovantes)";
                    AdicionarCampo(grupoTef, propriedade.Name, valor);
                }
            }

            lsvTransacao.EndUpdate();
        }

        private void AdicionarCampo(ListViewGroup grupo, string campo, string valor)
        {
            var item = new ListViewItem(campo, grupo);
            item.SubItems.Add(valor);
            if (valor.IsNullOrEmpty()) item.ForeColor = SystemColors.GrayText;
            lsvTransacao.Items.Add(item);
        }

        private void LimparResultado()
        {
            lsvTransacao.Items.Clear();
            txtComprovanteLoja.Clear();
            txtComprovanteCliente.Clear();
        }

        private void AtualizarEstado(bool emOperacao, bool aguardandoComando = false)
        {
            lblStatusEstado.Text = !emOperacao ? "●  Livre" : aguardandoComando ? "●  Aguardando comando..." : "●  Em operação";
            lblStatusEstado.ForeColor = emOperacao ? CorOcupado : CorLivre;
        }

        private void NaTela(Action acao)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(acao);
            else acao();
        }

        #endregion

        #region Métodos - Configuração

        private void ExibirConfiguracao(ConfiguracaoDemo configuracao)
        {
            txtCaminhoLib.Text = configuracao.CaminhoLib;
            SelecionarEnum(cboModeloLib, configuracao.ModeloLib);
            txtIpClientTCP.Text = configuracao.IpClientTCP;
            nudPortaClientTCP.Value = Math.Max(nudPortaClientTCP.Minimum, Math.Min(nudPortaClientTCP.Maximum, configuracao.PortaClientTCP));
            txtTextoPinpad.Text = configuracao.TextoPinpad;
            txtVersaoAC.Text = configuracao.VersaoAC;
            txtNomeEstabelecimento.Text = configuracao.NomeEstabelecimento;
            txtLoja.Text = configuracao.Loja;
            txtIdentificadorPontoCaptura.Text = configuracao.IdentificadorPontoCaptura;
            nudTimeout.Value = Math.Max(nudTimeout.Minimum, Math.Min(nudTimeout.Maximum, configuracao.Timeout));
            txtUsuarioAdm.Text = configuracao.UsuarioAdm;
            txtSenhaAdm.Text = configuracao.SenhaAdm;
        }

        private ConfiguracaoDemo ObterConfiguracaoTela()
        {
            return new ConfiguracaoDemo
            {
                CaminhoLib = txtCaminhoLib.Text.TrimVip(),
                ModeloLib = ObterEnum<ModeloLib>(cboModeloLib),
                IpClientTCP = txtIpClientTCP.Text.TrimVip(),
                PortaClientTCP = (int) nudPortaClientTCP.Value,
                TextoPinpad = txtTextoPinpad.Text.TrimVip(),
                VersaoAC = txtVersaoAC.Text.TrimVip(),
                NomeEstabelecimento = txtNomeEstabelecimento.Text.TrimVip(),
                Loja = txtLoja.Text.TrimVip(),
                IdentificadorPontoCaptura = txtIdentificadorPontoCaptura.Text.TrimVip(),
                Timeout = (int) nudTimeout.Value,
                UsuarioAdm = txtUsuarioAdm.Text.TrimVip(),
                SenhaAdm = txtSenhaAdm.Text
            };
        }

        #endregion

        #region Métodos - Auxiliares

        private static void CarregarEnum<T>(ComboBox combo, T padrao) where T : struct, Enum
        {
            combo.Items.Clear();
            foreach (var valor in Enum.GetValues(typeof(T)).Cast<T>())
            {
                var descricao = typeof(T).GetField(valor.ToString()).GetCustomAttribute<DescriptionAttribute>()?.Description;
                combo.Items.Add(descricao ?? valor.ToString());
            }

            SelecionarEnum(combo, padrao);
        }

        private static void SelecionarEnum<T>(ComboBox combo, T valor) where T : struct, Enum
        {
            combo.SelectedIndex = Math.Max(0, Array.IndexOf(Enum.GetValues(typeof(T)), valor));
        }

        private static T ObterEnum<T>(ComboBox combo) where T : struct, Enum
        {
            return (T) Enum.GetValues(typeof(T)).GetValue(Math.Max(0, combo.SelectedIndex));
        }

        private static string LerPropriedade(object origem, PropertyInfo propriedade)
        {
            try
            {
                var valor = propriedade.GetValue(origem);
                return valor is bool booleano ? booleano ? "Sim" : "Não" : valor?.ToString().TrimVip();
            }
            catch
            {
                // Alguns getters calculados (ex.: TipoTransacao) lançam exceção quando o campo de origem é nulo.
                return "";
            }
        }

        private static string FormatarComprovante(string comprovante)
        {
            return comprovante.IsNullOrEmpty() ? "" : comprovante.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        }

        private static Image ByteArrayToImage(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            using (var imagem = Image.FromStream(stream))
                return new Bitmap(imagem);
        }

        private static string ObterSimbolo(string tipo)
        {
            switch (tipo)
            {
                case "Chamada":     return "▶";
                case "Retorno DLL": return "◀";
                case "Coleta":      return "?";
                case "Resultado":   return "■";
                case "Erro":        return "✕";
                default:            return "•";
            }
        }

        private static Color ObterCor(string tipo)
        {
            switch (tipo)
            {
                case "Chamada":     return Color.FromArgb(0, 90, 180);
                case "Retorno DLL": return Color.FromArgb(120, 70, 170);
                case "Coleta":      return Color.FromArgb(190, 110, 0);
                case "Resultado":   return Color.FromArgb(22, 128, 61);
                case "Erro":        return CorErro;
                default:            return Color.FromArgb(70, 75, 85);
            }
        }

        #endregion
    }
}