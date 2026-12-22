using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Vip.ElginTEF.Enums;
using Vip.ElginTEF.Events;
using Vip.ElginTEF.Exceptions;
using Vip.ElginTEF.Extensions;
using Vip.ElginTEF.Interfaces;
using Vip.ElginTEF.Models;
using Vip.ElginTEF.Request;
using Vip.ElginTEF.Response;
using Vip.ElginTEF.Services;

namespace Vip.ElginTEF
{
    public sealed class TefService : IDisposable
    {
        #region Fields

        private ILibrary _library;
        private bool _disposed;
        private bool _aguardandoComando;
        private ModeloLib _modeloLib;
        private string _caminhoLib;
        private FluxoRequest _fluxoRequest;
        private bool _cancelarTransacao;

        #endregion

        #region Fields Request

        private const string _payloadVazio = "{}";
        private const string _coletaCancelar = "9";
        private const int _maximoEnviosCancelamento = 3;
        private int _parcelasPagamento;
        private DateTime? _dataTransacao;
        private string _nsuTransacao;
        private string _valorTransacao;

        #endregion

        #region Construtor

        public TefService()
        {
            Configuracao = new Configuracao();
            _modeloLib = ModeloLib.StdCall;
            _caminhoLib = @".\E1_Tef01.dll";
            _aguardandoComando = false;
            _cancelarTransacao = false;
        }

        ~TefService()
        {
            Dispose(false);
        }

        #endregion

        #region Eventos

        /// <summary>
        ///     Ocorre quando o componente entra ou sai de um processamento.
        /// </summary>
        public event EventHandler<EventArgs> AguardandoComandoChanged;

        /// <summary>
        ///     Ocorre quando um retorno é processado pela dll.
        /// </summary>
        public event EventHandler<MensagemRetornoEventArgs> OnMensagemRetorno;

        /// <summary>
        ///     Ocorre quando uma mensagem deve ser exibida ao usuário.
        /// </summary>
        public event EventHandler<MensagemUsuarioEventArgs> OnMensagemUsuario;

        /// <summary>
        ///     Ocorre quando se é esperado uma informação para compor o fluxo de informações das transações, como Recebimento,
        ///     Adm, Opções
        /// </summary>
        public event EventHandler<ReceberInformacaoEventArgs> OnReceberInformacao;

        public event EventHandler<ExibirQrCodePixEventArgs> OnExibirQrCodePix;

        #endregion Events

        #region Propriedades

        public bool Ativo { get; private set; }

        public bool Inativo => !Ativo;

        public Configuracao Configuracao { get; private set; }

        /// <summary>
        ///     Timeout em segundos
        /// </summary>
        public int Timeout { get; set; } = 240;

        public bool AguardandoComando
        {
            get => _aguardandoComando;
            private set
            {
                if (_aguardandoComando == value) return;

                _aguardandoComando = value;
                AguardandoComandoChanged.Raise(this, EventArgs.Empty);
            }
        }

        public ModeloLib ModeloLib
        {
            get => _modeloLib;
            set
            {
                Guard.Against<VipException>(Ativo, "Não é possível definir a propriedade com o componente ativo");
                _modeloLib = value;
            }
        }

        /// <summary>
        ///     Caminho da dll do TEF. Caminho absoluto é usado como informado; apenas o nome ou caminho relativo é
        ///     procurado na pasta do executável e, por compatibilidade, no diretório de trabalho atual.
        /// </summary>
        public string CaminhoLib
        {
            get => _caminhoLib;
            set
            {
                Guard.Against<VipException>(Ativo, "Não é possível definir a propriedade com o componente ativo");
                _caminhoLib = value;
            }
        }

        /// <summary>
        ///     Resposta do operador à coleta de <see cref="OnReceberInformacao" />, atribuída pelo handler antes de retornar.
        ///     <c>null</c> indica que o operador cancelou a pergunta; <c>""</c>, que confirmou uma resposta vazia. Só a
        ///     palavra-chave <c>terminal</c> aceita resposta vazia; nas demais perguntas, vazio também cancela a coleta.
        /// </summary>
        public string InformacaoColeta { get; set; }

