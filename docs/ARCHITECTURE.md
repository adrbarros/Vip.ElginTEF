# Arquitetura — Vip.ElginTEF

> Estado documentado a partir do código no commit `2e453ae` (branch `feat/update-docs`).
> Legenda: **[código]** comprovado pela leitura do código · **[oficial]** comprovado na documentação Elgin v3.14.10 ([`elgin-e1-tef/`](elgin-e1-tef/README.md)) · **[inferido]** deduzido de evidências · **[a confirmar]** depende de teste em homologação ou de decisão humana.

## 1. Visão geral

Biblioteca .NET Standard 2.0 distribuída via NuGet (`Vip.ElginTEF`) que encapsula a DLL nativa **E1_Tef01** da Elgin (TEF Elgin / TEF HUB, "modo DLL"). Ela:

1. carrega a DLL dinamicamente (`LoadLibrary`/`GetProcAddress`) e expõe suas funções via delegates P/Invoke;
2. monta e interpreta os payloads JSON trocados com a DLL;
3. conduz o **loop de coleta** (a DLL pede informações e a automação responde) até a transação terminar;
4. confirma e finaliza a operação e devolve um `BaseResponse<TransacaoResponse>` tipado;
5. notifica a UI do consumidor por eventos .NET.

A biblioteca não tem banco de dados, API HTTP, DI container, logging estruturado nem configuração própria. A única integração externa é a DLL nativa, que por sua vez fala com o **ElginTef Client** via TCP (`IpClientTCP:PortaClientTCP`, padrão `127.0.0.1:60906`). A API TEF Elgin atende Windows e Linux **[oficial]**.

A DLL mantém a própria configuração no arquivo `e1_tef_configs.json`, no diretório de trabalho ou no caminho da variável de ambiente `e1_tef_configfile`. Esse arquivo é gravado por `SetClientTCP`/`ConfigurarDadosPDV` e lido a cada `IniciarOperacaoTEF` **[oficial]** (`elgin-e1-tef/04-arquivo-de-configuracao.md`).

```
App consumidora (PDV / Demo WinForms)
        │  eventos ▲            │ chamadas síncronas
        ▼          │            ▼
┌──────────────────────────────────────────────┐
│ TefService  (fachada pública + orquestração) │  TefService.cs
│  Configuracao · Request/* · Response/* ·     │
│  Events/* · Enums/*                          │
└───────────────┬──────────────────────────────┘
                │ ILibrary (string JSON in/out)
┌───────────────▼──────────────────────────────┐
│ Manager.GetLibrary() → TefStdCall | TefCdecl │  Services/*
│   └ TefLibrary (abstract) : VipSafeHandle    │
│        └ LibLoader (Win/Linux/OSX)           │  Core/VipSafeHandle.cs
│   VipLPStr (marshaler de retorno char*)      │  Core/VipLPStr.cs
└───────────────┬──────────────────────────────┘
                │ P/Invoke (StdCall ou Cdecl)
        E1_Tef01.dll  (+ Qt5*, lib_ppelgin, ...)  ── TCP ──► ElginTef Client
```

## 2. Componentes

