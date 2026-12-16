# Débito técnico e pontos de atenção — Vip.ElginTEF

> Levantamento da Fase 0 (2026-12-14), commit `2e453ae`, conciliado com a documentação oficial Elgin v3.14.10 (`docs/elgin-e1-tef/`). Linhas referem-se a esse commit e podem ter mudado.
> **Nada aqui foi corrigido**. Cada item exige decisão antes de mexer e, no fluxo TEF, validação manual com DLL de homologação.
> Severidade: **Alta** (dinheiro/consistência da transação) · **Média** (falha visível ou comportamento incorreto) · **Baixa** (manutenção/higiene).
> Evidência:
> - **[código]** lido e comprovado no código;
> - **[oficial]** comprovado na documentação Elgin (arquivo citado em `docs/elgin-e1-tef/`);
> - **[inferido]** deduzido, não executado;
> - **[a confirmar]** depende de teste em homologação ou de decisão humana.

## Alta

### TD-01 — Erro de início de pagamento/PIX pode retornar `Retorno == true` [código] [oficial] — **resolvido em 2026-12-16**
- **Resolvido:** o código do erro agora usa `ToInt(9)`, então `null` não vira mais 0/`Retorno == true`. A falha de `IniciarOperacao` com `tef` nulo é tratada e a mensagem inclui o texto da DLL.
- **Onde:** `TefService.RealizarPagamento` (L217–225) e `RealizarPagamentoPIX` (L271–279).
- **Problema:**
  - Quando a primeira resposta da DLL não traz `automacao_coleta_retorno`, o código monta o erro com `ColetaRetorno.ToInt()` sem valor padrão.
  - `StringExtensions.ToInt(null)` devolve `0`. `SetarErro(0, ...)` define `Codigo = 0`, e `BaseResponse.Retorno` passa a ser `true` ("Sucesso, confirmação necessária"), com `Tef == null`.
  - O mesmo método `ToInt` devolve o padrão também para a string `"0"`.
- **Evidência oficial:** o objeto `tef` "é retornado somente em casos de sucesso" (`07-funcoes.md`, retorno das funções). Portanto, `Tef == null` acontece em todo erro de API (`codigo != 0`), e esse caminho é atingível em produção.
- **Impacto:** o consumidor interpreta uma falha como sucesso e, ao acessar `response.Tef`, recebe `NullReferenceException`. A Demo antiga fazia exatamente isso. A atual trata `Tef` nulo, mas exibe o resultado como sucesso.
- **Abordagem:** usar `ToInt(9)` como já faz `RealizarAdm` (L341). Revisar todos os `SetarErro` com código derivado.

### TD-02 — Null-safety incompleta nos caminhos de erro das operações [código] [oficial] — **resolvido em 2026-12-16**
- **Resolvido:** os três `Realizar*` ficaram null-safe. Depois de um `IniciarOperacao` bem-sucedido, o restante roda em `try/finally`, que finaliza sempre: inclusive com o 1º retorno `"9"` e com exceções de handlers do consumidor, que continuam subindo. `ChamarFluxoPagamento` também reseta o estado num `finally`. No `finally`, a finalização usa `FinalizarOperacaoTEFSemExcecao`: uma falha ao finalizar é informada via `OnMensagemUsuario` e não mascara a exceção original nem descarta a resposta de uma transação já confirmada.
- **Onde:** `TefService.cs`
  - L217/219 e L271/273: `pagamentoCommand.Tef.ColetaRetorno` sem `?.`, avaliado mesmo quando `pagamentoCommand` é nulo.
  - L334/336: `admCommand.Tef.ColetaRetorno`, sem `?.` em `Tef`. L339/341 usam `admCommand?.Tef...`, com `?.` só em `admCommand`.
  - L235–237, L290–292 e L352–354: `response.Tef.IsNull()` seguido de `response.Tef.MensagemResultado`. A L292 acessa `.Contains` em `MensagemResultado` possivelmente nulo.
  - L432–433 (loop PIX): `fluxoCommand.Tef.MensagemResultado` é lido **antes** da checagem `fluxoCommand.IsNull()` da L435.
  - L197, L260 e L324: quando `IniciarOperacaoTEF` falha (`codigo != 0`), `operacao.Tef` é nulo e `operacao.Tef.Retorno` lança NRE no próprio caminho de erro.
- **Casos relacionados, sem NRE:**
  - Quando a 1ª resposta traz `ColetaRetorno == "9"` (L217–226, L271–280, L334–343), retorna erro **sem** `FinalizarOperacaoTEF`, embora `IniciarOperacao` já tenha aberto a conexão.
  - Handlers do consumidor (`OnMensagemUsuario`, `OnReceberInformacao`, `OnExibirQrCodePix`) rodam síncronos e sem `try/catch` dentro do loop. Uma exceção neles também aborta o fluxo.
