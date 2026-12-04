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
* **[Personagens](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Personagens)**
  * Elenco Principal e Moradores
* **[Direção Visual e Estética](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Dire%C3%A7%C3%A3o-Visual-e-Est%C3%A9tica-%E2%80%90-Eucaliptos)
  * Estilo Gráfico
  * Ambientes e Cenários
  * Paleta de Cores
  * Personagens, Veículos e Interface (UI)
* **[História e Narrativa Eucaliptos]([https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Dire%C3%A7%C3%A3o-Visual-e-Est%C3%A9tica-%E2%80%90-Eucaliptos](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Hist%C3%B3ria-e-Narrativa-Eucaliptos)](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Hist%C3%B3ria-e-Narrativa-Eucaliptos))
  * Sinopse Principal
  * Cronograma da Jornada (5 Dias)
  * Cenários da Narrativa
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
* **[Adaptação Visual e Física de Inclinação](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Adapta%C3%A7%C3%A3o-Visual-e-F%C3%ADsica-de-Inclina%C3%A7%C3%A3o)**
  * Alternância de Modelos (`VisualPlayer`)
  * Algoritmo de Inclinação por Raycast Duplo
* **[Sistema de Interação](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Sistema-de-intera%C3%A7%C3%A3o)**
  * Classe Base Abstrata (`Interactable`)
  * Seleção por Proximidade (`PlayerInteractor`)
  * Subclasses Concretas

### 4. Narrativa e Dados
* **[Sistema de Diálogos e Estrutura JSON](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Sistemas-de-Di%C3%A1logos-e-Estruturas-Json)**
  * Esquema e Validação (`DialogoData`)
  * Controle de Fluxo (`DialogueManager`)
  * Interface de Diálogo (`DialogoUI`)

### 5. Interface, Atmosfera e Fluxo
* **[HUD, Prompts e Rastreador de Objetivos](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/HUD,-Prompts-e-Rastreador-de-Objetivos)**
  * Barra de Estamina e Prompt 3D (`UIController`)
  * Rastreador de Marcos (`ObjetivoUI`)
* **[Pós-Processamento Dinâmico (URP)](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/P%C3%B3s%E2%80%90Processamento-Din%C3%A2mico-(URP))**
  * Saturação por Dia (`Saturacao`)
* **[Gerenciamento de Cenas, Cutscenes e Pausa](https://github.com/viniciusabdala/TCC-Elixir---Eucaliptos/wiki/Gerenciamento-de-Cenas,-Cutscenes-e-Pausa)**
  * Navegação de Menus (`MenuManager`)
  * Cutscenes em Vídeo (`CenaQuadrinho`)
  * Sistema de Pausa (`MenuPausa`)