| Componente | Arquivo(s) | Responsabilidade | Visibilidade |
|---|---|---|---|
| `TefService` | `TefService.cs` | Fachada única: ciclo de vida (`Ativar`/`Desativar`/`Dispose`), operações (`ConfigurarDados`, `RealizarPagamento`, `RealizarPagamentoPIX`, `RealizarAdm`, `CancelarOperacaoTEF`, `ObterProdutoTEF`, `ObterConfiguracaoTCP`), loop de coleta e eventos | `public sealed` |
| `Configuracao` | `Models/Configuracao.cs` | Dados do PDV enviados a `ConfigurarDadosPDV`/`SetClientTCP` (construtor `internal`, instância criada por `TefService`) | `public sealed` |
| Requests | `Request/PagamentoRequest.cs`, `Request/AdmRequest.cs` | Entrada do consumidor; formatam valor em centavos (`ToString("N").OnlyNumbers()`) e calculam `CodigoOperacao` a partir do enum | `public` |
| `FluxoRequest` | `Request/FluxoRequest.cs` | Payload do loop de coleta (`automacao_coleta_*`) | `internal` |
| Responses | `Response/BaseResponse.cs`, `TransacaoResponse.cs`, `IniciarOperacaoResponse.cs` | Envelope `Codigo/Mensagem/Tef` + dados da transação; regras `Retorno`, `PodeConfirmar`, `PodeFinalizar`, `HouveErro`, `TipoTransacao` | `public` |
| `FluxoResponse` | `Response/FluxoResponse.cs` | Leitura dos campos de coleta (`automacao_coleta_*`, `mensagemResultado`) | `internal` |
| Eventos | `Events/*EventArgs.cs` | Contratos dos eventos para a UI | `public` |
| Enums | `Enums/*.cs` | Códigos de operação (valores numéricos enviados à DLL) e classificações | `public` |
| Interop | `Services/TefLibrary.cs`, `TefStdCall.cs`, `TefCdecl.cs`, `Manager.cs`, `Interfaces/ILibrary.cs` | Contrato das 13 funções nativas; uma implementação por convenção de chamada | `ILibrary`, `TefLibrary` e `Manager` são `public`; `TefStdCall`/`TefCdecl` são `internal` |
| Núcleo nativo | `Core/VipSafeHandle.cs`, `Core/VipLPStr.cs` | Carga da DLL, cache de delegates, tradução de exceções; marshaler de `char*` de retorno (UTF-8) | `public` |
| JSON | `Core/JsonContractResolver.cs`, `Extensions/JsonExtensions.cs` | Newtonsoft com camelCase, `NullValueHandling.Ignore`, cultura `pt-BR`, setters privados graváveis | resolver `public`, extensões `internal` |
| Utilitários | `Exceptions/Guard.cs`, `Exceptions/VipException.cs`, `Extensions/*` | Guard clauses, exceção do domínio, extensões de string/objeto/enum/evento | `Guard`/`VipException` `public`; extensões `internal` |

## 3. Ciclo de vida do `TefService` **[código]**

1. `new TefService()`: `Configuracao` com valores padrão, `ModeloLib = StdCall`, `CaminhoLib = .\E1_Tef01.dll`, `Timeout = 240`.
2. Ajustes de `Configuracao`, `ModeloLib`, `CaminhoLib` e `Timeout`. `ModeloLib` e `CaminhoLib` lançam `VipException` se `Ativo == true`.
3. `Ativar()`:
   - `ResolverCaminhoLib()` obtém o caminho absoluto da DLL:
     - caminho absoluto é usado como informado (ex.: instalação Elgin `C:\Elgin\TEF\E1_Tef01.dll`);
     - nome ou caminho relativo é procurado 1º na pasta do executável (`AppContext.BaseDirectory`) e 2º, por compatibilidade, no diretório de trabalho.
   - Se não encontrar, `Guard.Against` lança **`InvalidOperationException`** (não `VipException`) com os locais verificados.
   - Em seguida chama `Manager.GetLibrary(modelo, Configuracao, caminhoResolvido, Encoding.UTF8)` e define `Ativo = true`.
   - A propriedade `CaminhoLib` continua devolvendo o valor informado. `ILibrary.CaminhoLib` recebe o caminho resolvido.
4. `ConfigurarDados()`: `SetClientTCP(ip, porta)` (retorno ignorado) e depois `ConfigurarDadosPDV(...)`, que é o único retorno avaliado.
   - Pela documentação oficial, isso persiste `e1_tef_configs.json`. Basta chamar uma vez por instalação ou quando os dados mudarem, já que as operações chamam `IniciarOperacaoTEF("{}")`, que lê o arquivo **[oficial]**.
   - Sem o arquivo e sem essa chamada no carregamento atual da DLL, `IniciarOperacaoTEF` não tem os dados do PDV.
5. Operações (`RealizarPagamento` / `RealizarPagamentoPIX` / `RealizarAdm`).
6. `Desativar()` / `Dispose()`: descartam o `ILibrary`. O `ReleaseHandle` **não** chama `FreeLibrary`: o unload é "lazy" por decisão registrada no código e no commit `a05978f`. A DLL permanece carregada no processo.

Todos os métodos públicos de operação exigem `Ativo` (via `Guard.Against<VipException>(Inativo, ...)`), exceto `CancelarOperacaoTEF`.

## 4. Fluxo de uma transação **[código]**

Comum a pagamento, PIX e ADM (`TefService.RealizarPagamento`, `RealizarPagamentoPIX`, `RealizarAdm`):

