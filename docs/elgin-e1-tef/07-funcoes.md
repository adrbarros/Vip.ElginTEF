# Funções

> Cópia da documentação oficial Elgin — *Plataforma de Comunicação Elgin* versão 3.14.10, seção **E1 TEF › Modo Ativo (DLL)**.
> Fonte: <https://elgindevelopercommunity.github.io/group__tf.html> · obtida em 2026-12-14 · convertida de HTML (Doxygen) para Markdown. Em caso de divergência, vale o site oficial.

- `int` [GetProdutoTef](07-funcoes.md#gaefe61a04d683cda55b140be443fa43d0) `()`
  GetProdutoTef.
- `const char *` [GetClientTCP](07-funcoes.md#gaaf90752d7895f6c53adde5f4e16aad02) `()`
  GetClientTCP.
- `const char *` [SetClientTCP](07-funcoes.md#ga5f891f10c6bb98d703737aa357f942d6) `(const char *ip, int porta)`
  Configura o IP e a porta onde o ElginTEF está operando;.
- `const char *` [ConfigurarDadosPDV](07-funcoes.md#gab06e26fc973f68f06aa0f1355c8353be) `(const char *textoPinpad, const char *versaoAC, const char *nomeEstabelecimento, const char *loja, const char *identificadorPontoCaptura)`
  Configura os dados do PDV.
- `const char *` [IniciarOperacaoTEF](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988) `(const char *dadosCaptura)`
  Inicia Operação.
- `const char *` [RecuperarOperacaoTEF](07-funcoes.md#ga897d2c146bcaa9d1dec4b4e7ed1c94e4) `(const char *dadosCaptura)`
  Função que recupera a operação cancelada.
- `const char *` [RealizarPagamentoTEF](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a) `(int codigoOperacao, const char *dadosCaptura, bool novaTransacao)`
  Inicia uma operação de pagamento.
- `const char *` [RealizarAdmTEF](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f) `(int codigoOperacao, const char *dadosCaptura, bool novaTransacao)`
  Inicia uma operação administrativa.
- `const char *` [RealizarPixTEF](07-funcoes.md#ga9fe2f4724571a101290b4c1ce3d475a9) `(const char *dadosCaptura, bool novaTransacao)`
  Realiza uma operação de PIX. Essa função segue o mesmo fluxo da função RealizarPagamentoTEF e depende do serviço habilitado na operadora de TEF. ​​ * ​​​​​É importante que após a finalização da transação a automação realize a confirmação da transação usando a função de confirmação.
- `const char *` [ConfirmarOperacaoTEF](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18) `(int id, int acao)`
  Função utilizada para confirmar ou cancelar uma operação recém-realizada.
- `const char *` [FinalizarOperacaoTEF](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee) `(int id)`
  Finaliza a conexão com o ElginTEF.
- `const char *` [RealizarColetaPinPad](07-funcoes.md#ga4c183edd9667ece4e0dcf52ea192bdfd) `(int tipoColeta, bool confirmar)`
  Realiza a coleta de um dado no PINPAD. Os dados inseridos são apresentados no display do pinpad mascarados com (*).
- `const char *` [ConfirmarCapturaPinPad](07-funcoes.md#ga0352ac0a8be580209a107f204ccadcde) `(int tipoCaptura, const char *dadosCaptura)`
  Realiza a confirmação de um dado coletado usando o pinpad.

<a id="details"></a>

## Descrição detalhada

## Funções

<a id="gaefe61a04d683cda55b140be443fa43d0"></a>

### GetProdutoTef()

```c
int GetProdutoTef()
```

GetProdutoTef.

**Retorna:** Retorna o código do produto TEF em uso

<a id="gaaf90752d7895f6c53adde5f4e16aad02"></a>

### GetClientTCP()

```c
const char * GetClientTCP()
```

GetClientTCP.

**Retorna:** Retorna a configuração atual do Client, no formato ip\_client|porta\_client

<a id="ga5f891f10c6bb98d703737aa357f942d6"></a>

### SetClientTCP()

```c
const char * SetClientTCP(const char * ip, int porta)
```

Configura o IP e a porta onde o ElginTEF está operando;.

**Parâmetros:**

- `ip`: string do IP a ser usado pelo ElginTEF
- `porta`: int da porta a ser usada pelo ElginTEF

**Retorna:** Retorna o resultado da operação (erro ou sucesso). Em caso de sucesso, esses parâmetros serão persistidos no arquivo de configuração.

<a id="gab06e26fc973f68f06aa0f1355c8353be"></a>

### ConfigurarDadosPDV()

```c
const char * ConfigurarDadosPDV(const char * textoPinpad, const char * versaoAC, const char * nomeEstabelecimento, const char * loja, const char * identificadorPontoCaptura)
```

Configura os dados do PDV.

Necessários para operação com ElginTEF e persiste-os no arquivo de configuração

**Parâmetros:**

- `textoPinpad`: O texto que será exibido no visor do Pinpad conectado à AC, normalmente o nome da AC
- `versaoAC`: String indicando a versão da AC; esse texto também é exibido no visor do Pinpad
- `nomeEstabelecimento`: O nome do estabelecimento no qual a AC está em execução
- `loja`: O nome/código (String) da loja (pertencente ao estabelecimento) na qual a AC está em execução
- `identificadorPontoCaptura`: O nome/código (String) do terminal (pertencente à loja) no qual a AC está em execução

**Retorna:** Retorna sucesso, se o arquivo for criado/atualizado com sucesso, ou erro, caso contrário.

<a id="ga1bf9edea41af3c30936caf5ce7f8c988"></a>

### IniciarOperacaoTEF()

```c
const char * IniciarOperacaoTEF(const char * dadosCaptura)
```

Inicia Operação.

Estabelece uma conexão com o ElginTEF, permitindo que a API realize transações com o Client. Este método deve ser chamado sempre que a API for carregada ou após a execução do método [FinalizarOperacaoTEF](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee). Este método lê o arquivo de configuração para obter os dados do Client e do PDV, conforme documentado nas funções [SetClientTCP](07-funcoes.md#ga5f891f10c6bb98d703737aa357f942d6) e [ConfigurarDadosPDV](07-funcoes.md#gab06e26fc973f68f06aa0f1355c8353be).  
Caso a leitura do arquivo falhe e essas funções ainda não foram chamadas no carregamento atual da biblioteca (execução da aplicação), elas deverão ser chamadas antes de prosseguir com a inicialização. Opcionalmente, pode-se passar um JSON com os dados do PDV que serão usados nas operações subsequentes, sobrescrevendo os valores definidos no método [ConfigurarDadosPDV](07-funcoes.md#gab06e26fc973f68f06aa0f1355c8353be) (o arquivo de configuração não é alterado nesse caso).

**Parâmetros:**

- `dadosCaptura`: Recebe payload com informações da Automação Comercial. **Parâmetro opcional**.

- Se não for passado, a API irá consumir os dados presentes no arquivo de configuração **e1\_tef\_configs.json** com as informações dadas às funções [SetClientTCP](07-funcoes.md#ga5f891f10c6bb98d703737aa357f942d6) e [ConfigurarDadosPDV](07-funcoes.md#gab06e26fc973f68f06aa0f1355c8353be).
- Se for passado, a API usará os dados passados no payload com as seguintes chaves: `textoPinpad`, `versaoAC`, `nomeEstabelecimento`, `loja`, `identificadorPontoCaptura`.

**Retorna:** Uma string JSON com a seguinte estrutura:

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
...
}
}
```

-   **codigo**: chave do tipo `int` que indica o resultado da função chamada pela API, **sempre** presente no JSON de resposta.
-   **mensagem**: chave do tipo `string` que indica a mensagem / resposta referente ao **codigo** retornado, de acordo com a função chamada pela API, **sempre** presente no JSON de resposta.
-   **tef**: chave do tipo `objeto JSON` que contém as chaves de resposta do TEF Elgin.  
    Essa chave é **retornada somente** em casos de sucesso com as funções de operação TEF: [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988), [`RecuperarOperacaoTEF()`](07-funcoes.md#ga897d2c146bcaa9d1dec4b4e7ed1c94e4), [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a), [`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f), [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18), [`FinalizarOperacaoTEF()`](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee).

<a id="ga897d2c146bcaa9d1dec4b4e7ed1c94e4"></a>

### RecuperarOperacaoTEF()

```c
const char * RecuperarOperacaoTEF(const char * dadosCaptura)
```

Função que recupera a operação cancelada.

Caso alguma operação falhe antes de ser concluída/confirmada (porque o "PDV caiu", por exemplo), este método pode ser chamado para iniciar uma nova comunicação com ElginTEF e recuperar os dados da operação interrompida, de forma que ela possa ser confirmada ou cancelada através do método [ConfirmarOperacaoTEF](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18). Opcionalmente, pode-se passar um JSON com os dados do PDV, sobrescrevendo os valores definidos no método [ConfigurarDadosPDV](07-funcoes.md#gab06e26fc973f68f06aa0f1355c8353be) (o arquivo de configuração não é alterado nesse caso). Esse método foi criado com o intuito de simplificar a recuperação de operações interrompidas e não substitui o serviço administrativo destinado a esse fim (Administração Pendências).

**Parâmetros:**

- `dadosCaptura`: Recebe payload com informações da Automação Comercial. **Parâmetro opcional**.

- Se não for passado, a API irá consumir os dados presentes no arquivo de configuração **e1\_tef\_configs.json** com as informações dadas às funções [SetClientTCP](07-funcoes.md#ga5f891f10c6bb98d703737aa357f942d6) e [ConfigurarDadosPDV](07-funcoes.md#gab06e26fc973f68f06aa0f1355c8353be).
- Se for passado, a API usará os dados passados no payload com as seguintes chaves: `textoPinpad`, `versaoAC`, `nomeEstabelecimento`, `loja`, `identificadorPontoCaptura`.

**Retorna:** Uma string JSON com a seguinte estrutura:

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
...
}
}
```

-   **codigo**: chave do tipo `int` que indica o resultado da função chamada pela API, **sempre** presente no JSON de resposta.
-   **mensagem**: chave do tipo `string` que indica a mensagem / resposta referente ao **codigo** retornado, de acordo com a função chamada pela API, **sempre** presente no JSON de resposta.
-   **tef**: chave do tipo `objeto JSON` que contém as chaves de resposta do TEF Elgin.  
    Essa chave é **retornada somente** em casos de sucesso com as funções de operação TEF: [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988), [`RecuperarOperacaoTEF()`](07-funcoes.md#ga897d2c146bcaa9d1dec4b4e7ed1c94e4), [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a), [`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f), [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18), [`FinalizarOperacaoTEF()`](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee).

<a id="ga09d2bd1b1adb661b08e35f983b412d6a"></a>

### RealizarPagamentoTEF()

```c
const char * RealizarPagamentoTEF(int codigoOperacao, const char * dadosCaptura, bool novaTransacao)
```

Inicia uma operação de pagamento.

**Parâmetros:**

- `codigoOperacao`: Indica o tipo de cartão a ser utilizado no pagamento, conforme lista a seguir esse parâmetro é ignorado caso a operação esteja em estado de coleta. 0 - Ignora cartão (o tipo de cartão será perguntado durante o processo de coleta) 1 - Cartão de crédito 2 - Cartão de débito 3 - Voucher (débito) 4 - Frota (débito) 5 - Private label (crédito)
- `dadosCaptura`: JSON com as informações iniciais do pagamento ou os dados de resposta da coleta. Para detalhes sobre os valores possíveis conferir a seção Payloads em [Modo Ativo (DLL)](00-modo-ativo.md)
- `novaTransacao`: Informa à função em qual estado encontra-se o processo de pagamento:

- true - indica o início de uma nova operação de pagamento
- false - indica uma operação já iniciada, em estado de coleta em [Modo Ativo (DLL)](00-modo-ativo.md)

**Retorna:** Uma string JSON com a seguinte estrutura:

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
...
}
}
```

-   **codigo**: chave do tipo `int` que indica o resultado da função chamada pela API, **sempre** presente no JSON de resposta.
-   **mensagem**: chave do tipo `string` que indica a mensagem / resposta referente ao **codigo** retornado, de acordo com a função chamada pela API, **sempre** presente no JSON de resposta.
-   **tef**: chave do tipo `objeto JSON` que contém as chaves de resposta do TEF Elgin.  
    Essa chave é **retornada somente** em casos de sucesso com as funções de operação TEF: [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988), [`RecuperarOperacaoTEF()`](07-funcoes.md#ga897d2c146bcaa9d1dec4b4e7ed1c94e4), [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a), [`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f), [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18), [`FinalizarOperacaoTEF()`](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee).

<a id="ga88e523b3e6b568d94aec4cef32b89f7f"></a>

### RealizarAdmTEF()

```c
const char * RealizarAdmTEF(int codigoOperacao, const char * dadosCaptura, bool novaTransacao)
```

Inicia uma operação administrativa.

**Parâmetros:**

- `codigoOperacao`: Indica o tipo de operação administrativa a ser realizada, conforme lista a seguir Esse parâmetro é ignorado caso a operação esteja em estado de coleta. 0 - Perguntar operação no processo de coleta 1 - Cancelamento 2 - Pendências 3 - Reimpressão
- `dadosCaptura`: JSON com as informações iniciais da operação administrativa ou os dados de resposta da coleta. Para detalhes sobre os valores possíveis conferir a seção **Payloads** em [Modo Ativo (DLL)](00-modo-ativo.md)
- `novaTransacao`: Informa à função em qual estado encontra-se o processo administrativo:

- true - indica o início de uma nova operação administrativa
- false - indica uma operação já iniciada, em estado de coleta

**Retorna:** Uma string JSON com a seguinte estrutura:

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
...
}
}
```

-   **codigo**: chave do tipo `int` que indica o resultado da função chamada pela API, **sempre** presente no JSON de resposta.
-   **mensagem**: chave do tipo `string` que indica a mensagem / resposta referente ao **codigo** retornado, de acordo com a função chamada pela API, **sempre** presente no JSON de resposta.
-   **tef**: chave do tipo `objeto JSON` que contém as chaves de resposta do TEF Elgin.  
    Essa chave é **retornada somente** em casos de sucesso com as funções de operação TEF: [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988), [`RecuperarOperacaoTEF()`](07-funcoes.md#ga897d2c146bcaa9d1dec4b4e7ed1c94e4), [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a), [`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f), [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18), [`FinalizarOperacaoTEF()`](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee).

<a id="ga9fe2f4724571a101290b4c1ce3d475a9"></a>

### RealizarPixTEF()

```c
const char * RealizarPixTEF(const char * dadosCaptura, bool novaTransacao)
```

Realiza uma operação de PIX. Essa função segue o mesmo fluxo da função RealizarPagamentoTEF e depende do serviço habilitado na operadora de TEF. ​​ \* ​​​​​É importante que após a finalização da transação a automação realize a confirmação da transação usando a função de confirmação.

**Observação:** É obrigatório que se tenha um pinpad para a apresentação do QRCode.

**Parâmetros:**

- `dadosCaptura`: Usado para enviar o valor da transação em centavos. Ex: 1000 = R$10,00
- `novaTransacao`: Usado para indicar o inicio de uma transação.

**Retorna:** O Retorno será um JSON no padrão da API onde serão retornadas as informações de acordo com o processamento da transação. Durante o processamento os dados utilizados para gerar a imagem do QRCode em tela devem ser retornados na chave "mensagemResultado" do obj "tef". Tal mensagem tem a seguinte estrutura: QRCODE;\[dadosEmHexadecimal\];\[infoComplementaresEmBase64\] sendo que o index 1 dessa estrutura pode ser usado para gerar a imagem de apresentação.

### Exemplo de retorno

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
"automacao_coleta_retorno": "0",
"automacao_coleta_sequencial": "2",
"mensagemResultado": "QRCODE;89504E470D0A1A0A0000000D4...hIEVMR0lOIn1dfQ"
}
}
```

Após o pagador realizar a leitura e pagamento da transação o retorno da transação deve ser similar ao retorno da transação convencional.

<a id="ga9d3fcd251005e36af7f0572698df4c18"></a>

### ConfirmarOperacaoTEF()

```c
const char * ConfirmarOperacaoTEF(int id, int acao)
```

Função utilizada para confirmar ou cancelar uma operação recém-realizada.

Deve ser chamada após o término da coleta, quando a chave `retorno` == 0.

Essa função exige que alguma operação esteja em andamento. Caso ocorra algum erro durante a operação (queda de conexão, queda de energia ou qualquer outro problema que interrompa a comunicação entre API <--> ElginTEF), existem duas formas para cancelá-la ou confirmá-la:

a. Chamar os métodos [RecuperarOperacaoTEF()](07-funcoes.md#ga897d2c146bcaa9d1dec4b4e7ed1c94e4) + [ConfirmarOperacaoTEF()](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18)

-   Devem ser chamadas imediatamente após a solução do problema b. Chamar os métodos [IniciarOperacaoTEF()](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988) + [RealizarAdmTEF()](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f) // codigoOperacao = 2 (pendências)
-   Forma recomendada, pode ser chamada a qualquer momento

**Parâmetros:**

- `id`: Indica o sequencial utilizado na operação a ser confirmada/cancelada. Esse sequencial é coletado no final da operação solicitada, retornado ao usuário ao término da coleta.
- `acao`: Indica a ação a ser realizada com a operação em questão: 0 - Cancelar 1 - Confirmar

**Retorna:** Uma string JSON com a seguinte estrutura:

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
...
}
}
```

