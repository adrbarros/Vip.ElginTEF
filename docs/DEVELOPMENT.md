# Desenvolvimento — Vip.ElginTEF

> Comandos validados em 2026-12-14 e 2026-12-16 com .NET SDK 10.0.403 e MSBuild do Visual Studio 18 (Community), no Windows 11.

## Pré-requisitos

| Item | Lib (`Vip.ElginTEF`) | Demo (`Vip.ElginTEF.Demo`) |
|---|---|---|
| SO | qualquer (build) | Windows |
| SDK | .NET SDK (publicação usa 9.0.x; local validado com 10.0.403) | .NET SDK (SDK-style `net48`; reference assemblies via pacote) ou Visual Studio |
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

## Empacotamento

```powershell
dotnet pack ./src/Vip.ElginTEF/Vip.ElginTEF.csproj -c Release -p:Version=1.0.<n>
```

- Metadados do pacote ficam no `Vip.ElginTEF.csproj` (`Title`, `Description`, `PackageTags`, `RepositoryUrl`, ...). Não há `README` nem XML docs no pacote.
- Dependências publicadas: `Newtonsoft.Json 13.0.3` e `ExtraConstraints.Fody 1.14.0`.

## Repositórios, CI e publicação

- **Repositório principal:** Gitea self-hosted (`origin` = `ssh://git@dev.vipsolucoes.com:3022/vipsolucoes/vip-elgintef.git`). É onde o desenvolvimento acontece.
- **GitHub (`github.com/leandrovip/Vip.ElginTEF`):** espelho do Gitea (push mirror configurado no próprio Gitea), usado apenas para executar a publicação no NuGet.org. As URLs públicas (`PackageProjectUrl`/`RepositoryUrl` do `.csproj` e os badges do README) continuam apontando para o GitHub, que é o endereço público.
- **CI:** não há workflow de build/validação em push ou PR. Só existe o workflow de publicação.

### Publicação no NuGet.org

Workflow `.github/workflows/nuget.yml`, disparado manualmente no GitHub (`workflow_dispatch`) com um campo opcional `typeBuild` (ex.: `-beta`). Antes de disparar, confirme que o espelho do GitHub está sincronizado com o Gitea.

Passos:
1. checkout;
2. define `VERSION_PROJECT = 1.0.<número da execução>` via `$GITHUB_ENV`;
3. `actions/setup-dotnet@v4` com `9.0.x`;
4. `dotnet build` **somente da lib**, com `-p:Version=$VERSION_PROJECT`. A Demo é WinForms/net48 e não há testes;
5. `dotnet pack` com `-p:Version=$VERSION_PROJECT<typeBuild>`;
6. login no NuGet.org via **Trusted Publishing** (`NuGet/login@v1`, OIDC);
7. `dotnet nuget push` com a chave temporária devolvida pelo login.

Configuração necessária, feita uma vez:
- **No NuGet.org** (conta dona do pacote → *Trusted Publishing*): política para o repositório `leandrovip/Vip.ElginTEF`, arquivo de workflow `nuget.yml`.
- **No GitHub:** segredo `NUGET_USER` com o **nome de usuário** do NuGet.org (perfil, não e-mail).
- **Limpeza:** o segredo antigo `NUGET_TOKEN` não é mais usado e pode ser removido, assim como a chave de API correspondente no NuGet.org.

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

- Remote `origin` = Gitea (ver "Repositórios, CI e publicação"). O GitHub não é remote local; é sincronizado pelo espelho do Gitea.
- Branch principal: `master`. Trabalho em branches `feat/*` / `fix/*`.
- Commits recentes seguem *Conventional Commits* em português (`fix: ...`, `perf: ...`, `docs: ...`, `feat: ...`). Commits antigos usam frases livres em português.