- **Evidência oficial:**
  - `Tef` vem nulo em todo erro de API (`07-funcoes.md`), o que torna esses caminhos reais.
  - `FinalizarOperacaoTEF` "finaliza a conexão com o ElginTEF" aberta por `IniciarOperacaoTEF`. O fluxo `[Iniciar, Realizar, Confirmar, Finalizar]` por operação é um dos padrões suportados (`01-fluxo-da-operacao.md`, `07-funcoes.md`).
  - Finalizar sempre que `IniciarOperacao` teve sucesso é, portanto, coerente com o protocolo.
- **Impacto:** a exceção sai da operação **antes de `FinalizarOperacaoTEF`**, o que deixa a conexão/operação aberta na DLL. O commit `185dd27` corrigiu o padrão de null-safety apenas em parte de `ChamarFluxoPagamento`.
- **Abordagem:** aplicar o mesmo padrão de `185dd27` (`?.` + código 9) e garantir `FinalizarOperacaoTEF` em `try/finally` após `IniciarOperacao` bem-sucedido.

### TD-03 — Resultado de `ConfirmarOperacaoTEF` é ignorado [código] [oficial]
- **Onde:** `TefService.ConfirmarOperacaoTEF` (L381–385) e chamadas em L242, L298 e L359.
- **Problema:** o retorno da confirmação é descartado e a resposta entregue ao consumidor continua sendo a da transação.
- **Evidência oficial (`07-funcoes.md`):**
  - `ConfirmarOperacaoTEF(id, acao)` devolve o envelope padrão `{codigo, mensagem, tef}`, com `tef` só em sucesso.
  - Se a confirmação não se completar (queda de conexão etc.), há dois caminhos para resolver a operação:
    - `RecuperarOperacaoTEF()` + `ConfirmarOperacaoTEF()`, imediatamente;
    - ADM **Pendências**: `IniciarOperacaoTEF()` + `RealizarAdmTEF(2, ...)`, que é a forma recomendada.
- **Impacto:** se a confirmação falhar, o PDV pode registrar como paga uma transação que ficará pendente ou será desfeita.
- **Abordagem:** desserializar o retorno da confirmação e, em falha (`codigo != 0` ou `tef.retorno` fora de 0/1), refletir no `BaseResponse` sem mudar o contrato. Uma opção é uma propriedade nova e aditiva indicando "confirmação falhou / pendência". Documentar ao consumidor o tratamento via ADM Pendências.

### TD-04 — Estado residual entre transações na mesma instância [código] — **resolvido em 2026-12-16**
- **Resolvido:** `LimparDadosOperacao()` roda no início de cada `Realizar*`. `InformacaoColeta` é zerada antes de cada `OnReceberInformacao`; sem resposta, a coleta é cancelada.
- **Onde:** campos `_parcelasPagamento`, `_dataTransacao`, `_nsuTransacao`, `_valorTransacao` e a propriedade `InformacaoColeta` em `TefService`.
- **Problema:**
  - `RealizarPagamento` só define `_parcelasPagamento`.
  - `RealizarAdm` só define os campos de ADM.
  - `RealizarPagamentoPIX` não define nenhum.
  - `InformacaoColeta` não é limpo antes de `OnReceberInformacao`. Se não houver handler, ou se ele não atribuir valor, o valor da coleta anterior é reenviado.
- **Impacto:** dado de uma operação anterior pode responder a uma coleta da operação atual. Exemplo: o valor de um cancelamento ADM respondendo `valortotal` num pagamento posterior.
- **Abordagem:** zerar todos esses campos no início de cada operação e atribuir `InformacaoColeta = null` antes do `Raise`.