-   **codigo**: chave do tipo `int` que indica o resultado da função chamada pela API, **sempre** presente no JSON de resposta.
-   **mensagem**: chave do tipo `string` que indica a mensagem / resposta referente ao **codigo** retornado, de acordo com a função chamada pela API, **sempre** presente no JSON de resposta.
-   **tef**: chave do tipo `objeto JSON` que contém as chaves de resposta do TEF Elgin.  
    Essa chave é **retornada somente** em casos de sucesso com as funções de operação TEF: [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988), [`RecuperarOperacaoTEF()`](07-funcoes.md#ga897d2c146bcaa9d1dec4b4e7ed1c94e4), [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a), [`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f), [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18), [`FinalizarOperacaoTEF()`](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee).

<a id="ga2ac63e2c98e7b2d8045ce4afd58f6cee"></a>

### FinalizarOperacaoTEF()

```c
const char * FinalizarOperacaoTEF(int id)
```

Finaliza a conexão com o ElginTEF.

Após essa chamada a API não realizará novas transações com o Client até que uma nova chamada de [IniciarOperacaoTEF()](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988) seja feita.

**Parâmetros:**

- `id`: Indica o sequencial a ser utilizado na finalização, devendo ser o valor do sequencial usado na última operação somado com 1. Pode-se passar o valor 1, uma vez que a API resolve com o ElginTEF o sequencial correto a ser utilizado.

**Retorna:** Uma string JSON com a seguinte estrutura:

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
...
}
}
```

-   **codigo**: chave do tipo `int` que indica o resultado da função chamada pela API, **sempre** presente no JSON de resposta.
-   **mensagem**: chave do tipo `string` que indica a mensagem / resposta referente ao **codigo** retornado, de acordo com a função chamada pela API, **sempre** presente no JSON de resposta.
-   **tef**: chave do tipo `objeto JSON` que contém as chaves de resposta do TEF Elgin.  
    Essa chave é **retornada somente** em casos de sucesso com as funções de operação TEF: [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988), [`RecuperarOperacaoTEF()`](07-funcoes.md#ga897d2c146bcaa9d1dec4b4e7ed1c94e4), [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a), [`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f), [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18), [`FinalizarOperacaoTEF()`](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee).