```
IniciarOperacaoTEF("{}")                       → BaseResponse<IniciarOperacaoResponse> (obtém Tef.Sequencial)
  └ falha (Retorno=false) → retorna erro (código = Tef.Retorno ou 9)
Realizar{Pagamento|Pix|Adm}TEF(payloadInicial, novaTransacao=true)
  └ ColetaRetorno nulo ou "9" → (se nulo, FinalizarOperacaoTEF) → retorna erro
ChamarFluxoPagamento(tipoFluxo, codigoOperacao, fluxoRequest[, ctsToken])   ← loop de coleta
  repete enquanto fluxoRequest.ColetaRetorno != null:
    se cancelado (token ou CancelarOperacaoTEF) → ColetaRetorno = "9"
    Realizar*TEF(fluxoRequest serializado, novaTransacao=false)
    PIX e resposta contém "QRCODE" → OnExibirQrCodePix
    resposta nula ou ColetaRetorno=="9" → sai
    próximo fluxoRequest = ObterNovoFluxoRequest(resposta)   ← preenche automático ou OnReceberInformacao
    próximo nulo → sai; próximo com "9" (operador recusou a coleta) → é enviado na volta seguinte
    após enviar "9": sai se a coleta encerrou (tef ausente, tef.retorno presente ou coleta_retorno ≠ "0");
                     senão reenvia "9" sem nova coleta (máx. 3 envios)
  última resposta → BaseResponse<TransacaoResponse>
Tef.Retorno == "0" (PodeConfirmar) → ConfirmarOperacaoTEF(sequencial, Confirmar=1)
FinalizarOperacaoTEF(1)        ← no finally: sempre que o IniciarOperacaoTEF teve sucesso (inclusive 1ª resposta
                                 "9", erro de negócio e exceção de handler); nunca se o Iniciar falhou
(pagamento e PIX) Tef.RemoverPontuacaoCnpjCredenciadora()
```

O fluxo de referência da Elgin está em [`elgin-e1-tef/06-descricao-completa-fluxo.md`](elgin-e1-tef/06-descricao-completa-fluxo.md) e no fluxograma transcrito em [`elgin-e1-tef/08-fluxograma-transcricao.md`](elgin-e1-tef/08-fluxograma-transcricao.md). As divergências estão na §10.

### Payloads iniciais (serializados em camelCase, nulos omitidos)

| Operação | Função nativa | Campos |
|---|---|---|
| Pagamento | `RealizarPagamentoTEF(codigoOperacao, json, true)` | `sequencial`, `valorTotal` (centavos, só dígitos), `numeroParcelas` (se > 1), `tipoFinanciamento` (`"Estabelecimento"` se crédito parcelado), `formaPagamento` (`"Parcelado"`/`"A vista"`, apenas crédito) |
| PIX | `RealizarPixTEF(json, true)` | `sequencial`, `valorTotal` |
| ADM | `RealizarAdmTEF(codigoOperacao, json, true)` | `sequencial`, `admUsuario`, `admSenha` |

`codigoOperacao` = valor numérico de `TipoOperacao` (0 Nenhum, 1 Crédito, 2 Débito, 3 Voucher, 4 Frota, 5 PrivateLabel) ou `TipoOperacaoAdm` (0 Nenhum, 1 Cancelamento, 2 Pendência, 3 Reimpressão). **Esses valores fazem parte do protocolo com a DLL e não podem ser renumerados.**

### Preenchimento automático no loop (`ObterNovoFluxoRequest`)

Só ocorre quando a DLL envia `automacao_coleta_opcao` ou `automacao_coleta_tipo`. A decisão é por `automacao_coleta_palavra_chave` (minúsculo):

| Palavra-chave | Valor enviado |
|---|---|
| `transacao_pagamento`, `formapagamento` | `"Parcelado"` se parcelas > 1, senão `"A vista"` |
| `transacao_parcela`, `numeroparcelas` | quantidade de parcelas |
| `tipofinanciamento` | `"Estabelecimento"` |
| `transacao_data` | `DataTransacao` (`dd/MM/yyyy`) ou evento |
| `transacao_nsu`, `nsutransacao` | `NsuTransacao` ou evento |
| `transacao_valor`, `valortotal` | `ValorTransacaoFormatado` (do ADM) ou evento |
| `terminal` | sempre evento; `""` é enviado como resposta vazia (ID do terminal em branco na ativação); `null` → `ColetaRetorno = "9"` |
| demais | evento; `null` ou `""` → `ColetaRetorno = "9"` (aborta) |

