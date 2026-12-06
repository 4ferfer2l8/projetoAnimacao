# animacao2DII

Projeto Final da Disciplina **Animação 2D II**

_Maria Fernanda Testai_

## Descrição do Projeto

Criação do conjunto de animações de um personagem bípede para jogos 2D, desenhado e animado no **Krita** e implementado na **Unity 6**.

## Contexto

Jogo plataforma 2D de ação curta, em fases (floresta, caverna, ponte e castelo), e um chefe no final. O jogo será desenvolvido para PC e distribuído pela Steam, para um público-alvo de jovens e adultos que gostem de jogos plataforma e jogos de ação curta.

## Personagem

O personagem escolhido é um **pequeno cavaleiro**: baixinho, 25 anos de idade, com armadura simples, elmo que cobre o rosto e uma espada curta. Ele é carismático, educado e romântico, seu único objetivo é salvar e conquistar o coração da princesa. Ele foi pensado para funcionar bem no estilo gráfico **Thumbnail – silhueta**, em que o personagem é lido apenas pela forma preenchida em uma cor sólida. Por isso, ele tem elementos de silhueta bem marcados: a pluma no topo do elmo, a espada e o formato arredondado do corpo, que deixam cada pose fácil de reconhecer mesmo sem detalhes internos.

## Estilo visual

- **Thumbnail – silhueta:** personagem desenhado como uma forma sólida, sem linhas internas.
- Traço: Formas arredondadas, com bordas limpas e firmes. Formas pontudas apenas na espada.
- Paleta de cores:
  - Silhueta do personagem: Azul escuro, quase preto.
  - Pluma: Vermelho.
  - Brilho da espada / rastro do ataque: Branco azulado.

## Animações

| Animação | Desenhos | Repete? | Descrição |
| --- | --- | --- | --- |
| Idle1 | 4 | Sim | Cavaleiro parado, em posição de guarda, respirando. |
| Idle2 | 8 | Não | Variação do parado, tocada quando o jogador fica 5 segundos sem se mexer. |
| Walk | 6 | Sim | Caminhada normal, com passos curtos e firmes por causa da armadura. |
| Run | 5 | Sim | Corrida rápida. |
| Jump | 6 | Não | Pulo completo. |
| Attack | 6 | Não | Golpe de espada. |
| Hit | 4 | Não | Reação ao levar dano. |
| Dead | 7 | Não | Morte do personagem. |

## Frames das animações

![Frames das animações](frames/Frames.png)

## GIFs

| Idle1 | Idle2 | Walk | Run |
| --- | --- | --- | --- |
| ![Idle1](gifs/cavaleiro_idle01.gif) | ![Idle2](gifs/cavaleiro_idle02.gif) | ![Walk](gifs/cavaleiro_walk.gif) | ![Run](gifs/cavaleiro_run.gif) |

| Jump | Attack | Hit | Dead |
| --- | --- | --- | --- |
| ![Jump](gifs/cavaleiro_jump.gif) | ![Attack](gifs/cavaleiro_attack.gif) | ![Hit](gifs/cavaleiro_hit.gif) | ![Dead](gifs/cavaleiro_death.gif) |

## Requisitos técnicos

| Item | Pedido |
| --- | --- |
| Tamanho | 256 x 256 por quadro |
| FPS | 12 |
| Formato | Spritesheet (uma linha por animação) |
| Nomes | `cavaleiro_acao_01.png` e `cavaleiro_acao_spritesheet.png` |

## Implementação na Unity 6

1. **Importação:** sprite sheets importadas com *Sprite Mode: Multiple*, *Pixels Per Unit: 256* e *Compression: None*.
2. **Fatiamento:** cada folha fatiada no *Sprite Editor* com *Grid By Cell Size* de 256 x 256.
3. **Animation Clips:** um clip por animação, a 12 FPS. Idle1, Walk e Run em loop; Idle2, Jump, Attack, Hit e Dead sem loop.
4. **Animator Controller:** um estado para cada animação, com Idle1 como estado padrão. As trocas entre animações são feitas pelo script.
5. **Script `CavaleiroController`:** controla o movimento (Rigidbody 2D), detecta o chão e toca a animação certa para cada ação.

### Controles

| Tecla | Ação |
| --- | --- |
| A / D ou setas | Andar (Walk) |
| Shift + direção | Correr (Run) |
| Espaço | Pular (Jump) |
| J | Atacar (Attack) |
| H | Levar dano (Hit) |
| K | Morrer (Dead) |
| R | Reviver |
| Ficar 5 s parado | Idle2 |

## Entregas

1. **Sprite sheet** de todos os movimentos.
2. **GIFs animados** de cada ação.
3. **Arquivos originais** de cada animação no formato do Krita (`.kra`).
4. **Estilo gráfico** Thumbnail – silhueta.
5. **Implementação** das animações na Unity 6.
6. **Repositório no GitHub** com o nome `animacao2DII`, contendo toda a documentação e os arquivos do projeto.

## Estrutura do Repositório

```
animacao2DII/
├── README.md
├── .gitignore
├── frames/            # PNGs exportados do Krita e imagem dos frames
├── krita/             # arquivos originais .kra
├── spritesheets/      # uma pasta por animação (folha + quadros soltos)
├── gifs/              # GIFs de cada animação
└── projetoAnimacao/   # projeto Unity 6
```
