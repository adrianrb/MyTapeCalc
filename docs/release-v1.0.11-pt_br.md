# MyTapeCalc 1.0.11

[English](release-v1.0.11-en_us.md) · **Português**

Primeira versão pública do MyTapeCalc: uma calculadora de fita no estilo CalcTape para
Windows. Executável único, sem instalador e sem DLLs — o .NET Framework 4.8 já faz parte do
Windows 10/11.

<table>
  <tr>
    <td align="center"><img src="https://raw.githubusercontent.com/adrianrb/MyTapeCalc/main/docs/images/main-light.png" width="240" alt="MyTapeCalc tema claro"><br><sub>Tema claro</sub></td>
    <td align="center"><img src="https://raw.githubusercontent.com/adrianrb/MyTapeCalc/main/docs/images/main-dark.png" width="240" alt="MyTapeCalc tema escuro"><br><sub>Tema escuro</sub></td>
    <td align="center"><img src="https://raw.githubusercontent.com/adrianrb/MyTapeCalc/main/docs/images/settings-dark.png" width="220" alt="Configurações"><br><sub>Configurações seguem o tema</sub></td>
  </tr>
</table>

## Destaques

- **Fita de cálculo** com colunas de expressão + resultado, `Subtotal` e total geral (`GT`).
- **Avaliação de calculadora de mesa** (da esquerda para a direita), com parênteses e
  multiplicação implícita (`2(3+4)`).
- **Cálculos encadeados** após o `=` sem operadores duplicados.
- **Temas**: Sistema, Claro e Escuro — a janela principal **e a tela de configurações** se
  repintam na hora.
- **Opções de layout**: fita no Topo (padrão) ou à Esquerda, sempre visível e tamanhos
  Pequeno/Médio/Grande.
- **10 idiomas de interface** com modo Automático que segue o Windows.
- **Leitura dos resultados** opcional com a voz SAPI do Windows.
- **Configuração portátil** em `MyTapeCalc.ini` ao lado do executável.
- **Salvar/copiar a fita** em texto e suporte completo ao teclado.

## O que mudou neste build

- Solution reorganizada no layout do Visual Studio 2026: `MyTapeCalc/`, `CalcTape.Tests/` e
  `CalcTape.UiTests/` diretamente ao lado de `MyTapeCalc.sln`.
- Migração para .NET Framework 4.8 (x64); o motor é compilado dentro de `MyTapeCalc.exe`,
  então a publicação é um único arquivo, sem DLLs.
- Arquivos de designer reais para `MainForm` e `SettingsForm` (ambos abrem no designer do VS).
- `ThemePalette` compartilhada entre a janela principal e a tela de configurações.
- Correção de controles sobrepostos na tela de configurações (grupos Tape/Size/Language).
- Remoção da opção `--no-bump`: todo build bem-sucedido incrementa o patch.

## Instalação

1. Baixe `MyTapeCalc-1.0.11-win-x64.zip` abaixo.
2. Extraia `MyTapeCalc.exe` em qualquer pasta gravável.
3. Execute. As configurações são criadas em `MyTapeCalc.ini` ao lado do executável.

## Requisitos

- Windows 10 ou Windows 11, x64.
- Sem instalação e sem baixar .NET (o .NET Framework 4.8 faz parte do Windows).

## Qualidade

- 838 asserções no motor de cálculo.
- 228 asserções de UI (teclado, fita, configurações, idiomas, ícone, temas, tamanhos de layout).
- Compila com `dotnet build` e com o MSBuild do Visual Studio 2026 com 0 avisos e 0 erros.
