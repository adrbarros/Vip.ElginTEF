# AGENTS.md — Vip.ElginTEF

Instruções compartilhadas para agentes de desenvolvimento (Claude Code, Codex, OpenCode, Cursor etc.). **Este é o arquivo canônico de regras do projeto**; o `CLAUDE.md` apenas o importa.

## Projeto

Biblioteca NuGet (`Vip.ElginTEF`, MIT) que encapsula a DLL nativa **E1_Tef01** da Elgin (TEF Elgin / TEF HUB, modo DLL): P/Invoke, payloads JSON, loop de coleta, confirmação/finalização e eventos para a UI. Inclui uma Demo WinForms para teste manual.

## Documentação

| Arquivo | Conteúdo |
|---|---|
| `README.md` | Uso da API pública para consumidores (configuração, eventos, exemplos, códigos de retorno) |
| `docs/ARCHITECTURE.md` | Componentes, ciclo de vida, fluxo da transação, contrato JSON, threads, erros, contratos a preservar, áreas de risco |
| `docs/DEVELOPMENT.md` | Build, pack, CI/publicação, execução manual da Demo, validação |
| `docs/CONVENTIONS.md` | Padrões de código e nomenclatura observados; receita para expor nova função nativa |
| `docs/TECHNICAL_DEBT.md` | Bugs/riscos conhecidos (TD-01…TD-28), oportunidades frente ao protocolo e pendências (A–I) com status |
| `docs/elgin-e1-tef/` | **Documentação oficial Elgin** (cópia autorizada, v3.14.10) do protocolo E1 TEF modo DLL: funções, payloads, chaves JSON, códigos de retorno, fluxo de coleta. Inclui `08-fluxograma-transcricao.md` (transcrição nossa do fluxograma). É a fonte de verdade para qualquer mudança no protocolo. Não editar os arquivos da Elgin; ver `README.md` da pasta |

## Stack

- `src/Vip.ElginTEF/Vip.ElginTEF.csproj`: SDK-style, `netstandard2.0`, `LangVersion latest`. Usa `Newtonsoft.Json 13.0.3`, `Fody 6.5.1` e `ExtraConstraints.Fody 1.14.0`. Os weavers em `FodyWeavers.xml` são necessários para `[DelegateConstraint]` e não devem ser removidos.
- `src/Vip.ElginTEF.Demo/Vip.ElginTEF.Demo.csproj`:
  - SDK-style, `net48` WinForms (`WinExe`), **`PlatformTarget x86`** (obrigatório: DLL Elgin 32 bits).
  - `ProjectReference` à lib + `PackageReference` `Vip.Extensions 1.0.24`, `System.Resources.Extensions` e `Microsoft.NETFramework.ReferenceAssemblies`.
  - Configuração da Demo salva em `Vip.ElginTEF.Demo.json`, ao lado do `.exe`.
- Solution: `src/Vip.ElginTEF.sln`. `src/nuget.config` define `repositoryPath = ..\packages`, que é legado e não é mais usado pela Demo.
- Sem banco de dados, API HTTP, DI, logging ou configuração externa.

## Build e validação

```pwsh
dotnet build ./src/Vip.ElginTEF/Vip.ElginTEF.csproj -c Release        # lib: validação mínima obrigatória
dotnet pack  ./src/Vip.ElginTEF/Vip.ElginTEF.csproj -c Release -p:Version=1.0.<n>
dotnet build ./src/Vip.ElginTEF.sln -c Release                         # lib + Demo (também compila no VS/MSBuild)
```

