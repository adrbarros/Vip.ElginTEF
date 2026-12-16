# Descrição Completa Fluxo

> Cópia da documentação oficial Elgin — *Plataforma de Comunicação Elgin* versão 3.14.10, seção **E1 TEF › Modo Ativo (DLL)**.
> Fonte: <https://elgindevelopercommunity.github.io/group__t25.html> · obtida em 2026-12-14 · convertida de HTML (Doxygen) para Markdown. Em caso de divergência, vale o site oficial.

# <a id="fluxo_tef"></a>Fluxo TEF

1.  Inciar conexão com Client: [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988)(1)
    1.  Se as funções [`SetClientTCP()`](07-funcoes.md#ga5f891f10c6bb98d703737aa357f942d6) e [`ConfigurarDadosPDV()`](07-funcoes.md#gab06e26fc973f68f06aa0f1355c8353be) já tiverem sido chamadas, a função [IniciarOperacaoTEF()](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988) pode ser chamada com um payload vazio, se não, passar como argumento um payload [inicial de configuração](04-arquivo-de-configuracao.md).
    2.  no json de retorno, se a chave `retorno` for diferente de `0` ou `1` significa que ocorreu algum erro. Se não, continuar o fluxo.
        
        * * *
        
2.  Realizar operação: [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a)/[`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f)/[`RealizarPixTEF()`](07-funcoes.md#ga9fe2f4724571a101290b4c1ce3d475a9)
    1.  Realizar primeira chamada da operação passando um [payload inicial](03-payloads.md). Por exemplo: um payload inicial da função RealizarPagamentoTEF poderia ser:
        
        ```json
        {
        "sequencial": "2",
        "valorTotal": "12.99"
        }
        ```
        
        Verificar se nenhum erro ocorreu, e então prosseguir com o fluxo.
        
    2.  **Fase da coleta de dados** (Fluxo sugerido)
        1.  Fazer o parse do json de retorno da chamada anterior da função da operação
        2.  Verificar que a chave retorno não está presente (o que indicaria que a transação finalizou, conforme a [documentação](02-api.md#tef_api_identifica_erro_sucesso)) e então continuar o fluxo de coleta
        3.  **Fase de coleta a ser repetida até a finalização da coleta**
            1.  Extrair as chaves do json do retorno da chamada anterior da função da operação que está sendo realizada. Para um breve descrição das chaves e seus usos veja a [documentação da API](02-api.md#tef_api_chaves_importantes) ou para entender mais a fundo veja [aqui](05-descricao-das-chaves.md#tef_api_coleta).
            2.  Verificar se a chave `automacao_coleta_retorno = 0`, se não, encerrar coleta
            3.  Criar um novo payload a ser enviado para à API com as chaves e os valores de `automacao_coleta_retorno` e `automacao_coleta_sequencial`
            4.  **Coletar Dados do Usuário**:
                1.  se `automacao_coleta_tipo` for diferente de nulo, significa que deve algum dados deve ser coletado do usuário
                2.  se `automacao_coleta_opcao` for nulo, a coleta do usuário é do tipo texto, ou seja, usuário deve digitar a informação pedida
                3.  se `automacao_coleta_opcao` for direrente de nulo, o usuário precisará escolher uma das opções fornecidadas.
                4.  qualquer que seja o tipo de coleta, uma vez que o usuário digitou ou escolheu uma opção, adicionar valor ao payload com a chave `automacao_coleta_informacao`
                5.  caso o usuário queira cancelar a operação, apenas alterar o valor da chave `automacao_coleta_retorno` para '9'.
            5.  Informar os dados coletados chamando a função da operação (por exemplo a [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a)) passando como argumento o payload.
            6.  Verificar que a chave retorno não está presente (o que indicaria que a transação finalizou, conforme a [documentação](02-api.md#tef_api_identifica_erro_sucesso)) e então continuar o fluxo
            7.  Repetir a fase de coleta passando o json de retorno.
                
                * * *
                
3.  Confirmar a operação: [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18)
    1.  Fazer o parse do retorno da coleta
    2.  Verificar pela chave `retorno` se algum erro ocorreu, se não, pode-se extrair do json de retorno os valores que forem necessários para aplicação, como por exemplo, os comprovantes.
    3.  Se a chave `retorno` for `1`, não será necessário realizar a confirmação da transação. Se for `0`, passar o valor do sequencial retornado na função anterior como argumento da função [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18) e também `1` como segundo argumento para identificar a ação de confirmação.
        
        * * *
        
4.  Finalizar a operação: [`FinalizarOperacaoTEF()`](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee)