        #endregion

        #region Métodos Publicos

        public void Ativar()
        {
            var caminhoResolvido = ResolverCaminhoLib(out var locaisVerificados);
            Guard.Against(caminhoResolvido == null,
                $"Arquivo {_caminhoLib} não encontrado. Locais verificados: {string.Join("; ", locaisVerificados)}");

            _library = Manager.GetLibrary(_modeloLib, Configuracao, caminhoResolvido, Encoding.UTF8);
            Ativo = true;
        }

        /// <summary>
        ///     Resolve o caminho da dll: caminho absoluto é usado como informado; nome ou caminho relativo é procurado
        ///     primeiro na pasta do executável e, por compatibilidade, no diretório de trabalho atual.
        /// </summary>
        /// <returns>Caminho completo do arquivo ou null quando não encontrado.</returns>
        public void Desativar()
        {
            if (_library != null)
            {
                _library.Dispose();
                _library = null;
            }

            Ativo = false;
        }

        public int ObterProdutoTEF()
        {
            Guard.Against<VipException>(Inativo, "Componente não está ativo");

            var retorno = _library.GetProdutoTef();
            return retorno;
        }

        public string ObterConfiguracaoTCP()
        {
            Guard.Against<VipException>(Inativo, "Componente não está ativo");

            var retorno = _library.GetClientTCP();
            return retorno;
        }

        public BaseResponse ConfigurarDados()
        {
            Guard.Against<VipException>(Inativo, "Componente não está ativo");

            ConfigurarConexao();
            var retorno = _library.ConfigurarDadosPDV(Configuracao.TextoPinpad, Configuracao.VersaoAC, Configuracao.NomeEstabelecimento, Configuracao.Loja, Configuracao.IdentificadorPontoCaptura);
            return FinalizaComando<BaseResponse>(retorno);
        }

        public BaseResponse<TransacaoResponse> RealizarPagamento(PagamentoRequest request)
        {
            Guard.Against<VipException>(Inativo, "Componente não está ativo");
            Guard.Against<VipException>(request.IsNull(), "Informações inválidas para pagamento: Objeto Pagamento nulo");

            LimparDadosOperacao();

            #region Preenche Informações

            _parcelasPagamento = request.QuantidadeParcelas;

            #endregion

            var operacao = IniciarOperacao();
            if (operacao.IsNull() || !operacao.Retorno || operacao.Tef.IsNull())
            {
                var mensagemErro = ComplementarMensagem("Não foi possível iniciar a transação", operacao?.Mensagem);
                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(mensagemErro));
                return CriarErro(operacao?.Tef?.Retorno.ToInt(9) ?? 9, mensagemErro);
            }

            try
            {
                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo("Aguarde, iniciando pagamento"));

                var modelInicial = new
                {
                    operacao.Tef.Sequencial,
                    ValorTotal = request.ValorTotalFormatado,
                    NumeroParcelas = request.QuantidadeParcelas > 1 ? request.QuantidadeParcelas.ToString() : null,
                    TipoFinanciamento = request.SeParcelado() ? "Estabelecimento" : null,
                    FormaPagamento = request.TipoOperacao.Equals(TipoOperacao.CartaoCredito)
                        ? request.QuantidadeParcelas > 1 ? "Parcelado" : "A vista"
                        : null
                };

