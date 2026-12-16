# Desenvolvimento — Vip.ElginTEF

> Comandos validados em 2026-12-14 e 2026-12-16 com .NET SDK 10.0.403 e MSBuild do Visual Studio 18 (Community), no Windows 11.

## Pré-requisitos

| Item | Lib (`Vip.ElginTEF`) | Demo (`Vip.ElginTEF.Demo`) |
|---|---|---|
| SO | qualquer (build) | Windows |
| SDK | .NET SDK (CI usa 7.0.x; local validado com 10.0.403) | .NET SDK (SDK-style `net48`; reference assemblies via pacote) ou Visual Studio |
| Pacotes | `PackageReference` (restore normal) | `PackageReference` (restore normal): `Vip.Extensions`, `System.Resources.Extensions`, `Microsoft.NETFramework.ReferenceAssemblies` |
| Runtime | — | Processo **x86**; DLL TEF da Elgin (instalação `C:\Elgin\TEF` ou ao lado do `.exe`) e ElginTef Client ativo |

## Build

```powershell
# Biblioteca (funciona com dotnet CLI)
dotnet restore ./src/Vip.ElginTEF/Vip.ElginTEF.csproj
dotnet build   ./src/Vip.ElginTEF/Vip.ElginTEF.csproj -c Release

# Solution completa (lib + Demo)
dotnet build ./src/Vip.ElginTEF.sln -c Release
# alternativa: MSBuild do Visual Studio
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" ./src/Vip.ElginTEF.sln -p:Configuration=Release -restore
```

- A Demo é SDK-style desde 2026-12-16. O único recurso binário (o ícone do form) é compilado via `GenerateResourceUsePreserializedResources` + `System.Resources.Extensions`.
- Warning esperado na lib: `Fody: The package reference for ExtraConstraints.Fody does not contain PrivateAssets='All'` (ver TECHNICAL_DEBT).
- Saída da Demo: `src/Vip.ElginTEF.Demo/bin/<Config>/net48/Vip.ElginTEF.Demo.exe` (x86).

## Empacotamento e publicação

```powershell
dotnet pack ./src/Vip.ElginTEF/Vip.ElginTEF.csproj -c Release -p:Version=1.0.<n>
```

- Metadados do pacote ficam no `Vip.ElginTEF.csproj` (`Title`, `Description`, `PackageTags`, `RepositoryUrl`, ...). Não há `README` nem XML docs no pacote.
- Dependências publicadas: `Newtonsoft.Json 13.0.3` e `ExtraConstraints.Fody 1.14.0`.
- Publicação oficial: workflow manual `.github/workflows/nuget.yml` (`workflow_dispatch`).
  - Ubuntu, `actions/setup-dotnet@v3` com `7.0.x`.
  - Compila e empacota **somente** a lib.
  - Versão `1.0.${GITHUB_RUN_NUMBER}` + sufixo opcional informado no input `typeBuild` (ex.: `-beta`).
  - Push para nuget.org com o secret `NUGET_TOKEN`.
  - Não há CI de build/validação em push ou PR.

## Execução manual (Demo)

1. Compile a solution (acima).
2. Escolha onde está a DLL TEF:
   - **Instalação Elgin (recomendado):** na aba **Configuração**, informe o caminho completo (ex.: `C:\Elgin\TEF\E1_Tef01.dll`, ou use o botão "..."). Não é preciso copiar nada.
   - **Ao lado do `.exe`:** copie para `src/Vip.ElginTEF.Demo/bin/<Config>/net48/` a DLL e as dependências nativas da Elgin (`Qt5*.dll`, `lib_ppelgin.dll`, `libgcc_s_dw2-1.dll`, `libstdc++-6.dll`, `libwinpthread-1.dll`...) e informe só o nome. **Esses arquivos não são versionados.**
3. Com o ElginTef Client rodando (padrão `127.0.0.1:60906`), abra `Vip.ElginTEF.Demo.exe`.
   - A aba **Configuração** guarda DLL, modelo, IP/porta, dados do PDV, timeout do PIX e usuário/senha do ADM em `Vip.ElginTEF.Demo.json`, ao lado do `.exe` (padrão da DLL: `E1_Tef01.dll`).
   - "Testar / Configurar PDV" chama `ConfigurarDados()` + `ObterProdutoTEF()`.
   - Pagamento, PIX e ADM criam um `TefService` novo a cada operação (`frmPrincipal.ExecutarAsync`).
   - Os retornos aparecem separados nas abas **Linha do tempo**, **Transação** e **Comprovantes**.
4. A DLL grava artefatos de runtime na pasta do executável (`e1_tef_configs.json`, `currentOperation.e1`, `comprovante-ativacao-*.txt`). Eles só ficam fora do git porque estão em `bin/` (`[Bb]in/` no `.gitignore`). Não há regra específica para esses nomes, e eles **não devem ser versionados** (podem conter dados do estabelecimento).

## Testes e validação

- **Não há projeto de testes**, lint, analyzers, `.editorconfig` nem formatter configurados.
- Validação mínima de qualquer mudança na lib: `dotnet build ./src/Vip.ElginTEF/Vip.ElginTEF.csproj -c Release` sem erros e sem warnings novos.
- Mudanças que afetem a Demo: `dotnet build ./src/Vip.ElginTEF.sln -c Release` e conferência visual executando o `.exe`.
- Mudanças de comportamento do fluxo TEF só podem ser verificadas manualmente, com a Demo + DLL de homologação + PINPad/ElginTef Client.
- Para testes automatizados futuros, `TefService` não tem ponto de injeção de `ILibrary` (cria a lib internamente em `Ativar()` via `Manager` estático). Ver TECHNICAL_DEBT antes de introduzir testes.

## Fluxo de trabalho Git

- Branch principal: `master`. Trabalho em branches `feat/*` / `fix/*`.
- Commits recentes seguem *Conventional Commits* em português (`fix: ...`, `perf: ...`, `docs: ...`, `feat: ...`). Commits antigos usam frases livres em português.
