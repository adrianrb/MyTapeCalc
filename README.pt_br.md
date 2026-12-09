# MyTapeCalc

[English](README.md) · **Português**

Uma **calculadora de fita** no estilo CalcTape para Windows, escrita em C# / WinForms
(.NET Framework 4.8, x64). Cada operação fica em uma fita rolável, para você revisar,
salvar e copiar o cálculo inteiro em vez de perdê-lo depois do `=`.

[![Plataforma](https://img.shields.io/badge/plataforma-Windows%2010%2F11-0078D6)](#)
[![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)](https://dotnet.microsoft.com/download/dotnet-framework)
[![Arquitetura](https://img.shields.io/badge/arquitetura-x64-lightgrey)](#)
[![Downloads](https://img.shields.io/github/v/release/adrianrb/MyTapeCalc)](https://github.com/adrianrb/MyTapeCalc/releases)

## Capturas de tela

<table>
  <tr>
    <td align="center"><img src="docs/images/main-light.png" width="250" alt="MyTapeCalc tema claro"><br><sub>Janela principal · Claro</sub></td>
    <td align="center"><img src="docs/images/main-dark.png" width="250" alt="MyTapeCalc tema escuro"><br><sub>Janela principal · Escuro</sub></td>
    <td align="center"><img src="docs/images/settings-light.png" width="230" alt="Configurações tema claro"><br><sub>Configurações · Claro</sub></td>
    <td align="center"><img src="docs/images/settings-dark.png" width="230" alt="Configurações tema escuro"><br><sub>Configurações · Escuro</sub></td>
  </tr>
</table>

## Recursos

- **Fita de cálculo** com colunas de expressão + resultado: memos, `Subtotal` e `GT`.
- **Operações básicas**: soma, subtração, multiplicação, divisão, porcentagem, troca de
  sinal e backspace.
- **Backspace** apaga dígitos durante a digitação; sem operando digitado ele remove o
  operador pendente (`12 +` → `12`).
- **Parênteses** com aninhamento e multiplicação implícita (`2(3+4)`).
- **Avaliação da esquerda para a direita** (como uma calculadora de mesa), sem precedência
  escondida.
- **Cálculos encadeados** após o `=` (`4 * 5 = + 13 =` → `33`) sem operadores duplicados.
- **Total geral (GT)** acumulado a cada `=` concluído.
- **Teclado completo**: dígitos, `+ - * /`, `,` ou `.` decimais, `Enter`, `Esc`, `Backspace`.
- **Salvar fita** em `.txt` e **copiar** a fita inteira para a área de transferência.
- **Temas**: Sistema (segue o Windows), Claro e Escuro — a tela de configurações também
  segue o tema escolhido.
- **Opções de layout**: fita no Topo (padrão) ou à Esquerda, sempre visível (sobre as outras
  janelas) e tamanhos Pequeno / Médio (padrão) / Grande.
- **10 idiomas de interface**: English, Português, Español, Français, Deutsch, Italiano,
  日本語, 中文, Русский e 한국어; **Automático** segue o idioma do Windows.
- **Leitura dos resultados** opcional (`=`, `Subtotal` e `GT`) com a voz SAPI do Windows no
  idioma selecionado.
- **Configuração portátil** em `MyTapeCalc.ini` ao lado do executável; configurações antigas
  em `%APPDATA%` são importadas uma vez.
- **Um único exe**: o motor de cálculo é compilado dentro do aplicativo, sem DLLs.

## Download

Baixe o `MyTapeCalc.exe` mais recente em
[**Releases**](https://github.com/adrianrb/MyTapeCalc/releases), coloque em qualquer pasta
gravável e execute. O runtime .NET Framework 4.8 já faz parte do Windows 10/11, então nada
mais precisa ser instalado.

> O arquivo publicado é um único executável; as configurações ficam em `MyTapeCalc.ini` ao
> lado dele, então mantenha o app em uma pasta gravável (não em `Program Files`).

## Compilação

Requer Windows e um .NET SDK (8 ou mais novo) com os assemblies de referência do
.NET Framework 4.8.

```bash
bash build.sh     # WSL ou Git Bash: compila + testa + publica
```

```bat
build.cmd         :: Windows cmd: compila + testa + publica
```

Os dois scripts compilam a solution, executam as suítes de testes do núcleo e de UI,
publicam um **executável único autocontido** em `dist/win-x64/MyTapeCalc.exe` e só então
incrementam o patch em `version.txt`.

Estrutura da solution (Visual Studio 2026, projetos ao lado da solution):

```
MyTapeCalc.sln
MyTapeCalc/          app (WinForms + Engine/ compilado dentro de MyTapeCalc.exe)
CalcTape.Tests/      harness de console para CalcTapeEngine
CalcTape.UiTests/    instancia MainForm/SettingsForm e os exercita
```

## Testes

- `CalcTape.Tests` – harness de console para `CalcTapeEngine` (838 asserções).
- `CalcTape.UiTests` – cria `MainForm`/`SettingsForm`, clica nos botões e verifica a fita,
  configurações (INI), idiomas, ícone, temas, posição da fita, tamanhos mínimos e a
  proporção 1:2 (228 asserções).

Sem pacotes NuGet e sem framework de testes: apenas códigos de saída (`0` = sucesso).

## Documentação

- English: [docs/en_us.md](docs/en_us.md)
- Português: [docs/pt_br.md](docs/pt_br.md)

## Versionamento

`version.txt` contém `X.Y.Z`. Builds normais incrementam o patch (`Z`) depois de cada build
que passa nos testes e na publicação. O valor é compilado no assembly, então a barra de
título sempre mostra o último build bem-sucedido.

## Sobre

© 2026 por [adrian.barbosa@gmail.com](mailto:adrian.barbosa@gmail.com).