### TD-05 — Saída do loop sem avisar a DLL quando a coleta é abortada [código] [oficial] — **corrigido e validado em homologação em 2026-12-16**
- **Correção:**
  - A coleta recusada pelo operador (`ColetaRetorno = "9"`) agora é **enviada** à DLL na próxima iteração.
  - Depois de qualquer envio de `"9"` (recusa, `CancelarOperacaoTEF` ou timeout), o loop sai quando a coleta termina pelo critério oficial (`tef` ausente, `tef.retorno` presente ou `automacao_coleta_retorno` ≠ `"0"`).
  - Se a DLL ainda pedir dados, o `"9"` é reenviado sem abrir nova coleta, com no máximo 3 envios.
  - O critério de fim do TD-23 passou a ser aplicado após o cancelamento; o caminho normal segue como antes.
  - Em 2026-12-16, o teste em homologação (ADM "Nenhum", cancelando a coleta "Data Transacao Original") mostrou que só o ramo `default` de `ObterNovoFluxoRequest` transformava resposta vazia em `"9"`. As palavras-chave `transacao_data`, `transacao_nsu` e `transacao_valor` enviavam o campo vazio com `"0"`, e a DLL encerrava com "Informação não coletada". Agora toda pergunta ao operador passa pela função local `ColetarDoOperador`: resposta `null` ou vazia gera `"9"`.
  - **Exceção `terminal` (regressão corrigida em 2026-12-16):** a primeira versão da correção também tratou `terminal` como bug e removeu o `case` criado em `0e61fcf`. Com isso, a ativação deixou de aceitar o ID do terminal vazio (a Elgin orienta deixar em branco e teclar Enter): a resposta vazia virava `"9"`. Agora o contrato de `InformacaoColeta` distingue `null` (operador cancelou → `"9"`) de `""` (resposta vazia confirmada). Só `terminal` usa essa distinção: `""` é enviado como campo vazio com `"0"` e `null` cancela. As demais perguntas mantêm `null` ou `""` → `"9"`. **Validado em homologação em 2026-12-16:** ativação com ID vazio + Enter; cancelamento do diálogo nessa pergunta; ADM "Nenhum" cancelando "Data Transacao Original"; crédito parcelado e PIX sem mudança.
- **Onde (antes da correção):** `TefService.ChamarFluxoPagamento` (L438–443).
- **Problema:** quando `ObterNovoFluxoRequest` devolve `ColetaRetorno = "9"` (operador não informou dado), o loop faz `break` **sem enviar** o `"9"` à DLL. No cancelamento manual/timeout, o `"9"` é enviado. A última resposta, que era um pedido de coleta, é desserializada como `TransacaoResponse`.
- **Evidência oficial:** "caso o usuário queira cancelar a operação, apenas alterar o valor da chave `automacao_coleta_retorno` para '9'" e enviar o payload na próxima chamada da função da operação (`06-descricao-completa-fluxo.md` §2.2.3.4–5; `02-api.md`: "se 9, indica que a coleta / operação deve ser cancelada").
- **Impacto:** a DLL não recebe o cancelamento da coleta e o resultado final entregue ao consumidor é um pedido de coleta, não um resultado de transação.
- **Abordagem:** enviar o payload com `automacao_coleta_retorno = "9"` (mesmo `automacao_coleta_sequencial`) e só então sair, como no ramo de cancelamento manual.

### TD-23 — Critério de fim da coleta diverge do protocolo oficial [código] [oficial] [a confirmar]
- **Onde:** `TefService.ChamarFluxoPagamento` (L413, L435, L438–439) e `ObterNovoFluxoRequest` (L467–471). `FluxoResponse` não mapeia a chave `retorno`.
- **Oficial (`02-api.md`, `06-descricao-completa-fluxo.md`, `05-descricao-das-chaves.md`):**
  - A coleta termina quando a chave `tef.retorno` é retornada **ou** quando `automacao_coleta_retorno` é **diferente de 0** (erro e fim da operação).
  - No envio, a automação só deve mandar `0` (continuar) ou `9` (cancelar).
  - `automacao_coleta_retorno` "estará presente em todas as mensagens".
- **Biblioteca:**
  - O loop continua enquanto `ColetaRetorno != null` e só para ao receber `"9"`.
  - Qualquer outro código de erro de coleta (ex.: `"5"`) é copiado para o próximo payload e reenviado à DLL, um valor que o protocolo não prevê no envio.
  - A presença de `tef.retorno` não é verificada.
- **Impacto:**
  - Erros de coleta diferentes de `9` geram uma chamada extra com payload inválido.
  - Se a mensagem final trouxer `retorno` junto com `automacao_coleta_retorno = "0"`, o loop chamaria a DLL de novo após o término. **[a confirmar]** em homologação; o uso atual sugere que a mensagem final vem sem as chaves de coleta.
- **Abordagem:** encerrar o loop quando `tef.retorno` estiver presente ou `automacao_coleta_retorno != "0"`. No payload, enviar sempre `"0"` ou `"9"`, nunca ecoar o código recebido.
- **Parcial (2026-12-16):** `FluxoResponse` agora mapeia `retorno`, e o critério oficial (`TefService.ColetaEncerrada`) é usado após o envio de cancelamento (TD-05). No caminho normal da coleta ainda não é aplicado.

