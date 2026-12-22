# Documentação oficial Elgin — E1 TEF, Modo Ativo (DLL)

Cópia local da documentação pública da Elgin para a API TEF em modo ativo (DLL `E1_Tef01`), que esta biblioteca encapsula. Serve como referência do **protocolo** (funções, payloads, chaves JSON, fluxo de coleta) para manutenção e evolução do `Vip.ElginTEF`.

| | |
|---|---|
| Fonte | <https://elgindevelopercommunity.github.io/group__t2.html> (ElginDeveloperCommunity, GitHub Pages) |
| Versão da documentação | *Plataforma de Comunicação Elgin* 3.14.10 |
| Obtida em | 2026-12-14 |
| Escopo | seção **E1 TEF › Modo Ativo (DLL)** e suas 7 subseções (8 páginas + 1 imagem). O Modo Passivo (troca de arquivos/GP) não foi incluído. |
| Formato | Convertido de HTML (Doxygen) para Markdown. Erros de digitação e trechos com marcação irregular foram mantidos como no original. |
| Autorização | O mantenedor do projeto informou, em 2026-12-14, que a VIP Soluções tem permissão da Elgin para manter esta documentação no repositório. |
| Imagem | O fluxograma é mantido no tamanho original, por decisão do mantenedor. |

> **Os arquivos `00` a `07` e a imagem são conteúdo da Elgin**, não deste projeto. A exceção é `08-fluxograma-transcricao.md`, produzido por nós. Não edite os arquivos da Elgin para registrar decisões nossas: use `docs/ARCHITECTURE.md` e `docs/TECHNICAL_DEBT.md`. Para atualizar, baixe de novo a partir da fonte. Em caso de divergência, vale o site oficial.

## Conteúdo

| Arquivo | Página original | Assunto |
|---|---|---|
| [00-modo-ativo.md](00-modo-ativo.md) | `group__t2.html` | Visão geral da API TEF Elgin (Windows e Linux) e fluxograma completo |
| [01-fluxo-da-operacao.md](01-fluxo-da-operacao.md) | `group__t20.html` | Sequência Iniciar → Realizar (coleta) → Confirmar → Finalizar |
| [02-api.md](02-api.md) | `group__t21.html` | Identificação de erro/sucesso (`tef.retorno`), fase de coleta, chaves de retorno e de envio |
| [03-payloads.md](03-payloads.md) | `group__t22.html` | Exemplos de payload de `IniciarOperacaoTEF`, `RealizarPagamentoTEF` e `RealizarAdmTEF` |
| [04-arquivo-de-configuracao.md](04-arquivo-de-configuracao.md) | `group__t23.html` | `e1_tef_configs.json` e variável de ambiente `e1_tef_configfile` |
| [05-descricao-das-chaves.md](05-descricao-das-chaves.md) | `group__t24.html` | Dicionário de chaves: informações, códigos de `retorno` (0–9), transação e coleta |
| [06-descricao-completa-fluxo.md](06-descricao-completa-fluxo.md) | `group__t25.html` | Algoritmo detalhado do loop de coleta, confirmação e finalização |
| [07-funcoes.md](07-funcoes.md) | `group__tf.html` | Assinaturas e semântica das 13 funções exportadas (inclui PIX, recuperação e coleta no PINPad) |
| [img/tef_api_fluxo_3scale.png](img/tef_api_fluxo_3scale.png) | `tef_api_fluxo_3scale.png` | Fluxograma completo (6005×20629 px, 6,2 MB) |
| [08-fluxograma-transcricao.md](08-fluxograma-transcricao.md) | *(não oficial)* | Transcrição do fluxograma em Mermaid + pseudocódigo literal. Produzida por nós; em divergência, vale a imagem |
