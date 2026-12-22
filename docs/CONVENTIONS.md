# Convenções — Vip.ElginTEF

> Padrões **observados** no código (commit `2e453ae`). Onde há variação, está indicado o predominante. Não há `.editorconfig`, analyzers nem formatter: estas convenções são a referência.
> Regra geral: **siga o estilo do arquivo e da pasta que está editando**.

## Idioma

- Identificadores de domínio, mensagens ao usuário, enums, eventos e XML docs em **português (pt-BR) com acentos** nas strings: `RealizarPagamento`, `TipoOperacaoAdm`, `"Componente não está ativo"`.
- Utilitários e infraestrutura de interop estão em inglês: `GetMethod`, `AddMethod`, `ExecuteMethod`, `IsNull`, `OnlyNumbers`, `Raise`. Os nomes das funções nativas seguem a DLL Elgin (`IniciarOperacaoTEF`, `GetProdutoTef`).
- Comentários e XML docs: predominantemente pt-BR. `Guard` tem docs em inglês, herdados.

## Organização de arquivos

- Um tipo público por arquivo, com nome do arquivo igual ao nome do tipo. A exceção é `BaseResponse.cs`, que contém `BaseResponse` e `BaseResponse<T>`. Pastas por **tipo de artefato**: `Core/`, `Enums/`, `Events/`, `Exceptions/`, `Extensions/`, `Interfaces/`, `Models/`, `Request/`, `Response/`, `Services/`. A fachada `TefService.cs` fica na raiz do projeto.
- Namespaces seguem a pasta: `Vip.ElginTEF.<Pasta>`.
- **Estilo de namespace misto (23 file-scoped, 13 em bloco):**
  - *file-scoped* (`namespace X;`) em `Enums/`, `Request/`, `Response/`, `Events/` (exceto `MensagemRetornoEventArgs`), `Extensions/` (exceto `EventHandlerExtensions`), `Core/JsonContractResolver`, `Interfaces/IBaseResponse`;
  - *em bloco* em `TefService`, `Services/`, `Exceptions/`, `Models/`, `Core/VipSafeHandle`, `Core/VipLPStr`, `Interfaces/ILibrary`, `Events/MensagemRetornoEventArgs`, `Extensions/EventHandlerExtensions`.
  - Em arquivo novo, use o estilo dos vizinhos da mesma pasta. Não converta arquivos existentes.
- `#region` é usado em praticamente todas as classes: `Fields`, `Construtor`/`Constructor`, `Eventos`, `Propriedades`/`Properties`, `Métodos Publicos`, `Métodos Privados`, `Métodos Estáticos`, `Dispose`. Também aparece dentro de métodos (`#region Preenche Informações`, `#region Validação`). Mantenha o padrão em código novo.

## Nomenclatura

| Elemento | Padrão | Exemplo |
|---|---|---|
| Campos privados | `_camelCase` (inclui `const` privada) | `_library`, `_payloadVazio` |
| Campos `protected readonly` em `VipSafeHandle` | `camelCase` sem `_` (exceção pontual) | `methodList`, `methodCache` |
| Propriedades/métodos | `PascalCase` | `CaminhoLib`, `ObterProdutoTEF` |
| Métodos booleanos | prefixo `Se` (privados na maioria) | `SePodeConfirmar()` (privado), `SeParcelado()` (público) |
| Booleanos computados públicos | `Pode*`, `Houve*`, `Se*` | `PodeConfirmar`, `HouveErro`, `SeEsperaOpcoes` |
| Eventos | `On<Algo>` (`EventHandler<TArgs>`); exceção: `AguardandoComandoChanged` | `OnMensagemUsuario` |
| EventArgs | `<Algo>EventArgs` com fábrica estática `Novo(...)` ou `Map(...)` | `MensagemUsuarioEventArgs.Novo(msg)` |
| Requests/Responses | `<Operacao>Request` / `<Algo>Response` | `PagamentoRequest`, `TransacaoResponse` |
| Valores formatados | sufixo `Formatado` | `ValorTotalFormatado` |
| Siglas | mantidas em maiúsculas no fim de nomes de operação TEF | `ObterProdutoTEF`, `RealizarPagamentoPIX` |
| Demo (WinForms) | prefixo húngaro em controles e forms (`txt`, `btn`, `cbo`, `nud`, `dtp`, `lsv`, `ltb`, `ptb`, `lbl`, `grp`, `tbc`/`tbp`, `tlp`/`flp`/`pnl`/`spl`, `stt`) | `nudValor`, `cboTipoOperacao`, `lsvLinhaTempo`, `btnExecutarPagamento`, `frmPrincipal`, `frmColetarInformacao` |