### TD-27 — Verificações e sequencial do fluxograma oficial não seguidos [código] [oficial] [a confirmar]
- **Oficial (fluxograma; `08-fluxograma-transcricao.md`, conferido na imagem original):**
  1. após `IniciarOperacaoTEF()`, considerar erro quando `tef.retorno` for nulo ou ≠ `1`;
  2. antes de `Realizar*TEF(..., true)`, **incrementar** o `tef.sequencial` devolvido (`jsonRet[tef.sequencial]++`) e enviá-lo no payload;
  3. após `ConfirmarOperacaoTEF`, erro se `tef.retorno` for nulo ou ≠ `1`;
  4. após `FinalizarOperacaoTEF(1)`, se `tef.retorno` for nulo ou ≠ `1`, chamar `FinalizarOperacaoTEF(1)` novamente.
- **Biblioteca:**
  1. `IniciarOperacao` só verifica `BaseResponse.Retorno` (o `codigo` da API ser 0 ou 1), não `tef.retorno` (`TefService` L192–193, L255–256, L319–320);
  2. envia `operacao.Tef.Sequencial` **sem incrementar** (L205, L267, L330);
  3. ignora o retorno da confirmação (TD-03);
  4. ignora o retorno de `FinalizarOperacaoTEF` (L387–391).
- **Impacto:**
  - Pelo dicionário oficial, um sequencial "menor ou igual ao último utilizado" recebe `retorno = "2"` (sequencial inválido) e o próximo válido (`05-descricao-das-chaves.md`).
  - Como a biblioteca está em uso, a DLL provavelmente aceita o mesmo sequencial do `IniciarOperacaoTEF` **[inferido]**. Mesmo assim, é um desvio do fluxo de referência.
  - Falhas em Iniciar, Confirmar e Finalizar passam despercebidas.
- **Abordagem:**
  1. validar em homologação o comportamento com e sem incremento;
  2. alinhar ao fluxograma (incremento e verificações de `tef.retorno`);
  3. tratar o retorno do Finalizar com uma nova tentativa, como no fluxo oficial.

