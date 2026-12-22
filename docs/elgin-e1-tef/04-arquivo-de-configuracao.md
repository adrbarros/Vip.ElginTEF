# Arquivo de Configuração

> Cópia da documentação oficial Elgin — *Plataforma de Comunicação Elgin* versão 3.14.10, seção **E1 TEF › Modo Ativo (DLL)**.
> Fonte: <https://elgindevelopercommunity.github.io/group__t23.html> · obtida em 2026-12-14 · convertida de HTML (Doxygen) para Markdown. Em caso de divergência, vale o site oficial.

## Arquivo de Configuração

As funções [`SetClientTCP()`](07-funcoes.md#ga5f891f10c6bb98d703737aa357f942d6) e [`ConfigurarDadosPDV()`](07-funcoes.md#gab06e26fc973f68f06aa0f1355c8353be) gerar/atualizam um arquivo com a seguinte estrutura:

```json
{​​​​​
"identificadorPontoCaptura": "T0004",
"ipClientTCP": "127.0.0.1",
"loja": "01",
"nomeEstabelecimento": "Elgin",
"portaClientTCP": 60906,
"textoPinpad": "Meu PDV",
"versaoAC": "v1.0.000"
}​​​​​
```

Os valores no arquivo serão passados como parâmetros das funções, porém o arquivo só será gerar/atualizado se os valores informados forem válidos.

Essas funções podem ser chamadas na primeira vez que o PDV for executado, após a criação do arquivo não é necessário atualizá-lo toda vez.

-   Por padrão, o nome do arquivo é `e1_tef_configs.json` e é gerenciado no **workdir**, porém é possível definir outro caminho onde esse arquivo será manipulado por meio da variável de ambiente e1\_tef\_configfile.
    -   i.e. se a variável de ambiente **e1\_tef\_configfile** (no Windows) estiver configurada com o valor `userprofile%\Desktop\elgin_tef.json`, será utilizado esse caminho.
    -   O caminho definido na variável **e1\_tef\_configfile** possui prioridade sobre o **e1\_tef\_configfile** do **workdir**.

Esse arquivo é lido sempre que a função [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988) for chamado. Se algum valor do arquivo precisar ser alterado, é possível alterá-lo diretamente do arquivo, sem necessidade de chamar as funções da API (os novos valores entrarão em vigor após uma nova chamada do método IniciarOperacaoTEF).
