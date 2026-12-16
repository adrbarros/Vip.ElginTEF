# Fluxograma completo — transcrição em texto

> **Transcrição não oficial** de [`img/tef_api_fluxo_3scale.png`](img/tef_api_fluxo_3scale.png) (fluxograma de [00-modo-ativo.md](00-modo-ativo.md), documentação Elgin v3.14.10).
> - Feita em 2026-12-14 a partir da imagem em alta resolução, para que agentes e leitores consultem o fluxo sem abrir a imagem de 6005×20629 px.
> - Textos e pseudocódigo foram mantidos literalmente, inclusive grafias do original ("trancação").
> - **Em caso de divergência, vale a imagem.**

## Legenda (do original)

- `jsonRet`: essa variável representa o json de retorno da última chamada para a dll.
- `nil`: representa o tipo nulo; dependendo da linguagem corresponde a NULL, nullptr, None etc.

## Diagrama

```mermaid
flowchart TD
    A([Elgin TEF API]) --> B["Configuração do Client e PDV<br/>(pode ser feita apenas uma vez, ex.: ao abrir a AC)<br/>SetClientTCP / ConfigurarDadosPDV"]
    B --> C["Iniciar Conexão com Client<br/>IniciarOperacaoTEF()"]
    C --> D{"jsonRet[tef.retorno] = nil || ≠ 1"}
    D -- Sim --> E["Houve um erro na conexão com o client,<br/>portanto finalizar"]
    D -- Não --> F[Conexão realizada com sucesso]
    E --> FIN
    F --> RO([Realizar Operação])
    RO --> G["incrementar sequencial, criar novo payload<br/>com novo sequencial e realizar a operação desejada<br/>Realizar*TEF(..., payload, true)"]
    G --> H{"jsonRet[tef.retorno] = nil"}
    H -- Não --> I["Houve um erro na operação,<br/>pular para a verificação de erro"]
    H -- Sim --> COL([Coleta])
    I --> VER
    COL --> J{"jsonRet[tef.automacao_coleta_retorno] ≠ 0"}
    J -- Sim --> K["Houve um erro na operação,<br/>pular para a verificação de erro"]
    K --> VER
    J -- Não --> L{"jsonRet[tef.automacao_coleta_tipo] ≠ nil"}
    L -- Não --> P
    L -- Sim --> CD([coletar dado do usuário])
    CD --> M{"jsonRet[tef.automacao_coleta_opcao] ≠ nil"}
    M -- Não --> N["Dado do tipo texto: coletar e adicionar ao payload<br/>payload[automacao_coleta_informacao] = dado_coletado"]
    M -- Sim --> O["Dado do tipo lista #quot;opcao1;opcao2;#quot;: coletar opção<br/>payload[automacao_coleta_informacao] = dado_coletado"]
    N --> P
    O --> P["Adicionar ao payload o sequencial e o retorno da última resposta da DLL<br/>(se o usuário quiser cancelar, adicionar 9 em vez do último retorno)"]
    P --> Q["realizar a operação atual passando o payload<br/>Realizar*TEF(..., payload, false)"]
    Q --> R{"jsonRet[tef.retorno] ≠ nil"}
    R -- Não --> COL
    R -- Sim --> VER([Verificar Retorno / Confirmar])
    VER --> S{"jsonRet[tef.retorno] = nil"}
    S -- Sim --> T["Erro ao coletar dados,<br/>avisar o usuário e finalizar"]
    T --> FIN
    S -- Não --> U{"jsonRet[tef.retorno] = 0 || 1"}
    U -- Não --> V[Erro na trancação]
    V --> FIN
    U -- Sim --> W["Extrair dados desejados do retorno,<br/>como por exemplo os comprovantes"]
    W --> X{"jsonRet[tef.retorno] = 0"}
    X -- Sim --> Y["Realizar a confirmação<br/>ConfirmarOperacaoTEF(seq, 1)"]
    X -- Não --> Z{"jsonRet[tef.retorno] = 1"}
    Z -- Sim --> ZA["Transação OK, não precisa confirmar"]
    ZA --> FIN
    Y --> YA{"jsonRet[tef.retorno] = nil ||<br/>jsonRet[tef.retorno] ≠ 1"}
    YA -- Não --> YB["Confirmação realizada com sucesso, finalizar"]
    YA -- Sim --> YC["Ocorreu algum erro na confirmação, finalizar"]
    YB --> FIN
    YC --> FIN
    FIN([Finalizar]) --> FA["FinalizarOperacaoTEF(1);"]
    FA --> FB{"jsonRet[tef.retorno] = nil || jsonRet[tef.retorno] ≠ 1"}
    FB -- Sim --> FC["Ocorreu um erro ao finalizar a conexão com o client,<br/>tentar finalizar novamente e finalizar a operação."]
    FC --> FD["FinalizarOperacaoTEF(1);"]
    FD --> FIM([Fim da operação])
    FB -- Não --> FIM
```