### TD-28 — Variante da DLL com exports decorados não é suportada [código] [a confirmar]
- **Onde:** `VipSafeHandle.GetMethod` (`GetProcAddress` com o nome sem decoração, ex.: `"GetProdutoTef"`).
- **Evidência (2026-12-15, `objdump`):**
  - `src/Vip.ElginTEF.Demo/bin/Release/E1_Tef_hml.dll` (885 KB, 2026-09-09, cópia local não versionada) exporta os nomes **decorados** do stdcall (`GetProdutoTef@0`, `SetClientTCP@8`, ...) e tem funções a mais (`IniciarOperacaoTEF2`, `ResolverPendencia`, `RealizarVendaPix`...). Com ela, `Ativar()` funciona, mas toda chamada falha com "Função não encontrada".
  - A instalação oficial em `C:\Elgin\TEF\` (`E1_Tef01.dll`/`E1_Tef.dll` v04.06.00, 2026-11-13, cerca de 10 MB) exporta os nomes **sem** decoração e funciona.
- **Impacto:** se a Elgin passar a distribuir essa variante, a biblioteca para de funcionar.
- **Abordagem:** confirmar a origem dessa DLL (pendência I). Se for necessário suportá-la, `GetMethod` pode tentar o nome decorado (`Nome@<bytes de parâmetros>`) como alternativa, sem alterar a API.

## Média

### TD-06 — `GetProdutoTef` em modo `Cdecl` declara marshaler customizado em retorno `int` [inferido] [oficial]
- **Onde:** `Services/TefCdecl.cs` L14–16 (a versão `TefStdCall.cs` L14–15 não tem o atributo).
- **Evidência oficial:** a assinatura é `int GetProdutoTef()` (`07-funcoes.md`).
- **Impacto:** `CustomMarshaler` só é válido para tipos de referência, então espera-se `MarshalDirectiveException` em `ObterProdutoTEF()` com `ModeloLib.Cdecl`. A Demo fixa `ModeloLib.StdCall` e por isso não exercita esse caminho. Não foi executado.
- **Abordagem:** remover o `[return: MarshalAs(...)]` do delegate Cdecl, espelhando o StdCall.

### TD-07 — `ExibirQrCodePixEventArgs.Map` pode lançar dentro do loop [código] [oficial] — **resolvido em 2026-12-16**
- **Resolvido:** `Map` aceita entrada nula ou inválida e devolve `QrCode = null` sem lançar.
- **Onde:** `Events/ExibirQrCodePixEventArgs.cs` L28: `if (retorno.Length > 0) qrCode = retorno[1];`.
- **Evidência oficial:** o formato é `QRCODE;[dadosEmHexadecimal];[infoComplementaresEmBase64]`, e o índice 1 gera a imagem (`07-funcoes.md`, `RealizarPixTEF`). O índice usado está correto; falta proteção.
- **Impacto:** `IndexOutOfRangeException` se a mensagem não tiver `;`, ou `FormatException`/`ArgumentOutOfRange` se o hex for inválido ou tiver tamanho ímpar. A exceção interrompe o PIX sem `FinalizarOperacaoTEF`.
- **Abordagem:** `Length > 1` e conversão protegida, com `QrCode` nulo em caso de falha (a Demo já trata `QrCode` nulo).

### TD-08 — `MensagemUsuarioEventArgs.Novo(null)` lança NRE [código] — **resolvido em 2026-12-16**
- **Resolvido:** `Novo(null)` não lança.
- **Onde:** `Events/MensagemUsuarioEventArgs.cs` L27 (`mensagem.Contains`). É chamado com `...?.Tef.MensagemResultado`, que pode ser nulo (ex.: `TefService` L228, L282, L441, L445).
- **Abordagem:** tratar nulo antes do `Contains`. O construtor já usa `TrimVip()`, que aceita nulo.

### TD-09 — Semântica de `AguardandoComando` inconsistente [código] [a confirmar]
- **Onde:** `TefService.FinalizaComando` (L527) define `AguardandoComando = false` a cada resposta, inclusive dentro do loop iniciado com `AguardandoComando = true`.
- **Impacto:** a flag fica `true` só até a primeira resposta do loop, e `AguardandoComandoChanged` não reflete "transação em andamento".
- **Abordagem:** definir a semântica desejada (pendência G) antes de alterar.

### TD-10 — Mensagem de cancelamento sempre fala em "limite de tempo" — **resolvido em 2026-12-16**
- O texto de `OnMensagemUsuario` agora depende da origem do cancelamento:
  - `CancelarOperacaoTEF()`: "Transação cancelada pelo operador";
  - timeout do PIX: "Transação cancelada por limite de tempo";
  - coleta recusada no diálogo: "Operação cancelada pelo operador".

### TD-11 — Valor monetário depende da cultura corrente [código]
- **Onde:** `PagamentoRequest.ValorTotalFormatado`, `AdmRequest.ValorTransacaoFormatado` e `TefService` L266: `ToString("N").OnlyNumbers()`.
- **Impacto:** o formato `"N"` usa `NumberDecimalDigits` da `CurrentCulture`. Em culturas com casas decimais diferentes de 2, o valor em centavos sai errado (ex.: com 0 casas, 10,50 vira `"11"`, lido pela DLL como R$ 0,11).
- **Abordagem:** formatar com cultura fixa (ex.: `ToString("N2", CultureInfo.InvariantCulture).OnlyNumbers()`), preservando o resultado atual em pt-BR/en-US.

### TD-12 — Encoding inconsistente entre ida e volta [código] [a confirmar]
- **Onde:** os parâmetros usam `UnmanagedType.LPStr` (ANSI/code page do sistema). Os retornos são decodificados como UTF-8 em `VipLPStr`. O `Encoding` recebido por `TefLibrary` e `FromEncoding`/`ToEncoding` não são usados.
- **Oficial:** a documentação Elgin **não especifica** o encoding (pendência A continua aberta).
- **Impacto:** acentos em `NomeEstabelecimento`/`TextoPinpad`/payloads e em comprovantes podem ser corrompidos em uma das direções.
- **Abordagem:** testar em homologação com texto acentuado nos dois sentidos (ex.: `NomeEstabelecimento` e comprovante). Depois, alinhar ida e volta ou remover o parâmetro morto (o que exige cuidado, porque `TefLibrary`/`Manager.GetLibrary` são públicos).

### TD-13 — `TransacaoResponse` frágil [código]
- ~~`TipoTransacao` lança NRE se `Transacao` for nulo (L54).~~ **Resolvido em 2026-12-16**: agora devolve `NaoIdentificado`. O problema apareceu na Demo ao cancelar a coleta de um ADM com operação "Nenhum", cenário do TD-05.
- `HouveErro` compara `Retorno` sem `Trim` (L69), enquanto `PodeConfirmar`/`PodeFinalizar` usam `TrimVip()`.
- Não há mapeamento de `Transacao` para PIX (cai em `NaoIdentificado`). **[a confirmar]** o texto retornado pela DLL, que a documentação oficial não lista.

### TD-21 — `RealizarPagamento` envia `valorTotal` vazio quando o valor é ≤ 0 [código] [oficial]
- **Onde:** `TefService.RealizarPagamento` (L181–214). O PIX valida `valorPagamento <= 0` (L253), mas o pagamento não. Com `Valor <= 0`, `PagamentoRequest.ValorTotalFormatado` devolve `""`, que é enviado como `"valorTotal":""` (string vazia não é omitida pelo `NullValueHandling.Ignore`).
- **Evidência oficial:** o payload inicial é opcional; "quando não enviado, a API solicita os dados durante a coleta" (`03-payloads.md`). `valorTotal`, "quando informado, deve ser maior que zero" (`05-descricao-das-chaves.md`).
- **Abordagem:** com `Valor <= 0`, omitir a chave (enviar `null`) para que a DLL colete o valor, em vez de enviar `""`. Avaliar se o caso "valor digitado no PINPad/coleta" deve ser suportado explicitamente.

### TD-24 — Formato do valor monetário durante a coleta [código] [oficial] [a confirmar]
- **Onde:** `ObterNovoFluxoRequest` (`transacao_valor`/`valortotal` → `_valorTransacao`, L500–502) e `AdmRequest.ValorTransacaoFormatado`.
- **Oficial, contraditório:**
  - No payload inicial, os exemplos usam centavos sem separador (`"1000"`, `03-payloads.md`). No PIX, "1000 = R$10,00" (`07-funcoes.md`).
  - A descrição completa do fluxo usa `"valorTotal": "12.99"` (`06-descricao-completa-fluxo.md`).
  - Na **coleta**, a máscara padrão monetária é `.##` (`02-api.md`; `05-descricao-das-chaves.md`, tipo `N`).