<a id="ga4c183edd9667ece4e0dcf52ea192bdfd"></a>

### RealizarColetaPinPad()

```c
const char * RealizarColetaPinPad(int tipoColeta, bool confirmar)
```

Realiza a coleta de um dado no PINPAD. Os dados inseridos são apresentados no display do pinpad mascarados com (\*).

**Observação:** Essa função não tem correlação com o processo de transação.

**Parâmetros:**

- `tipoColeta`: Identifica qual coleta deve ser realizada. Os valores possíveis são: 1(RG), 2(CPF), 3(CNPJ) e 4(Telefone)
- `confirmar`: Indica que ao fim da operação deve ser realizada a confirmação do dado pelo pinpad.

**Retorna:** O retorno será um JSON no padrão da API onde a informação coletada esta preenchida na chave "resultadoCapturaPinPad" do obj "tef". A automação deve validar o valor de "retorno", quando igual a 1 a operação pode ser considerada como sucesso. Quando igual a 9 indica que o usuário não cancelou a operação.

### Exemplo Sucesso

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
"mensagemResultado": "CNPJC+691980880001",
"resultadoCapturaPinPad": "691980880001",
"retorno": "1",
"sequencial": "101",
"servico": "perguntar"
}
}
```

### Exemplo Cancelamento

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
"mensagemResultado": "Operacao cancelada pelo cliente",
"retorno": "9",
"sequencial": "8",
"servico": "coletar"
}
}
```