                var payload = modelInicial.Serialize();
                var retorno = _library.RealizarPagamentoTEF(request.CodigoOperacao, payload, true);
                var pagamentoCommand = FinalizaComando<BaseResponse<FluxoResponse>>(retorno);
                if (pagamentoCommand.IsNull() || pagamentoCommand.Tef.IsNull() || pagamentoCommand.Tef.ColetaRetorno.IsNull() || pagamentoCommand.Tef.ColetaRetorno == "9")
                {
                    OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo("Não foi possível iniciar o pagamento"));
                    return CriarErro(pagamentoCommand?.Tef?.ColetaRetorno.ToInt(9) ?? 9, ObterMensagemErro(pagamentoCommand, "Não foi possível iniciar o pagamento"));
                }

                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(pagamentoCommand.Tef.MensagemResultado));

                AguardandoComando = true;
                var fluxoRequest = ObterNovoFluxoRequest(pagamentoCommand, TipoFluxo.Pagamento);
                var response = ChamarFluxoPagamento(TipoFluxo.Pagamento, request.CodigoOperacao, fluxoRequest);
                AguardandoComando = false;

                if (response.Tef.IsNull() || response.Tef.HouveErro)
                {
                    if (response.Retorno) response.SetarErro(9, response.Tef?.MensagemResultado.IsNotNullOrEmpty() == true ? response.Tef.MensagemResultado : response.Mensagem);
                }
                else if (response.Tef.PodeConfirmar)
                {
                    OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(response.Tef.MensagemResultado));
                    ConfirmarOperacaoTEF(response.Tef.Sequencial, TipoAcao.Confirmar);
                }

                response.Tef?.RemoverPontuacaoCnpjCredenciadora();
                return response;
            }
            finally
            {
                AguardandoComando = false;
                FinalizarOperacaoTEFSemExcecao();
            }
        }

        public BaseResponse<TransacaoResponse> RealizarPagamentoPIX(decimal valorPagamento)
        {
            Guard.Against<VipException>(Inativo, "Componente não está ativo");
            Guard.Against<VipException>(valorPagamento <= 0, "Valor de pagamento inválido");

            LimparDadosOperacao();

            var operacao = IniciarOperacao();
            if (operacao.IsNull() || !operacao.Retorno || operacao.Tef.IsNull())
            {
                var mensagemErro = ComplementarMensagem("Não foi possível iniciar a transação", operacao?.Mensagem);
                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(mensagemErro));
                return CriarErro(operacao?.Tef?.Retorno.ToInt(9) ?? 9, mensagemErro);
            }

            try
            {
                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo("Aguarde, iniciando pagamento"));

                var valorFormatado = valorPagamento.ToString("N").OnlyNumbers();
                var modelInicial = new {operacao.Tef.Sequencial, ValorTotal = valorFormatado};
                var payload = modelInicial.Serialize();
                var retorno = _library.RealizarPixTEF(payload, true);
                var pagamentoCommand = FinalizaComando<BaseResponse<FluxoResponse>>(retorno);
                if (pagamentoCommand.IsNull() || pagamentoCommand.Tef.IsNull() || pagamentoCommand.Tef.ColetaRetorno.IsNull() || pagamentoCommand.Tef.ColetaRetorno == "9")
                {
                    OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo("Não foi possível iniciar o pagamento"));
                    return CriarErro(pagamentoCommand?.Tef?.ColetaRetorno.ToInt(9) ?? 9, ObterMensagemErro(pagamentoCommand, "Não foi possível iniciar o pagamento"));
                }

                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(pagamentoCommand.Tef.MensagemResultado));

                AguardandoComando = true;
                var fluxoRequest = ObterNovoFluxoRequest(pagamentoCommand, TipoFluxo.PagamentoPix);
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(Timeout));
                var response = ChamarFluxoPagamento(TipoFluxo.PagamentoPix, 0, fluxoRequest, cts.Token);
                AguardandoComando = false;

                if (response.Tef.IsNull() || response.Tef.HouveErro)
                {
                    // Timeout identificado pelo próprio token: a resposta final agora é a da DLL ao cancelamento (sem "QRCODE")
                    var tempoEsgotado = cts.IsCancellationRequested || response.Tef?.MensagemResultado?.Contains("QRCODE") == true;
                    var mensagemErro = tempoEsgotado ? "Tempo limite atingido" : response.Tef?.MensagemResultado;
                    if (mensagemErro.IsNullOrEmpty()) mensagemErro = response.Mensagem;
                    if (response.Retorno) response.SetarErro(9, mensagemErro);
                }
                else if (response.Tef.PodeConfirmar)
                {
                    OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(response.Tef.MensagemResultado));
                    ConfirmarOperacaoTEF(response.Tef.Sequencial, TipoAcao.Confirmar);
                }

                response.Tef?.RemoverPontuacaoCnpjCredenciadora();
                return response;
            }
            finally
            {
                AguardandoComando = false;
                FinalizarOperacaoTEFSemExcecao();
            }
        }

        public BaseResponse<TransacaoResponse> RealizarAdm(AdmRequest request)
        {
            Guard.Against<VipException>(Inativo, "Componente não está ativo");
            Guard.Against<VipException>(request.IsNull(), "Informações inválidas para pagamento: Objeto Pagamento nulo");

            LimparDadosOperacao();

            #region Preenche Informações

            _dataTransacao = request.DataTransacao;
            _nsuTransacao = request.NsuTransacao;
            _valorTransacao = request.ValorTransacaoFormatado;

            #endregion

            var operacao = IniciarOperacao();
            if (operacao.IsNull() || !operacao.Retorno || operacao.Tef.IsNull())
            {
                var mensagemErro = ComplementarMensagem("Erro na abertura da operação ADM", operacao?.Mensagem);
                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(mensagemErro));
                return CriarErro(operacao?.Tef?.Retorno.ToInt(9) ?? 9, mensagemErro);
            }

            try
            {
                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo("Aguarde, iniciando operação"));

                var modelInicial = new {operacao.Tef.Sequencial, AdmUsuario = request.Usuario, AdmSenha = request.Senha};
                var payload = modelInicial.Serialize();
                var retorno = _library.RealizarAdmTEF(request.CodigoOperacao, payload, true);
                var admCommand = FinalizaComando<BaseResponse<FluxoResponse>>(retorno);
                if (admCommand.IsNull() || admCommand.Tef.IsNull() || admCommand.Tef.ColetaRetorno.IsNull() || admCommand.Tef.ColetaRetorno == "9")
                {
                    var mensagemFalha = ObterMensagemErro(admCommand, "Não foi possível iniciar a operação ADM");
                    OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(mensagemFalha));
                    return CriarErro(admCommand?.Tef?.ColetaRetorno.ToInt(9) ?? 9, mensagemFalha);
                }

                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(admCommand.Tef.MensagemResultado));

                AguardandoComando = true;
                var fluxoRequest = ObterNovoFluxoRequest(admCommand, TipoFluxo.Adm);
                var response = ChamarFluxoPagamento(TipoFluxo.Adm, request.CodigoOperacao, fluxoRequest);
                AguardandoComando = false;

                if (response.Tef.IsNull() || response.Tef.HouveErro)
                {
                    if (response.Retorno) response.SetarErro(9, response.Tef?.MensagemResultado.IsNotNullOrEmpty() == true ? response.Tef.MensagemResultado : response.Mensagem);
                }
                else if (response.Tef.PodeConfirmar)
                {
                    OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(response.Tef.MensagemResultado));
                    ConfirmarOperacaoTEF(response.Tef.Sequencial, TipoAcao.Confirmar);
                }

                return response;
            }
            finally
            {
                AguardandoComando = false;
                FinalizarOperacaoTEFSemExcecao();
            }
        }

        public void CancelarOperacaoTEF()
        {
            if (_fluxoRequest.IsNull())
            {
                OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo("Nenhuma transação ativa para cancelar"));
                return;
            }

            _cancelarTransacao = true;
        }

        #endregion

        #region Métodos Privados

        private string ResolverCaminhoLib(out List<string> locaisVerificados)
        {
            locaisVerificados = new List<string>();
            if (string.IsNullOrWhiteSpace(_caminhoLib)) return null;

            try
            {
                if (Path.IsPathRooted(_caminhoLib))
                {
                    var absoluto = Path.GetFullPath(_caminhoLib);
                    locaisVerificados.Add(absoluto);
                    return File.Exists(absoluto) ? absoluto : null;
                }

                var naPastaExecutavel = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, _caminhoLib));
                locaisVerificados.Add(naPastaExecutavel);
                if (File.Exists(naPastaExecutavel)) return naPastaExecutavel;

                var noDiretorioTrabalho = Path.GetFullPath(_caminhoLib);
                if (!locaisVerificados.Contains(noDiretorioTrabalho)) locaisVerificados.Add(noDiretorioTrabalho);

                return File.Exists(noDiretorioTrabalho) ? noDiretorioTrabalho : null;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
            {
                // Caminho inválido: tratado como arquivo não encontrado (comportamento anterior de File.Exists)
                if (locaisVerificados.Count == 0) locaisVerificados.Add(_caminhoLib);
                return null;
            }
        }

        private string ConfirmarOperacaoTEF(string sequencial, TipoAcao tipoAcao)
        {
            var retorno = _library.ConfirmarOperacaoTEF(sequencial.ToInt(), tipoAcao.ToInt());
            return retorno;
        }

        private void FinalizarOperacaoTEF()
        {
            Guard.Against<VipException>(Inativo, "Componente não está ativo");
            _library.FinalizarOperacaoTEF(1);
        }

        /// <summary>
        ///     Finaliza a operação a partir do finally sem lançar: uma falha aqui não pode mascarar a exceção original
        ///     nem descartar a resposta de uma transação já confirmada. A falha é informada via OnMensagemUsuario.
        /// </summary>
        private void FinalizarOperacaoTEFSemExcecao()
        {
            try
            {
                FinalizarOperacaoTEF();
            }
            catch (Exception ex)
            {
                try
                {
                    OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo($"Falha ao finalizar a operação TEF: {ex.Message}"));
                }
                catch
                {
                    // Exceção no handler do consumidor também não pode mascarar o resultado da operação
                }
            }
        }

        private string ConfigurarConexao()
        {
            var retorno = _library.SetClientTCP(Configuracao.IpClientTCP, Configuracao.PortaClientTCP);
            return retorno;
        }

        private BaseResponse<IniciarOperacaoResponse> IniciarOperacao()
        {
            var retorno = _library.IniciarOperacaoTEF(_payloadVazio);
            return FinalizaComando<BaseResponse<IniciarOperacaoResponse>>(retorno);
        }

        private BaseResponse<TransacaoResponse> ChamarFluxoPagamento(TipoFluxo tipoFluxo, int codigoOperacao, FluxoRequest fluxoRequest, CancellationToken cancellationToken = default)
        {
            Guard.Against<VipException>(fluxoRequest.IsNull(), "Requisição de fluxo vazio");

            _fluxoRequest = fluxoRequest;

            var retornoFluxo = "";
            var enviosCancelamento = 0;

            try
            {
                while (_fluxoRequest.ColetaRetorno.IsNotNull())
                {
                    if (_fluxoRequest.ColetaRetorno != _coletaCancelar && (cancellationToken.IsCancellationRequested || _cancelarTransacao))
                    {
                        _fluxoRequest.ColetaRetorno = _coletaCancelar;
                        _fluxoRequest.ColetaInformacao = null;
                        var motivo = _cancelarTransacao ? "Transação cancelada pelo operador" : "Transação cancelada por limite de tempo";
                        OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(motivo));
                    }

                    // Protocolo Elgin: o cancelamento da coleta é informado à DLL enviando automacao_coleta_retorno = "9"
                    var enviandoCancelamento = _fluxoRequest.ColetaRetorno == _coletaCancelar;
                    if (enviandoCancelamento) enviosCancelamento++;

                    var payload = _fluxoRequest.Serialize();
                    retornoFluxo = tipoFluxo switch
                    {
                        TipoFluxo.Pagamento => _library.RealizarPagamentoTEF(codigoOperacao, payload, false),
                        TipoFluxo.PagamentoPix => _library.RealizarPixTEF(payload, false),
                        TipoFluxo.Adm => _library.RealizarAdmTEF(codigoOperacao, payload, false),
                        _ => throw new NotImplementedException("Sem implementação para o tipo selecionado"),
                    };

                    var fluxoCommand = FinalizaComando<BaseResponse<FluxoResponse>>(retornoFluxo);

                    if (tipoFluxo == TipoFluxo.PagamentoPix && retornoFluxo?.Contains("QRCODE") == true)
                        OnExibirQrCodePix.Raise(this, ExibirQrCodePixEventArgs.Map(fluxoCommand?.Tef?.MensagemResultado));

                    if (fluxoCommand.IsNull() || fluxoCommand.Tef?.ColetaRetorno == _coletaCancelar)
                        break;

                    if (enviandoCancelamento)
                    {
                        // Após o "9", a coleta termina com tef.retorno ou automacao_coleta_retorno diferente de "0".
                        // Se a DLL ainda pedir dados, reenvia o cancelamento sem abrir nova coleta, até o limite.
                        if (ColetaEncerrada(fluxoCommand.Tef) || enviosCancelamento >= _maximoEnviosCancelamento)
                            break;

                        _fluxoRequest = new FluxoRequest {ColetaRetorno = _coletaCancelar, ColetaSequencial = fluxoCommand.Tef.ColetaSequencial.TrimVip()};
                        continue;
                    }

                    // Coleta recusada pelo operador (ColetaRetorno = "9") segue para envio na próxima iteração
                    _fluxoRequest = ObterNovoFluxoRequest(fluxoCommand, tipoFluxo);
                    if (_fluxoRequest.IsNull())
                    {
                        OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(fluxoCommand?.Tef?.MensagemResultado));
                        break;
                    }

                    var mensagem = _fluxoRequest.ColetaRetorno == _coletaCancelar ? "Operação cancelada pelo operador" : fluxoCommand?.Tef?.MensagemResultado;
                    OnMensagemUsuario.Raise(this, MensagemUsuarioEventArgs.Novo(mensagem));
                }
            }
            finally
            {
                AguardandoComando = false;
                _fluxoRequest = null;
                _cancelarTransacao = false;
            }

            // O retorno já foi notificado em OnMensagemRetorno dentro do loop: desserializa sem disparar o evento novamente
            var response = retornoFluxo.Deserialize<BaseResponse<TransacaoResponse>>();
            return response ?? CriarErro(9, "Não foi possível obter o retorno da operação");
        }

        /// <summary>
        ///     Indica se a DLL encerrou a coleta: tef ausente, tef.retorno presente ou automacao_coleta_retorno diferente de "0".
        /// </summary>
        private static bool ColetaEncerrada(FluxoResponse tef)
        {
            return tef.IsNull() || tef.Retorno.IsNotNullOrEmpty() || tef.ColetaRetorno.TrimVip() != "0";
        }

        private FluxoRequest ObterNovoFluxoRequest(BaseResponse<FluxoResponse> command, TipoFluxo tipoFluxo)
        {
            #region Validação

            if (command.IsNull() || command.Tef.IsNull()) return null;

            #endregion

            #region Objeto

            var fluxo = new FluxoRequest
            {
                ColetaRetorno = command.Tef.ColetaRetorno,
                ColetaSequencial = command.Tef.ColetaSequencial.TrimVip()
            };

            #endregion

            #region Se houver Coleta de Dados

            if (command.Tef.ColetaOpcao.IsNotNullOrEmpty() || command.Tef.ColetaTipo.IsNotNullOrEmpty())
            {
                var args = ReceberInformacaoEventArgs.Novo(tipoFluxo, command.Tef.ObterListaOpcao(), command.Tef.TipoInformacao, command.Tef.MensagemResultado);

                // Pergunta ao operador; null (cancelou) ou vazio cancela a coleta enviando "9" à DLL (protocolo Elgin).
                // Com aceitaVazio, só null cancela: "" é enviado como resposta vazia confirmada.
                string ColetarDoOperador(bool aceitaVazio = false)
                {
                    var informacao = ObterInformacaoColeta(args);
                    var cancelou = aceitaVazio ? informacao == null : informacao.IsNullOrEmpty();
                    if (cancelou) fluxo.ColetaRetorno = _coletaCancelar;
                    return informacao;
                }

                switch (command.Tef.ColetaPalavraChave?.ToLower())
                {
                    case "transacao_pagamento":
                    case "formapagamento":
                        fluxo.ColetaInformacao = _parcelasPagamento > 1 ? "Parcelado" : "A vista";
                        break;
                    case "transacao_parcela":
                    case "numeroparcelas":
                        fluxo.ColetaInformacao = _parcelasPagamento.ToString();
                        break;
                    case "tipofinanciamento":
                        fluxo.ColetaInformacao = "Estabelecimento";
                        break;
                    case "transacao_data":
                        fluxo.ColetaInformacao = _dataTransacao.HasValue ? _dataTransacao.Value.ToString("dd/MM/yyyy") : ColetarDoOperador();
                        break;
                    case "transacao_nsu":
                    case "nsutransacao":
                        fluxo.ColetaInformacao = _nsuTransacao.IsNotNullOrEmpty() ? _nsuTransacao : ColetarDoOperador();
                        break;
                    case "transacao_valor":
                    case "valortotal":
                        fluxo.ColetaInformacao = _valorTransacao.IsNotNullOrEmpty() ? _valorTransacao : ColetarDoOperador();
                        break;
                    case "terminal":
                        // Na ativação, a Elgin orienta deixar o ID do terminal vazio e teclar Enter
                        fluxo.ColetaInformacao = ColetarDoOperador(aceitaVazio: true);
                        break;
                    default:
                        fluxo.ColetaInformacao = ColetarDoOperador();
                        break;
                }
            }

            #endregion

            return fluxo;
        }

        private T FinalizaComando<T>(string response) where T : IBaseResponse
        {
            var retorno = response.Deserialize<T>();

            // Mensagem devolvida pela DLL (ex.: "Sucesso"); a descrição do código é apenas o fallback
            var mensagem = retorno?.Mensagem.IsNotNullOrEmpty() == true ? retorno.Mensagem : retorno?.DescricaoRetorno;
            var e = new MensagemRetornoEventArgs(retorno?.Codigo, mensagem);
            OnMensagemRetorno.Raise(this, e);
            AguardandoComando = false;
            return retorno;
        }

        private string ObterInformacaoColeta(ReceberInformacaoEventArgs args)
        {
            // Descarta a resposta anterior: um handler que não responde não pode reenviar a coleta passada
            InformacaoColeta = null;
            OnReceberInformacao.Raise(this, args);
            return InformacaoColeta;
        }

        /// <summary>
        ///     Zera os dados da operação anterior para que não vazem para a próxima operação do mesmo serviço.
        /// </summary>
        private void LimparDadosOperacao()
        {
            _parcelasPagamento = 1;
            _dataTransacao = null;
            _nsuTransacao = null;
            _valorTransacao = null;
            _cancelarTransacao = false;
            InformacaoColeta = null;
        }

        private static BaseResponse<TransacaoResponse> CriarErro(int codigo, string mensagem)
        {
            var erroResponse = new BaseResponse<TransacaoResponse>();
            erroResponse.SetarErro(codigo, mensagem);
            return erroResponse;
        }

        private static string ComplementarMensagem(string mensagem, string detalhe)
        {
            return detalhe.IsNullOrEmpty() ? mensagem : $"{mensagem}: {detalhe.TrimVip()}";
        }

        private static string ObterMensagemErro(BaseResponse<FluxoResponse> command, string mensagemPadrao)
        {
            var mensagem = command?.Tef?.MensagemResultado;
            if (mensagem.IsNullOrEmpty()) mensagem = command?.Mensagem;
            return mensagem.IsNullOrEmpty() ? mensagemPadrao : mensagem;
        }

        #endregion

        #region Dispose

        private void Dispose(bool disposing)
        {
            if (_disposed) return;
            _disposed = true;

            if (Ativo) Desativar();
            if (disposing) GC.SuppressFinalize(this);
        }

        public void Dispose()
        {
            Dispose(true);
        }

        #endregion
    }
}