- **Biblioteca:** envia centavos sem separador tanto no payload inicial (funciona hoje) quanto como resposta de coleta (ex.: valor da transação original num cancelamento ADM).
- **Impacto:** se a coleta esperar `.##`, o valor da transação a cancelar pode ser interpretado errado (ex.: `"10050"` lido como R$ 10.050,00).
- **Abordagem:** testar cancelamento ADM em homologação deixando a DLL coletar o valor. Respeitar `automacao_coleta_mascara` quando vier (TD-26).

### TD-25 — `codigo` da API e `tef.retorno` da transação são misturados [código] [oficial] — **resolvido em 2026-12-16**
- **Resolvido pela opção A (aditiva), sem quebrar contrato. `BaseResponse.Codigo` não mudou. `TransacaoResponse` ganhou `CodigoRetorno` (int?) e `DescricaoRetorno`, que trazem o resultado real da transação. `OnMensagemRetorno` passou a exibir a mensagem da DLL (ex.:** "Sucesso") em vez de "Sucesso, confirmação necessária" em toda etapa. A tabela 0–9 foi centralizada em `BaseResponse.ObterDescricaoRetorno`.
- **Oficial:**
  - `codigo` (int) é o resultado da **chamada da função** e está sempre presente.
  - `tef.retorno` (string) é o resultado da **transação**, com a tabela 0–9 (`07-funcoes.md`, `02-api.md`, `05-descricao-das-chaves.md`).
- **Biblioteca:**
  - `BaseResponse.Codigo` recebe `codigo`, mas `DescricaoRetorno` usa a tabela de `tef.retorno`. Uma transação com `tef.retorno = "1"` aparece como "Sucesso, confirmação necessária".
  - Quando a transação falha (`tef.retorno` 2–9), `TefService` chama `SetarErro(mensagem)`, que fixa `Codigo = 9`. Com isso perde-se o código específico (3 = cancelada pelo operador, 4 = pelo cliente, 8 = timeout...).
  - O README documenta a tabela como se fosse de `BaseResponse.Codigo`.
- **Impacto:** o consumidor não consegue distinguir os motivos de falha nem o tipo de sucesso pelo `Codigo`. Ele precisa ler `response.Tef.Retorno`, quando `Tef` não é nulo.
- **Abordagem:** propagar `Tef.Retorno` no erro (`SetarErro(Tef.Retorno.ToInt(9), ...)`) e/ou expor a distinção. Isso muda os valores observáveis de `Codigo` e por isso exige aprovação (contrato público). Ajustar o README.

### TD-26 — Metadados de coleta não repassados ao consumidor [código] [oficial]
- **Oficial (`02-api.md`, `05-descricao-das-chaves.md`):**
  - `automacao_coleta_tipo = "*"` significa **não exibível** (ex.: senha), que deve ser digitado mascarado.
  - `automacao_coleta_mascara` define o formato do dado.
  - `automacao_coleta_timeout` define o tempo máximo de resposta; ao estourar, a transação termina com `retorno = "8"`.
- **Biblioteca:**
  - `FluxoResponse.ObterTipoInformacao` mapeia `"*"` para `TipoInformacao.Geral`, então o consumidor (e a Demo) exibe o dado em claro.
  - `automacao_coleta_mascara` e `automacao_coleta_timeout` não são lidos.
- **Abordagem (aditiva):** novo valor de `TipoInformacao` para "não exibível" no fim do enum e propriedades `Mascara`/`Timeout` em `ReceberInformacaoEventArgs`, sem alterar membros existentes.

## Baixa

