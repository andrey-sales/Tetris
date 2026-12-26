# Tetris

![Tetris](Tetris.Blazor.GL/wwwroot/thumbnail.png)

Tetris para jogar no navegador, no celular e no desktop. Nasceu como um projeto de aula em XNA (2012) e foi reescrito em C# com [KNI](https://github.com/kniEngine/kni), compatível com a API do MonoGame/XNA e com suporte a **web (WebAssembly + WebGL)** e **desktop**.

**Jogue em [andrey-sales.github.io/Tetris](https://andrey-sales.github.io/Tetris/)**

## Recursos

- As sete peças, sorteadas em grupos para nenhuma demorar a aparecer
- Giro com ajuste nas paredes e no chão (SRS)
- Sombra de onde a peça vai cair, três próximas peças e uma peça guardada
- Nível novo a cada 10 linhas, com queda mais rápida
- Pausa automática ao trocar de janela
- Botões de toque no celular
- Recorde da sessão

## Controles

| Ação | Teclado | Toque |
|---|---|---|
| Mover | Setas ou A e D | Setas |
| Descer mais rápido | Baixo ou S | Seta para baixo |
| Soltar | Espaço | Soltar |
| Girar | Cima, W ou X | Girar |
| Girar ao contrário | Z | - |
| Guardar a peça | C | Guardar |
| Pausar | P ou Esc | Botão de pausa |

## Pontuação

| Jogada | Pontos |
|---|---|
| 1, 2, 3 ou 4 linhas | 100, 300, 500 ou 800, vezes o nível |
| Descer mais rápido | 1 por linha |
| Soltar | 2 por linha |

## Estrutura

| Pasta | O que é |
|---|---|
| `Tetris.Game/` | Código do jogo, compartilhado por todas as plataformas |
| `Tetris.Blazor.GL/` | Versão web (Blazor WebAssembly) |
| `Tetris.SDL2.GL/` | Versão desktop |
| `Tetris.Tests/` | Testes automatizados (xUnit) |
| `TetrisContent/` | Fontes e o arquivo `.mgcb` do pipeline de conteúdo |

## Como rodar

Requer o [.NET SDK 8](https://dotnet.microsoft.com/download) ou mais novo.

Web (abre em `http://localhost:5271`):

```bash
dotnet run --project Tetris.Blazor.GL
```

Desktop:

```bash
dotnet run --project Tetris.SDL2.GL
```

Testes:

```bash
dotnet test Tetris.Tests
```

## Contribuindo

O `master` é protegido: toda mudança entra por pull request, a partir de outra branch.

## Licenças

A fonte Roboto é distribuída sob a licença Apache 2.0 (`TetrisContent/Fonts/LICENSE.txt`).