- Não há projeto de testes, lint, analyzers ou `.editorconfig`. Uma mudança na lib está validada quando compila sem erros e sem warnings novos. O único warning esperado é o do `ExtraConstraints.Fody` sem `PrivateAssets`.
- Comportamento do fluxo TEF só é verificável manualmente: Demo + DLL de homologação + ElginTef Client/PINPad. Ao reportar, diga explicitamente o que **não** foi testado em runtime.
- `bin/` e `obj/` são ignorados pelo git. O restore de todos os pacotes é automático no `dotnet build` (não há mais `packages.config`).
- O repositório principal é o Gitea self-hosted (`origin`). O GitHub é espelho usado apenas para publicar no NuGet.org.
- Publicação: `.github/workflows/nuget.yml` (GitHub Actions, manual, Trusted Publishing via `NuGet/login@v1`, segredo `NUGET_USER`, .NET 9.0.x, só a lib, versão `1.0.<run>[-beta]`). Não há CI em push/PR. Detalhes em `docs/DEVELOPMENT.md`.

## Arquitetura em uma tela

```
TefService (fachada pública, síncrona)
  Ativar() → File.Exists + Manager.GetLibrary(ModeloLib) → TefStdCall | TefCdecl : TefLibrary : VipSafeHandle
  ConfigurarDados() → SetClientTCP + ConfigurarDadosPDV
  RealizarPagamento / RealizarPagamentoPIX / RealizarAdm:
    IniciarOperacaoTEF → Realizar*TEF(novaTransacao=true) → ChamarFluxoPagamento (loop de coleta)
    → ConfirmarOperacaoTEF (se Tef.Retorno=="0") → FinalizarOperacaoTEF(1)
```

| Procurar | Onde |
|---|---|
| API pública e fluxo | `TefService.cs`, `Models/Configuracao.cs`, `Request/*`, `Response/*`, `Events/*`, `Enums/*` |
| Loop de coleta e preenchimento automático | `TefService.ChamarFluxoPagamento`, `TefService.ObterNovoFluxoRequest` |
| Interop nativo | `Services/Tef{StdCall,Cdecl,Library}.cs`, `Services/Manager.cs`, `Core/VipSafeHandle.cs`, `Core/VipLPStr.cs` |
| JSON | `Extensions/JsonExtensions.cs`, `Core/JsonContractResolver.cs` |
| Metadados NuGet | `src/Vip.ElginTEF/Vip.ElginTEF.csproj` |

## Regras obrigatórias

1. **Compatibilidade da API pública.** Tudo que é `public` faz parte do contrato NuGet, inclusive `Manager`, `TefLibrary`, `ILibrary`, `VipSafeHandle`, `VipLPStr`, `JsonContractResolver`, `Guard` e `VipException`. Não renomeie, não reduza visibilidade e não mude assinaturas sem autorização explícita.
2. **Protocolo com a DLL é imutável sem confirmação.** Isso vale para nomes de export, assinaturas dos delegates, valores numéricos de `TipoOperacao`/`TipoOperacaoAdm`/`TipoAcao`, nomes JSON (`automacao_coleta_*`, camelCase implícito) e o valor em centavos sem separadores. Qualquer mudança no diálogo com a DLL deve citar a seção correspondente de `docs/elgin-e1-tef/` e ser conferida contra a §10 de `docs/ARCHITECTURE.md` (aderência ao protocolo).
3. **`TefStdCall` e `TefCdecl` andam juntos.** Toda mudança de delegate/função é feita nas duas classes, mais `ILibrary` e `TefLibrary` (receita em `docs/CONVENTIONS.md`).
4. **Não chamar `FreeLibrary`.** O unload lazy em `VipSafeHandle.ReleaseHandle` é intencional (commit `a05978f`).
5. **Contrato síncrono de coleta.** Eventos são disparados na thread da operação. O handler de `OnReceberInformacao` precisa atribuir `InformacaoColeta` antes de retornar. Não torne o disparo assíncrono.
6. **Idioma pt-BR** em identificadores de domínio, mensagens, enums e docs, com acentuação correta nas strings.
7. **Fluxo de dinheiro exige cuidado redobrado.** Qualquer alteração em `ChamarFluxoPagamento`, `ObterNovoFluxoRequest`, confirmação ou finalização deve preservar a garantia de `FinalizarOperacaoTEF`: o `try/finally` após um `IniciarOperacao` bem-sucedido em cada `Realizar*` finaliza sempre, e nunca quando o Iniciar falhou e ser descrita com o cenário de teste manual correspondente.
8. **Nunca versionar** DLLs nativas da Elgin, artefatos de runtime (`e1_tef_configs.json`, `currentOperation.e1`, `comprovante-*.txt`), `packages/`, `bin/` ou `obj/`.
9. **Sem iniciativa própria** para: atualizar dependências ou versões de framework, alterar o CI ou mexer no `.gitignore`. O `.gitignore` tem marcadores de conflito não resolvidos; só limpe quando solicitado.

