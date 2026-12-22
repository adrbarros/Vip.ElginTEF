# Payloads

> Cópia da documentação oficial Elgin — *Plataforma de Comunicação Elgin* versão 3.14.10, seção **E1 TEF › Modo Ativo (DLL)**.
> Fonte: <https://elgindevelopercommunity.github.io/group__t22.html> · obtida em 2026-12-14 · convertida de HTML (Doxygen) para Markdown. Em caso de divergência, vale o site oficial.

## Payloads

O envio de um payload ao iniciar a operação é opcional, porém durante o estado de coleta o envio dos payloads é imprescindível para que a operação não seja cancelada.

A seguir, **exemplos** de payloads que podem ser enviados nas funções:

1.  Payload para funções [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988)
    
    -   envio opcional, quando não enviado, assume-se os parâmetros do arquivo de configuração se houver
    
    ```json
    {
    "textoPinpad": "Meu PDV",
    "versaoAC": "v0.0.01",
    "nomeEstabelecimento": "Elgin",
    "loja": "01",
    "identificadorPontoCaptura": "T0004"
    }
    ```
    
2.  Payload para função [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a) (quando `novaTransacao == true`)
    
    -   envio opcional, quando não enviado, a API solicita os dados durante a coleta
    
    ```json
    {
    "sequencial": "2",
    "valorTotal": "1000",
    }
    ```
    
3.  Payload para a função [`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f) (quando `novaTransacao == true`)
    
    -   envio opcional, quando não enviado, a API solicita os dados durante a coleta
    
    ```json
    {
    "sequencial": "2",
    "admUsuario": "admin",
    "admSenha": "admin"
    }
    ```