<a id="ga0352ac0a8be580209a107f204ccadcde"></a>

### ConfirmarCapturaPinPad()

```c
const char * ConfirmarCapturaPinPad(int tipoCaptura, const char * dadosCaptura)
```

Realiza a confirmação de um dado coletado usando o pinpad.

A função deve ser utilizada após um dado ter sido coletado com a função [RealizarColetaPinPad](07-funcoes.md#ga4c183edd9667ece4e0dcf52ea192bdfd), permitindo ao usuário visualizar o dado coletado sem a máscara, assim podendo confirmar o se o dado está correto por meio do pinpad.

**Observação:** Essa função não tem correlação com o processo de transação.

**Parâmetros:**

- `tipoCaptura`: Indica qual o tipo da confirmação a ser realizada. Os valores possíveis são: 1(RG), 2(CPF), 3(CNPJ), 4(Telefone), 5(seleção) ou 6(Operadora)
- `dadosCaptura`: Dados a serem apresentados no display do pinpad.

**Retorna:** O retorno será um JSON no padrão da API onde a informação coletada esta preenchida na chave "resultadoCapturaPinPad" do obj "tef". A automação deve validar o valor de "retorno", quando igual a 1 a operação pode ser considerada como sucesso. Quando igual a 9 indica que o usuário não confirmou a operação.

### Exemplo Sucesso

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
"mensagemResultado": "CNPJC+691980880001",
"resultadoCapturaPinPad": "691980880001",
"retorno": "1",
"sequencial": "101",
"servico": "perguntar"
}
}
```

### Exemplo Cancelamento

```json
{
"codigo": 0,
"mensagem": "Sucesso",
"tef": {
"mensagemResultado": "RGC+000000000",
"retorno": "9",
"sequencial": "9",
"servico": "perguntar"
}
}
```