## Pseudocódigo literal dos blocos

| Bloco | Texto/pseudocódigo do original |
|---|---|
| Configuração do Client e PDV | `SetClientTCP('127.0.0.1', 60906);` · `ConfigurarDadosPDV('nome', 'versao', 'est', 'loja', 'terminal');` |
| Realizar Operação | `jsonRet[tef.sequencial]++;` · `payload[sequencial] = jsonRet[tef.sequencial];` · `RealizarPagamentoTEF(0, payload, true);` · `RealizarPixTEF(payload, true);` · `RealizarAdmTEF(0, payload, true);` |
| Coleta: dado texto | `payload[automacao_coleta_informacao] = dado_coletado` |
| Coleta: dado lista (`"opcao1;opcao2;"`) | `payload[automacao_coleta_informacao] = dado_coletado` |
| Adicionar ao payload | `payload[automacao_coleta_sequencial] = jsonRet[tef.automacao_coleta_sequencial]` · `payload[automacao_coleta_retorno] = jsonRet[tef.automacao_coleta_retorno]` · `if usuario_quer_cancelar: payload[automacao_coleta_retorno] = 9` |
| Realizar a operação atual | `RealizarPagamentoTEF(0, payload, false);` · `RealizarPixTEF(payload, false);` · `RealizarAdmTEF(0, payload, false);` |
| Extrair dados | `comprovanteLoja = jsonRet[tef.comprovanteDiferenciadoLoja]` · `comprovanteClie = jsonRet[tef.comprovanteDiferenciadoPortador]` |
| Realizar a confirmação | `seq = jsonRet[tef.sequencial].toInt()` · `ConfirmarOperacaoTEF(seq, 1);` |
| Finalizar | `FinalizarOperacaoTEF(1);` (repetido uma vez se `tef.retorno` for nulo ou ≠ 1) |

## Observações da transcrição

- **Bloco "Adicionar ao payload":** só é alcançado com `automacao_coleta_retorno = 0`, porque o desvio anterior trata `≠ 0` como erro. Na prática, o payload ecoa `0` (continuar) ou envia `9` (cancelar).
- **Losango `jsonRet[tef.retorno] = 1`:** só tem saída "Sim" desenhada. A saída "Não" é inalcançável nesse ponto, porque o losango anterior já garantiu `retorno` igual a 0 ou 1.
- **Pontos conferidos na imagem original:**
  - o incremento do sequencial no bloco "Realizar Operação";
  - o critério `tef.retorno = nil || ≠ 1` após `IniciarOperacaoTEF`.
- **Ligações por setas longas:** foram lidas por continuidade entre recortes da imagem. A volta de `jsonRet[tef.retorno] ≠ nil` → Não para "Coleta" e a saída Não de `automacao_coleta_tipo ≠ nil` para "Adicionar ao payload" são coerentes com o texto oficial (`06-descricao-completa-fluxo.md`).
