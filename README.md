# ChurchTimer

ChurchTimer é um aplicativo simples em Windows Forms projetado para exibir um cronômetro/contagem regressiva em uma igreja ou ambiente similar. Ele oferece uma interface de controle para gerenciar o temporizador e um formulário de exibição em tela cheia para mostrar o tempo ao público.

## Funcionalidades

- **Formulário de controle**: Permite iniciar, pausar e resetar o cronômetro.
- **Formulário de exibição**: Janela em tela cheia que exibe o tempo com cores personalizáveis.
- **Lógica do temporizador**: Gerencia a contagem regressiva e atualiza a exibição.

## Pré-requisitos

- .NET 10.0 ou superior
- Sistema operacional Windows

## Compilar e executar

1. Clone ou baixe o projeto.
2. Abra ChurchTimer.sln no Visual Studio.
3. Compile a solução em `Build > Build Solution`.
4. Execute a aplicação pressionando F5 ou em `Debug > Start Debugging`.

Ou pela linha de comando:

```bash
dotnet build
dotnet run
```

## Estrutura do projeto

- `ControlForm.cs`: Interface de controle.
- `DisplayForm.cs`: Janela de exibição em tela cheia.
- `TimerLogic.cs`: Funcionalidade principal do temporizador.
- `Program.cs`: Ponto de entrada da aplicação.

## Uso

- Abra a aplicação para ver o formulário de controle.
- Use os controles para configurar e gerenciar o cronômetro.
- O formulário de exibição mostrará o tempo em tempo real.

## Contribuição

Sinta-se à vontade para abrir issues ou enviar pull requests com melhorias.