"Evento" = `OnReceberInformacao` é disparado e o valor lido em seguida de `InformacaoColeta`. Nas linhas com "ou evento", o evento só ocorre quando o dado não veio do request; a resposta segue a regra de "demais". Contrato de `InformacaoColeta`: `null` = operador cancelou; `""` = resposta vazia confirmada (só aceita em `terminal`).

### Contrato JSON com a DLL **[oficial]**

Referências: `elgin-e1-tef/02-api.md`, `05-descricao-das-chaves.md` e `07-funcoes.md`.

- **Envelope de resposta:** `{ "codigo": int, "mensagem": string, "tef": { ... } }`.
  - `codigo` é o resultado da **chamada da função** (0 = sucesso) e está sempre presente.
  - `tef` só vem **em caso de sucesso**.
  - A biblioteca mapeia o envelope em `BaseResponse`/`BaseResponse<T>` via `JsonContractResolver` (camelCase + setters privados graváveis).
- **`tef.retorno` (string)** é o resultado da **transação**: `"0"` = sucesso com confirmação necessária, `"1"` = sucesso sem confirmação, `"2"`–`"9"` = erros (tabela em `05-descricao-das-chaves.md`). A chave fica **ausente durante a coleta**. A biblioteca expõe esse valor em `TransacaoResponse.CodigoRetorno`/`DescricaoRetorno`. `BaseResponse.Codigo` continua sendo o resultado da chamada (TD-25).
- **Chaves de coleta recebidas:** `automacao_coleta_retorno` (0 = segue; ≠ 0 = erro e fim), `automacao_coleta_sequencial`, `automacao_coleta_palavra_chave`, `automacao_coleta_tipo` (`*` não exibível, `A`, `D`, `N`, `X`), `automacao_coleta_opcao` (opções separadas por `;`), `automacao_coleta_mascara`, `automacao_coleta_timeout` e `mensagemResultado`. As duas penúltimas não são lidas pela biblioteca (TD-26).
- **Chaves de coleta enviadas:** `automacao_coleta_sequencial` (eco do recebido), `automacao_coleta_retorno` (`0` continua, `9` cancela) e `automacao_coleta_informacao` (obrigatória quando veio `automacao_coleta_tipo`).
- **Campos de `TransacaoResponse`:** lidos em camelCase (`cnpjCredenciadora`, `nsuTransacao`, `comprovanteDiferenciadoLoja`, ...). Os comprovantes usam CR/LF entre linhas.
- **QR Code PIX:** `mensagemResultado` no formato `QRCODE;[hex];[infoComplementaresEmBase64]`. O índice 1 (hex do PNG) é convertido para `byte[]` em `ExibirQrCodePixEventArgs.Map`.
- **Valor:** o payload inicial usa centavos sem separador (`"1000"` = R$ 10,00), como faz a biblioteca. Na coleta, a máscara monetária padrão é `.##` (TD-24).

## 5. Modelo de threads e eventos **[código]**

- Todas as operações são **síncronas e bloqueantes** (chamadas nativas e loop). A app consumidora deve chamá-las fora da UI thread (a Demo executa todas as operações em `Task.Run`, via `frmPrincipal.ExecutarAsync`).
- Eventos são disparados **sincronamente na thread que chamou a operação** (`EventHandlerExtensions.Raise` → `handler?.Invoke`).
- `OnReceberInformacao` é um contrato síncrono: o handler deve atribuir `TefService.InformacaoColeta` **antes de retornar**, porque a lib lê a propriedade logo após o `Raise`. Em WinForms isso exige `Invoke` (síncrono), não `BeginInvoke`.
- `CancelarOperacaoTEF()` só marca uma flag (`_cancelarTransacao`). O cancelamento é aplicado na próxima iteração do loop, ou seja, depois que a chamada nativa em curso retornar.
- `Timeout` (segundos) só é usado no PIX, via `CancellationTokenSource`, e segue a mesma regra: é verificado entre iterações.
- `TefService` guarda estado de transação em campos (`_fluxoRequest`, `_parcelasPagamento`, `_dataTransacao`, ...). **Não é thread-safe**: uma transação por instância por vez **[inferido: uso previsto de uma instância por PDV]**.

## 6. Tratamento de erros **[código]**

Há duas estratégias:

1. **Exceções** para uso incorreto ou falha de infraestrutura:
   - `VipException` (deriva de `ApplicationException`) para componente inativo, propriedade alterada com componente ativo e erro de carga da DLL.
   - `InvalidOperationException` quando o arquivo da DLL não existe (em `Ativar`).
   - `ArgumentNullException` quando a função não é encontrada na DLL (`GetMethod`).
   - Exceções nativas em `ExecuteMethod` são encapsuladas em `VipException` (`[HandleProcessCorruptedStateExceptions]` tem efeito apenas no .NET Framework).
2. **Retorno tipado** para resultados de negócio: `BaseResponse.Codigo`, `Retorno` (`Codigo` 0 ou 1), `Mensagem`, `SetarErro(...)`.
   - `Codigo` recebe o `codigo` da API. Quando a transação falha, vira `9`.
   - O código específico da transação (`tef.retorno`, tabela 0–9) está em `response.Tef.CodigoRetorno`/`DescricaoRetorno` (TD-25).
   - Erros de fluxo **não** lançam exceção e chegam como `Retorno == false`. Os caminhos de erro são null-safe (TD-01 e TD-02 resolvidos).
   - Exceções lançadas pelos handlers do consumidor sobem, mas a operação é finalizada no `finally`.
   - `OnMensagemRetorno` traz a mensagem da DLL de cada chamada, disparado uma vez por resposta.

Não há logging. A observabilidade é feita pelos eventos `OnMensagemRetorno` (código/descrição de cada retorno da DLL), `OnMensagemUsuario` e `AguardandoComandoChanged`.

## 7. Interop nativo **[código]**

- `Manager.GetLibrary` escolhe `TefStdCall` (padrão) ou `TefCdecl` conforme `ModeloLib`. As duas classes são **espelhos**: mesmos 13 delegates, mesmos nomes de export, mudando só `CallingConvention`. Toda alteração de assinatura precisa ser feita nas duas.
- **Carga no Windows** (`VipSafeHandle.LibLoader.LoadLibrary`):
  - Caminho absoluto usa `LoadLibraryExW(..., LOAD_WITH_ALTERED_SEARCH_PATH)`, para que as dependências **estáticas** da DLL sejam procuradas na pasta da própria DLL. A `E1_Tef01.dll` instalada importa `Qt5Core`, `Qt5Network`, `Qt5Xml`, `libgcc_s_dw2-1` e `libstdc++-6`.
  - Caminho relativo continua usando `LoadLibraryW`.
  - Validado em 2026-12-15 com `C:\Elgin\TEF\E1_Tef01.dll` (v04.06.00): `LoadLibraryW` falha com erro 126 e `LoadLibraryExW` com o flag carrega.
