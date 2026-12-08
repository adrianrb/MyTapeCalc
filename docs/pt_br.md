# MyCalcTape — Português (Brasil)

Calculadora de fita para Windows (C# / WinForms, .NET 8, x64). As operações são
empilhadas em uma fita com duas colunas: expressão e resultado.

## Uso

| Tecla | Ação |
| --- | --- |
| `0`-`9`, `.` ou `,` | Digitar número (os dois separadores funcionam) |
| `+` `-` `*` `/` | Operador (`Shift+=` para `+`, `Shift+8` para `*`, `Shift+5` para `%`) |
| Botões `(` `)` | Agrupamento (`Shift+9` / `Shift+0` no teclado) |
| `Enter` / `=` | Calcular |
| Botão `%` | Porcentagem do acumulador em `+` / `-`; nos demais, valor / 100 |
| `±` | Inverter sinal |
| `Backspace` | Apagar último dígito |
| `Delete` | Limpar entrada (CE) |
| `Esc` | Limpar tudo (C) |
| `Ctrl+S` | Salvar fita em arquivo texto |
| `Ctrl+C` | Copiar fita |
| `Ctrl+M` | Adicionar memorando |
| `Ctrl+Delete` | Limpar fita |
| `Ctrl+,` | Abrir Configurações |

Botões: `Memo` insere uma linha de anotação, `Subtotal` imprime o acumulador atual,
`GT` imprime o total geral acumulado.

## Configurações

`Edit → Settings…` (ou `Ctrl+,`) abre uma janela em que cada alteração é aplicada e salva
imediatamente — não existe botão OK/Aplicar:

| Configuração | Opções |
| --- | --- |
| Tema | Sistema (segue o Windows), Claro, Escuro |
| Fita | Esquerda (ao lado do teclado) ou Topo |
| Sempre visível | Mantém a janela sobre as demais |
| Tamanho | Pequeno (calc 250×500), Médio (calc 300×600), Grande (calc 350×700) |

As configurações ficam em JSON em `%APPDATA%\MyCalcTape\settings.json` e são recarregadas
na próxima abertura. A janela e todas as cores mudam no momento em que a opção é alterada.

## Layout da janela

- A área da calculadora mantém **sempre a proporção 1:2** (largura:altura), independente do
  redimensionamento. O tamanho mínimo é **250×500**.
- Fita à **esquerda**: mínimo **300 × altura da calculadora** (a largura extra da janela vai
  para a fita).
- Fita no **topo**: mínimo **largura da calculadora × 150** (a altura extra vai para a
  calculadora).
- **Maximizar está desabilitado** (`MaximizeBox = false` e o comando `SC_MAXIMIZE` é
  ignorado). A janela continua redimensionável e minimizável.
- O tamanho mínimo da janela é calculado a partir desses valores mais menu, barra de status e
  margens.

## Semântica

- **Execução imediata, da esquerda para a direita**: `2 + 3 × 4 =` resulta `20`, não `14`.
  É o comportamento de calculadora de fita/máquina de somar e é intencional.
- Cada operador pressionado grava uma linha na fita com o resultado parcial.
- Operador pressionado após `=` continua a partir do resultado anterior (`4 * 5 = + 13 =` → `33`).
- Operadores consecutivos substituem o pendente (`2 + * 3 =` → `6`), nunca gerando `**` ou `++`.
- `=` repetido repete a última operação (`2 + 3 = =` → `8`).
- Parênteses agrupam subexpressões e podem aninhar: `(2 + 3) * 4 =` → `20`, `2 * (3 + (4 * 5)) =` → `46`.
  Grupo aberto é fechado automaticamente pelo `=`; `2(3+4)` equivale a `2*(3+4)`.
- O total geral soma o resultado de cada `=` concluído.
- O visor mostra 2 casas decimais (arredondamento comercial); o motor mantém a precisão
  `decimal` internamente e formata apenas na exibição.
- Divisão por zero exibe "Cannot divide by zero" e mantém a entrada atual.

## Arquitetura

| Caminho | Função |
| --- | --- |
| `src/CalcTape.Core` | `CalcTapeEngine` (máquina de estados + pilha de grupos) + registros `TapeLine`. Sem dependência de UI. Usa cultura invariante. |
| `src/CalcTape.App` | UI WinForms (`MainForm`, `SettingsForm`, `AppSettings`; somente código, sem arquivos designer). Toda entrada passa por um único método `Execute(string tag)`. |
| `tests/CalcTape.Tests` | Asserções de console para o motor. |
| `tests/CalcTape.UiTests` | Cria `MainForm` fora da tela, clica nos botões por `Name` (`Key_<tag>`) e valida fita/visor. |

## Build e testes

```bash
bash build.sh    # WSL/Git Bash
```

```bat
build.cmd
```

Passos: `dotnet build MyCalcTape.sln -c Release` → testes do núcleo → testes de UI →
`dotnet publish src/CalcTape.App -r win-x64 --self-contained true -p:PublishSingleFile=true`
→ incremento do patch em `version.txt`.

Use `bash build.sh --no-bump` (ou `build.cmd --no-bump`) para publicar a versão atual sem
incrementá-la, por exemplo para a versão `1.0.0`.

A publicação é **autocontida e em arquivo único**: `dist/win-x64/` contém apenas
`MyCalcTape.exe` (sem DLLs), então a máquina de destino não precisa do .NET Runtime. O
executável é nativo x64 (`PE32+ x86-64`); o build ainda exige o .NET 8 SDK.

## Versionamento

`version.txt` = `X.Y.Z`, começando em `0.0.1`; o `Z` incrementa após cada build que
passa em testes e publish. `Directory.Build.props` injeta o valor em
`Version`/`AssemblyVersion`/`FileVersion`, então o título da janela mostra o último
build com sucesso.

## Limitações conhecidas

- Sem precedência de operadores: a avaliação continua da esquerda para a direita — use parênteses para agrupar.
- Sem teclas de memória (M+, MR, ...).
- A fita é perdida ao fechar o app; use Arquivo → Salvar fita.
- Somente Windows (WinForms + apphost x64).
- Configurações por usuário do Windows (em `%APPDATA%`); não há modo portátil.

## Sobre

Ajuda → Sobre mostra a versão e:

© (2026) by adrian.barbosa@gmail.com
