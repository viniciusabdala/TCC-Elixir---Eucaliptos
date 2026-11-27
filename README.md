# Gameficação da empresa Elixir para a empresa EcoDriver
- Repositório para mandar e criar o Trabalho de Conclusão de Curso
- Alunos produtores do projeto: Arthur Paixão Serafim, Gabriel Coutinho Baptista, Maria Caetano Rizzo, Rihan de Jesus, Vinicius de Almeida Abdala
## Sumário — TCC Elixir: Eucaliptos

* **[Página Inicial (Home)](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Home)**

### 1. O Jogo (Game Design)
* **[Sobre o Jogo e Narrativa](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Sobre-o-Jogo-e-Narrativa)**
  * Proposta e Gamificação (Driver)
  * Ato 1: A Partida
  * Ato 2: A Cidade (Dias 0 a 4)
  * Ato 3: A Escolha
* **[Personagens e Cenários](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Personagens-e-Cenarios)**
  * Elenco de Personagens
  * Ambientação e Cenários Modelados
* **[Manual do Jogador e Controles](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Manual-do-Jogador-e-Controles)**
  * Objetivo do Jogador
  * Mapeamento de Controles
  * Modos de Locomoção da Driver

### 2. Arquitetura e Núcleo
* **[Arquitetura e Padrões de Projeto](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Arquitetura-e-Padr%C3%B5es-de-Projeto)**
  * Padrões Identificados
  * Inventário Completo dos 21 Scripts
* **[Sistema de Progresso e Estado](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Sistema-de-Progresso-e-Estado)**
  * Máquina de Estados (`ProgressoManager`)
  * Regras de Avanço (`AvancoProgresso`)
  * Ativação Dinâmica (`AtivacaoProgresso`)

### 3. Jogabilidade e Física
* **[Movimentação, Estamina e Modos de Locomoção](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Movimenta%C3%A7%C3%A3o,-Estamina-e-Modos-de-Locomo%C3%A7%C3%A3o)**
  * Controle em Terceira Pessoa (`PlayerController`)
  * Modos de Locomoção (`modoLocomocao`)
  * Sistema de Estamina e Corrida
* **[Adaptação Visual e Física de Inclinação](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Adaptacao-Visual-e-Fisica-de-Inclinacao)**
  * Alternância de Modelos (`VisualPlayer`)
  * Algoritmo de Inclinação por Raycast Duplo
* **[Sistema de Interação](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Sistema-de-Interacao)**
  * Classe Base Abstrata (`Interactable`)
  * Seleção por Proximidade (`PlayerInteractor`)
  * Subclasses Concretas

### 4. Narrativa e Dados
* **[Sistema de Diálogos e Estrutura JSON](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Sistema-de-Dialogos-e-Estrutura-JSON)**
  * Esquema e Validação (`DialogoData`)
  * Controle de Fluxo (`DialogueManager`)
  * Interface de Diálogo (`DialogoUI`)

### 5. Interface, Atmosfera e Fluxo
* **[HUD, Prompts e Rastreador de Objetivos](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/HUD-Prompts-e-Rastreador-de-Objetivos)**
  * Barra de Estamina e Prompt 3D (`UIController`)
  * Rastreador de Marcos (`ObjetivoUI`)
* **[Sistema de Fotografias e Transições](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Sistema-de-Fotografias-e-Transicoes)**
  * Exibição de Fotos e Flash (`FotoUI`)
  * Transições de Tela (`FadePreto`)
* **[Pós-Processamento Dinâmico (URP)](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Pos-Processamento-Dinamico-URP)**
  * Saturação por Dia (`Saturacao`)
* **[Gerenciamento de Cenas, Cutscenes e Pausa](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Gerenciamento-de-Cenas-Cutscenes-e-Pausa)**
  * Navegação de Menus (`MenuManager`)
  * Cutscenes em Vídeo (`CenaQuadrinho`)
  * Sistema de Pausa (`MenuPausa`)