## Padrões de código

- **Guard clauses** no início de métodos públicos: `Guard.Against<VipException>(Inativo, "Componente não está ativo");`. Exceções de uso incorreto são `VipException`.
- **Erros de negócio não lançam exceção**: retornam `BaseResponse`/`BaseResponse<T>` com `SetarErro(codigo, mensagem)`. Código 9 = erro genérico.
- **Checagens de nulo/vazio** via extensões internas (`IsNull()`, `IsNotNull()`, `IsNullOrEmpty()`, `IsNotNullOrEmpty()`, `TrimVip()`), que são o padrão predominante. Use o operador `?.` onde o objeto pode ser nulo.
- **Eventos** disparados por `Evento.Raise(this, args)` (`Extensions/EventHandlerExtensions.cs`), de forma síncrona.
- **JSON** sempre via `Serialize()` / `Deserialize<T>()` (`Extensions/JsonExtensions.cs`, settings compartilhadas e cacheadas). Os payloads iniciais usam objetos anônimos e saem em camelCase. DTOs internos do loop usam `[JsonProperty("automacao_...")]` explícito.
- **DTOs de resposta**: propriedades `string` com `get; set;` (mesmo para números, que vêm como texto da DLL). As regras ficam em propriedades computadas que delegam a métodos privados.
- **Enums**: `[Description("...")]` em pt-BR. Valores numéricos explícitos quando fazem parte do protocolo (`TipoOperacao`, `TipoOperacaoAdm`, `TipoAcao`). Conversão via `ToInt()` / `GetDescription()`.
- **Requests**: construtor com parâmetros obrigatórios, propriedades públicas com setter e derivados computados (`CodigoOperacao`, `...Formatado`).
- **Recursos de linguagem** (`LangVersion latest`): switch expressions, `using var`, `new()` com tipo-alvo, `??=`, patterns (`is not ("1" or "0")`). Não use APIs indisponíveis no `netstandard2.0`.
- **Formatação**: 4 espaços, chaves em nova linha (Allman), `if (...) return;` de uma linha sem chaves é aceito.

## Receita: expor uma nova função da DLL

1. Declarar em `Interfaces/ILibrary.cs` (contrato público; adicionar membro é *breaking* para implementadores externos).
2. Declarar `public abstract` em `Services/TefLibrary.cs`.
3. Em **`Services/TefStdCall.cs` e `Services/TefCdecl.cs`** (os dois, idênticos exceto `CallingConvention`):
   - delegate em `Delegates` com `[UnmanagedFunctionPointer(...)]`;
   - retorno `string` com `[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(VipLPStr))]` (nunca em retorno `int`);
   - parâmetros `string` com `[MarshalAs(UnmanagedType.LPStr)]`;
   - `AddMethod<Delegates.X>("NomeExportado")` no construtor;
   - `override` usando `GetMethod<Delegates.X>()` + `ExecuteMethod(() => funcao(...))`.
4. Consumir em `TefService` passando o retorno por `FinalizaComando<T>()`, o que dispara `OnMensagemRetorno`.

## Commits

- Recentes: *Conventional Commits* em pt-BR, no imperativo do presente na 3ª pessoa (`fix: corrige ...`, `perf: reusa ...`, `docs: atualiza ...`).
