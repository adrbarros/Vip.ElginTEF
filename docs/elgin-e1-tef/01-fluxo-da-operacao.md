# Fluxo da Operação

> Cópia da documentação oficial Elgin — *Plataforma de Comunicação Elgin* versão 3.14.10, seção **E1 TEF › Modo Ativo (DLL)**.
> Fonte: <https://elgindevelopercommunity.github.io/group__t20.html> · obtida em 2026-12-14 · convertida de HTML (Doxygen) para Markdown. Em caso de divergência, vale o site oficial.

## Fluxo de Operação

1.  Inciar conexão com Client: [`IniciarOperacaoTEF()`](07-funcoes.md#ga1bf9edea41af3c30936caf5ce7f8c988)(1)
2.  Realizar operação: [`RealizarPagamentoTEF()`](07-funcoes.md#ga09d2bd1b1adb661b08e35f983b412d6a)/[`RealizarAdmTEF()`](07-funcoes.md#ga88e523b3e6b568d94aec4cef32b89f7f)/`RealizarPixTEF`
    -   **Fase da coleta de dados**: API retorna um JSON, automação comercial entrega dados pedidos chamando recursivamente o método da operação.
3.  Confirmar a operação: [`ConfirmarOperacaoTEF()`](07-funcoes.md#ga9d3fcd251005e36af7f0572698df4c18)
4.  Finalizar a operação: [`FinalizarOperacaoTEF()`](07-funcoes.md#ga2ac63e2c98e7b2d8045ce4afd58f6cee)

> ‍(1) - As funções de inicialização / finalização não necessitam ser chamadas a cada operação, como no caso de várias operações seguidas.  
> i.e., os seguintes fluxos de operação são possíveis:  
> a. \[1, 2, 3, 4\]; \[1, 2, 3, 4\]; \[1, 2, 3, 4\]; ...  
> b. {1}; \[2, 3\]; \[2, 3\]; \[2, 3\]; ... {4}