- A DLL da Elgin é **32 bits** (`pei-i386`): o processo consumidor precisa rodar em x86.
- Parâmetros `string` usam `[MarshalAs(UnmanagedType.LPStr)]`, ou seja, ANSI na code page do sistema no Windows. Retornos `char*` usam o `VipLPStr`, que decodifica em **UTF-8** e não libera a memória nativa (presume-se que ela pertence à DLL). **[a confirmar]** qual encoding a E1_Tef01 espera e devolve.
- O parâmetro `Encoding` passado a `TefLibrary` e os helpers `FromEncoding`/`ToEncoding` **não são usados** em nenhum ponto.
- Funções declaradas mas não usadas por `TefService`: `RecuperarOperacaoTEF`, `RealizarColetaPinPad`, `ConfirmarCapturaPinPad`.
- `LibLoader` tem ramos para Linux/macOS (`dlopen`). Os padrões da biblioteca (DLL `.dll`, caminho `.\`) são de Windows, mas a API TEF Elgin também atende Linux **[oficial]**, o que dá respaldo ao ramo Linux. A convenção de chamada não é documentada pela Elgin; o uso de `Cdecl` por consumidores segue **[a confirmar]**.
- A documentação oficial não especifica o encoding das strings **[a confirmar em homologação]**.
- Delegates ficam em cache por nome em um `Dictionary` (não thread-safe).

## 8. Contratos que precisam ser preservados

- **API pública do pacote NuGet**, incluindo os tipos "técnicos" que hoje são `public`: `Manager`, `TefLibrary`, `ILibrary`, `VipSafeHandle`, `VipLPStr`, `JsonContractResolver`, `Guard`, `VipException`, `IBaseResponse`. Reduzir visibilidade é *breaking change*.
- Nomes em português de tipos, membros, enums e eventos.
- Valores numéricos de `TipoOperacao`, `TipoOperacaoAdm` e `TipoAcao` (protocolo com a DLL).
- Nomes de export nativos e as assinaturas dos delegates.
- Nomes JSON (`[JsonProperty]` e camelCase implícito) e o formato de valor em centavos sem separadores.
- Semântica de `Retorno`, `PodeConfirmar` e `PodeFinalizar` e a tabela de códigos de `BaseResponse.DescricaoRetorno`.
- Contrato síncrono de `OnReceberInformacao` + `InformacaoColeta`.
- Unload lazy da DLL (não chamar `FreeLibrary`).

## 9. Componentes críticos e áreas de maior risco

| Área | Motivo |
|---|---|
| `TefService.ChamarFluxoPagamento` / `ObterNovoFluxoRequest` | Envolve dinheiro: erro pode gerar transação aprovada não confirmada, dupla cobrança ou pendência. Sem testes automatizados. |
| Confirmação/finalização (`ConfirmarOperacaoTEF`, `FinalizarOperacaoTEF`) | Ordem e condições definem se a transação é efetivada ou desfeita. |
| `Services/TefStdCall.cs` ↔ `TefCdecl.cs` | Duplicação manual; divergência gera crash nativo ou corrupção de pilha. |
| `Core/VipLPStr.cs`, `Core/VipSafeHandle.cs` | Memória nativa, encoding e ciclo de vida da DLL. |
| Formatação de valores (`ToString("N").OnlyNumbers()`) | Depende da cultura corrente ter 2 casas decimais. |
| Estado entre transações (campos do `TefService`) | Valores residuais podem vazar para a transação seguinte (ver TECHNICAL_DEBT). |

Riscos detalhados, impacto e abordagem sugerida: [`TECHNICAL_DEBT.md`](TECHNICAL_DEBT.md).

## 10. Aderência ao protocolo oficial

Comparação entre o fluxo de referência da Elgin (`elgin-e1-tef/06-descricao-completa-fluxo.md`, `08-fluxograma-transcricao.md`) e a biblioteca.

| Etapa | Oficial | Biblioteca | Situação |
|---|---|---|---|
| Configuração | `SetClientTCP` + `ConfigurarDadosPDV` uma vez; persistem `e1_tef_configs.json` | `ConfigurarDados()` sob demanda do consumidor | Aderente |
| Iniciar | `IniciarOperacaoTEF`; erro se `tef.retorno` nulo ou ≠ 1 | Checa só `codigo` (0/1) | Divergente (TD-27) |
| Sequencial | Incrementar o `tef.sequencial` devolvido antes de `Realizar*(…, true)` | Usa o mesmo valor, sem incremento | Divergente, a confirmar (TD-27) |
| Payload inicial | Opcional; `valorTotal` > 0 quando informado | Envia `""` se valor ≤ 0 | Divergente (TD-21) |
| Fim da coleta | `tef.retorno` presente ou `automacao_coleta_retorno` ≠ 0 | `automacao_coleta_retorno` nulo ou `"9"`; após envio de cancelamento, usa o critério oficial | Parcial (TD-23) |
| Cancelar coleta | Enviar `automacao_coleta_retorno = 9` | Envia em todos os casos (recusa da coleta, cancelamento manual, timeout) e encerra pelo critério oficial | Aderente; validado em homologação (TD-05) |
| Dado a coletar | `automacao_coleta_tipo` presente → enviar `automacao_coleta_informacao`; opções via `automacao_coleta_opcao` | Igual, mais preenchimento automático por palavra-chave | Aderente (sem máscara/oculto: TD-26) |
| Verificar retorno | `tef.retorno` 0/1 = sucesso; demais = erro | `PodeConfirmar`/`PodeFinalizar`/`HouveErro`; código real em `Tef.CodigoRetorno` (`BaseResponse.Codigo` vira 9 em erro) | Aderente (TD-25, opção aditiva) |
| Confirmar | `ConfirmarOperacaoTEF(sequencial, 1)` se `retorno = 0`; checar o retorno | Chama corretamente; ignora o retorno | Divergente (TD-03) |
| Finalizar | `FinalizarOperacaoTEF(1)`; repetir se `tef.retorno` nulo ou ≠ 1 | Chama uma vez, sempre (`finally`); ignora o retorno, sem repetição | Parcial (TD-27) |
| Recuperação | `RecuperarOperacaoTEF` + Confirmar, ou ADM Pendências (código 2, recomendado) | Só ADM Pendências (`TipoOperacaoAdm.Pendencia`) | Parcial (oportunidade) |