## Gotchas

- `TefService` **não tem ponto de injeção** de `ILibrary` (`Ativar()` usa `Manager` estático e exige `File.Exists`). Testes automatizados exigem uma decisão prévia (TECHNICAL_DEBT TD-16 / pendência E).
- `Ativar()` lança `InvalidOperationException` se a DLL não existir. Os demais usos incorretos lançam `VipException`. Erros de negócio voltam como `BaseResponse.Retorno == false`, sem exceção. Exceções lançadas pelos handlers de eventos do consumidor sobem, mas a operação é finalizada. O motivo real da falha da transação está em `response.Tef.CodigoRetorno`/`DescricaoRetorno`, porque `BaseResponse.Codigo` vira 9 em erro de transação (TD-25, opção aditiva).
- `Timeout` (padrão 240 s) só vale para PIX. Esse timeout e `CancelarOperacaoTEF()` são verificados apenas entre iterações do loop.
- O `StringExtensions.ToInt` devolve o valor padrão também para `"0"`. Considere isso ao derivar códigos de retorno (TD-01).
- Formatação de valor usa `ToString("N")` da cultura corrente (TD-11).
- Parâmetros vão como ANSI (`LPStr`) e retornos são lidos como UTF-8 (`VipLPStr`). O `Encoding` passado a `Manager.GetLibrary` não é usado (TD-12).
- Demo:
  - Cria um `TefService` **por operação**, como nos PDVs reais. Todas as operações rodam em `Task.Run` através de um único `ExecutarAsync` em `frmPrincipal.cs`.
  - A coleta usa `frmColetarInformacao.Coletar` via `Invoke` síncrono.
  - A DLL é configurada na aba Configuração (padrão `E1_Tef01.dll`; aceita caminho completo). O padrão da lib é `.\E1_Tef01.dll`.
- `CaminhoLib`:
  - caminho absoluto (ex.: instalação Elgin `C:\Elgin\TEF\E1_Tef01.dll`) é usado como está e carregado com `LOAD_WITH_ALTERED_SEARCH_PATH`, para que as dependências Qt venham da pasta da DLL;
  - nome ou caminho relativo é procurado na pasta do executável e, por compatibilidade, no diretório de trabalho.
  - Não remova esse fallback nem o flag: clientes antigos dependem do primeiro e a instalação Elgin do segundo.
- A DLL da Elgin é 32 bits: testes de carga precisam de processo x86.

## Fluxo de trabalho para qualquer implementação

1. Ler este arquivo e o documento de `docs/` da área afetada. Verificar se o item já consta em `docs/TECHNICAL_DEBT.md`.
2. Analisar o código existente e seguir exemplos semelhantes do próprio projeto (`docs/CONVENTIONS.md`). Adapte-se ao estilo do projeto; não imponha o seu.
3. Implementar a solução mais simples que atenda ao requisito. Não introduzir abstrações, camadas, dependências ou padrões sem justificativa concreta.
4. Preservar compatibilidade e comportamento existente. Na dúvida sobre regra de negócio ou protocolo da DLL, perguntar antes.
5. Validar com o build da lib (e da Demo, se afetada) e reportar com fidelidade o que foi e o que não foi testado.
6. Atualizar `README.md`/`docs/` quando o comportamento, a API ou o processo mudar, e marcar como resolvidos os itens de `TECHNICAL_DEBT.md`.
7. Commits em *Conventional Commits* pt-BR (`fix: corrige ...`). Commitar apenas quando solicitado, em branch própria (`master` é a principal).