### TD-22 — Cancelamento e reativação com lacunas [código]
- `CancelarOperacaoTEF()` é ignorado ("Nenhuma transação ativa") enquanto `_fluxoRequest` ainda não existe, ou seja, durante `IniciarOperacao` e a 1ª chamada nativa.
- Chamar `Ativar()` duas vezes sobrescreve `_library` sem descartar a anterior.

### TD-14 — Exceções heterogêneas e mensagens imprecisas [código]
- `Ativar()` lança `InvalidOperationException` (DLL ausente). `GetMethod` lança `ArgumentNullException` (export ausente). `Manager.GetLibrary` e o `switch` do loop lançam `NotImplementedException`. O restante lança `VipException`.
- `VipSafeHandle.GetMethod` L247 usa `nameof(T)`, que imprime literalmente "T".
- `ProcessException` passa a mensagem nativa como *format string* (`VipException(Exception, string, params object[])`), o que gera `FormatException` se a mensagem contiver `{`/`}`.
- `RealizarAdm` usa a mensagem "Objeto Pagamento nulo".
- Mudar o tipo de exceção é *breaking* para quem faz `catch` específico.

### TD-15 — Duplicação estrutural [código]
- `TefStdCall` e `TefCdecl` são espelhos de cerca de 200 linhas, e toda função nova exige edição dupla.
- `RealizarPagamento`, `RealizarPagamentoPIX` e `RealizarAdm` repetem quase todo o pré-loop e o pós-loop, mudando só o payload inicial, as mensagens e a função nativa.
- **Oportunidade:** extrair um método privado comum para "iniciar → primeira chamada → loop → confirmar/finalizar", que é o fluxo oficial único para as três operações (`06-descricao-completa-fluxo.md`). Só fazer com testes (TD-16) ou validação manual completa.

### TD-16 — Sem testes automatizados e sem ponto de injeção [código]
- Não existe projeto de testes. `TefService` cria `ILibrary` via `Manager.GetLibrary` estático dentro de `Ativar()` e exige `File.Exists`.
- **Abordagem (sugestão, pendência E):** construtor `internal TefService(ILibrary)` + `InternalsVisibleTo` para um projeto de testes com um `ILibrary` falso que devolve sequências de JSON. Os exemplos oficiais de payload e retorno (`docs/elgin-e1-tef/`) servem de base para os cenários. Cobrir primeiro TD-01, TD-02, TD-04, TD-05 e TD-23.

### TD-17 — Concorrência mínima não garantida [código]
- `_cancelarTransacao` e `_fluxoRequest` são escritos pela UI e lidos pelo loop sem `volatile`/lock. O cache `methodCache` em `VipSafeHandle` é um `Dictionary` comum. O risco prático é baixo com uma instância por PDV.

### TD-18 — Build, CI e empacotamento [código]
- `.gitignore` contém 51 linhas de marcadores de conflito não resolvidos (`<<<<<<< HEAD` / `=======` / `>>>>>>>`).
- **Repositório (resolvido em 2026-12-16):** Gitea self-hosted é o principal; GitHub é espelho usado só para publicar no NuGet.org.
- **`nuget.yml` (resolvido em 2026-12-16):** migrado para Trusted Publishing (`NuGet/login@v1`, segredo `NUGET_USER`), `$GITHUB_ENV` no lugar de `::set-env`, `actions/*@v4`, .NET 9.0.x e telemetria desligada, no mesmo padrão do `vip.fiscal`.
- Resta: não há build de validação em push/PR (o `vip.fiscal` tem `.gitea/workflows/ci.yml` como referência).
- `ExtraConstraints.Fody` sem `PrivateAssets="All"` vira dependência do pacote publicado (warning do Fody).
- `PackageReleaseNotes` fixo em "Versão Inicial". O pacote não tem README nem XML docs.
- ~~A Demo não compila com `dotnet build` e depende de `packages/` não versionado.~~ **Resolvido em 2026-12-16**: a Demo é SDK-style, x86 e usa `PackageReference`.

### TD-19 — Ciclo de vida da DLL [código]
- O unload lazy é intencional (`ReleaseHandle` não chama `FreeLibrary`, commit `a05978f`). Cada `Ativar()` chama `LoadLibrary` de novo, e a Demo cria um `TefService` por operação, então o contador de referência do módulo só cresce. É inofensivo para o mesmo módulo, mas trocar `CaminhoLib` em runtime mantém as duas DLLs carregadas.
- O finalizador chama `Desativar()` → `_library.Dispose()` a partir da thread do finalizer.

### TD-20 — Demo WinForms — **resolvido em 2026-12-16**
- A Demo foi reformulada:
  - `ExecutarAsync` é o caminho único de execução, com `Task.Run` em todas as operações, inclusive ADM, e `Dispose` e remoção de handlers no `finally`.
  - `frmColetarInformacao` substitui os dois diálogos de coleta e corrige a validação.
  - O QR Code é copiado para um `Bitmap` antes de descartar o stream.
  - A configuração é editável e salva em JSON.
  - Os retornos aparecem separados em Linha do tempo, Transação e Comprovantes.
