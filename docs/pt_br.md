# MyTapeCalc — Português (Brasil)

[English](en_us.md) · **Português**

Calculadora de fita para Windows (C# / WinForms, .NET Framework 4.8, x64). As operações são
empilhadas em uma fita com duas colunas: expressão e resultado.

## Capturas de tela

<table>
  <tr>
    <td align="center"><img src="images/main-light.png" width="230" alt="Tema claro"><br><sub>Janela principal · Claro</sub></td>
    <td align="center"><img src="images/main-dark.png" width="230" alt="Tema escuro"><br><sub>Janela principal · Escuro</sub></td>
    <td align="center"><img src="images/settings-light.png" width="215" alt="Configurações claras"><br><sub>Configurações · Claro</sub></td>
    <td align="center"><img src="images/settings-dark.png" width="215" alt="Configurações escuras"><br><sub>Configurações · Escuro</sub></td>
  </tr>
</table>

## Uso

| Tecla | Ação |
| --- | --- |
| `0`-`9`, `.` ou `,` | Digitar número (os dois separadores funcionam) |
| `+` `-` `*` `/` | Operador (`Shift+=` para `+`, `Shift+8` para `*`, `Shift+5` para `%`) |
| Botões `(` `)` | Agrupamento (`Shift+9` / `Shift+0` no teclado) |
| `Enter` / `=` | Calcular |
| Botão `%` | Porcentagem do acumulador em `+` / `-`; nos demais, valor / 100 |
| `±` | Inverter sinal |
| `Backspace` | Apagar último dígito; sem dígito digitado, apaga o operador pendente |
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
| Fita | Topo (padrão, acima do teclado) ou Esquerda (ao lado do teclado) |
| Sempre visível | Mantém a janela sobre as demais |
| Tamanho | Pequeno (calc 250×500), Médio (calc 300×600, padrão), Grande (calc 350×700) |
| Idioma | Automático (sistema) ou uma das 10 línguas: English, Português, Español, Français, Deutsch, Italiano, 日本語, 中文, Русский, 한국어 |
| Falar resultados | Lê em voz alta os resultados de `=`, `Subtotal` e `GT` com a voz SAPI do Windows no idioma atual |

As configurações ficam em `MyTapeCalc.ini` **na mesma pasta do executável** (modo portátil)
e são recarregadas na próxima abertura. Se o arquivo não existir, ele é criado na
inicialização com as opções padrão. Versões antigas gravavam em `%APPDATA%\MyTapeCalc`;
esses valores (INI ou JSON) são importados automaticamente na primeira vez. A janela, a
tela de configurações e todas as cores mudam no momento em que a opção é alterada. Com
**Idioma = Automático** a interface segue o idioma do Windows e usa inglês quando ele não é
uma das 10 línguas suportadas.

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
- `Backspace` apaga o operador pendente quando nenhum operando foi digitado ainda (`12 +` → `12`);
  depois disso, digitar um novo dígito inicia um valor novo. Com operando em digitação, apaga
  primeiro os dígitos.
- `=` repetido repete a última operação (`2 + 3 = =` → `8`).
- Parênteses agrupam subexpressões e podem aninhar: `(2 + 3) * 4 =` → `20`, `2 * (3 + (4 * 5)) =` → `46`.
  Grupo aberto é fechado automaticamente pelo `=`; `2(3+4)` equivale a `2*(3+4)`.
- O total geral soma o resultado de cada `=` concluído.
- O visor mostra 2 casas decimais (arredondamento comercial); o motor mantém a precisão
  `decimal` internamente e formata apenas na exibição.
- Divisão por zero mantém a entrada atual e mostra a mensagem localizada (em português,
  "Não é possível dividir por zero").

## Arquitetura

| Caminho | Função |
| --- | --- |
| `MyTapeCalc/` | Projeto WinForms único (WinExe). `MainForm`/`SettingsForm` são divididos em código + `.Designer.cs` (arquivos designer clássicos); o comportamento dinâmico (tema, idioma, tamanho, posição da fita) é aplicado após `InitializeComponent`. Toda entrada passa por um único método `Execute(string tag)`. |
| `MyTapeCalc/Engine/` | `CalcTapeEngine` (máquina de estados + pilha de grupos) + registros `TapeLine` e shims para `net48`. C# puro, sem tipos de UI; usa cultura invariante. |
| `CalcTape.Tests/` | Asserções de console para o motor. |
| `CalcTape.UiTests/` | Cria `MainForm` fora da tela, clica nos botões por `Name` (`Key_<tag>`) e valida fita/visor, configurações (INI), idiomas, ícone e layout. |

A solution usa o layout padrão do Visual Studio (projetos ao lado de `MyTapeCalc.sln`) e
abre no Visual Studio 2026.

## Build e testes

```bash
bash build.sh    # WSL/Git Bash
```

```bat
build.cmd
```

Passos: `dotnet build MyTapeCalc.sln -c Release` → testes do núcleo → testes de UI →
`dotnet publish MyTapeCalc/MyTapeCalc.csproj -c Release -o dist/win-x64` → incremento do
patch em `version.txt`.

A saída usa **.NET Framework 4.8** (x64) e é um **único arquivo autocontido**:
`dist/win-x64/` contém apenas `MyTapeCalc.exe`. O motor é compilado diretamente no
executável (sem assembly separado e sem DLLs). O runtime .NET Framework 4.8 faz parte do
Windows 10/11, então nada precisa ser instalado na máquina de destino; o build exige
Windows e um .NET SDK (8 ou mais novo) com os assemblies de referência do .NET Framework 4.8.

## Versionamento

`version.txt` = `X.Y.Z`, começando em `0.0.1`; o `Z` incrementa após cada build que
passa em testes e publish. `Directory.Build.props` injeta o valor em
`Version`/`AssemblyVersion`/`FileVersion`, então o título da janela mostra o último
build com sucesso.

## Limitações conhecidas

- Sem precedência de operadores: a avaliação continua da esquerda para a direita — use parênteses para agrupar.
- Sem teclas de memória (M+, MR, ...).
- A fita é perdida ao fechar o app; use Arquivo → Salvar fita.
- Somente Windows (WinForms, x64).
- A fala precisa de uma voz SAPI do idioma instalada no Windows; sem ela, é ignorada silenciosamente.
- Configurações portáteis (`MyTapeCalc.ini` na pasta do executável); essa pasta precisa ter permissão de escrita.

## Sobre

Ajuda → Sobre mostra a versão e:

© (2026) by adrian.barbosa@gmail.com