- Restante:
  - As credenciais `lojista` / `lojista1#` continuam como **padrão** da configuração (editáveis) e ficam em texto puro no JSON. **[a confirmar]** (pendência H).
  - O dado "não exibível" (`*`) ainda aparece em claro, porque depende do TD-26 na biblioteca.

## Oportunidades frente ao protocolo oficial (não são defeitos)

Recursos documentados pela Elgin que a biblioteca não expõe. Só implementar sob demanda, de forma aditiva.

| Recurso oficial | Situação na biblioteca | Referência |
|---|---|---|
| `RecuperarOperacaoTEF()`: recupera uma operação interrompida para confirmar/cancelar | Declarado em `ILibrary`, mas não exposto em `TefService` | `07-funcoes.md` |
| `ConfirmarOperacaoTEF(id, 0)`: cancelar (desfazer) a operação em vez de confirmar | `TipoAcao.Cancelar` existe, mas nunca é usado | `07-funcoes.md` |
| `RealizarColetaPinPad` / `ConfirmarCapturaPinPad`: coleta de RG, CPF, CNPJ e telefone no PINPad | Declarados em `ILibrary`, mas não expostos | `07-funcoes.md` |
| `formaPagamento = "Pre-datado"` e `tipoFinanciamento = "Administradora"` | A biblioteca só envia `"A vista"`/`"Parcelado"` e fixa `"Estabelecimento"` | `05-descricao-das-chaves.md` |
| Enviar `nsuTerminal`/dados da transação original no payload inicial de ADM para evitar coleta | A biblioteca responde só quando a DLL coleta (`transacao_nsu`, `transacao_data`, `transacao_valor`) | `05-descricao-das-chaves.md` |
| `textoPinpad` com no máximo 32 posições | Sem validação | `05-descricao-das-chaves.md` |
| Sequencial inválido (`retorno = "2"`) devolve o próximo sequencial válido | Sem tratamento específico (a biblioteca usa o sequencial devolvido por `IniciarOperacaoTEF`) | `05-descricao-das-chaves.md` |

## Pendências de confirmação

| Id | Pergunta | Status após a documentação oficial | Afeta |
|---|---|---|---|
| A | Qual encoding a E1_Tef01 espera nos parâmetros e usa nos retornos? | **Aberta.** A documentação oficial não trata de encoding. Resolver por teste em homologação com texto acentuado. | TD-12 |
| B | `ModeloLib.Cdecl` e os ramos Linux/macOS do `LibLoader` são usados ou são legado? | **Parcial.** A API TEF Elgin atende **Windows e Linux** (`00-modo-ativo.md`), então o carregador Linux tem respaldo oficial. A convenção de chamada não é documentada. Continua aberto se algum consumidor usa `Cdecl` (relevante só em Windows 32 bits; em x64 há convenção única **[inferido]**). | TD-06, ARCHITECTURE §7 |
| C | O que fazer ao abortar uma coleta e qual é o formato/semântica do retorno de `ConfirmarOperacaoTEF`? | **Respondida [oficial].** Abortar: enviar `automacao_coleta_retorno = "9"`. Confirmar: envelope `{codigo, mensagem, tef}`; em falha, resolver via ADM Pendências (código 2) ou `RecuperarOperacaoTEF` + `ConfirmarOperacaoTEF`. Finalizar a conexão após o fim da operação é coerente com o fluxo oficial. | TD-02, TD-03, TD-05 |
| D | Quais aplicações consomem o pacote e quais tipos públicos "técnicos" elas usam? | **Aberta** (decisão interna). | ARCHITECTURE §8 |
| E | Introduzir projeto de testes com ponto de injeção de `ILibrary`? | **Aberta** (decisão interna). | TD-16 |
| F | O workflow manual `nuget.yml` continua sendo o processo oficial de release? | **Respondida:** sim, no espelho do GitHub, via Trusted Publishing; o Gitea é o repositório principal. | TD-18 |
| G | Semântica pretendida de `AguardandoComando`? | **Aberta** (decisão interna; o protocolo oficial não define). | TD-09 |
| I | De onde veio a `E1_Tef_hml.dll` de 885 KB com exports decorados (pasta `Demo/bin/Release`)? É uma distribuição nova da Elgin ou um artefato antigo/de teste? | **Aberta.** | TD-28 |
| H | `lojista`/`lojista1#` são credenciais padrão de homologação? | **Aberta.** A documentação oficial usa `admin`/`admin` apenas como exemplo de payload. | TD-20 |
