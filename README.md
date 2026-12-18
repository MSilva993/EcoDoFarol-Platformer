# Eco do Farol

Jogo de plataforma 2D desenvolvido na Unity com C#. Explore a Praia, a Mata e a Torre para reativar o Farol.

## Cenas do jogo

Prévias das três cenas renderizadas na Unity.

### Fase 01 — Praia

![Cenário da Fase 01 — Praia](Capturas/Fase01_Praia.png)

### Fase 02 — Mata

![Cenário da Fase 02 — Mata](Capturas/Fase02_Mata.png)

### Fase 03 — Torre

![Cenário da Fase 03 — Torre](Capturas/Fase03_Torre.png)

## Como jogar

- **A/D** ou **setas esquerda/direita** para andar.
- **Shift esquerdo** para correr.
- **Espaço** para pular.
- **Setas para cima/baixo** para usar a escada.
- **Enter** inicia a aventura na tela de apresentação.
- **R** reinicia a fase após perder todas as vidas.
- **Esc** encerra o jogo no Windows. **F11** alterna entre tela cheia e janela.

Colete 3 cristais para abrir o portal. Com o quarto cristal, o baú pode conceder uma vida extra. Pise nos inimigos para derrotá-los. O contato lateral causa dano. Cada fase tem 30 segundos.

## Pontuação

Cada cristal vale 100 pontos e cada inimigo derrotado vale 200. A pontuação acompanha a passagem entre fases.

## Abrir na Unity

1. Abra a pasta do projeto no Unity Hub com a versão indicada em `ProjectSettings/ProjectVersion.txt`.
2. Aguarde a importação. Os controladores e clipes são gerados automaticamente pelo menu **Eco do Farol > Gerar animações**, caso ainda não existam.
3. Abra `Assets/Scenes/Fase01_Praia.unity` e pressione Play.
4. Para exportar, use os perfis de compilação da Unity com as três fases na ordem indicada em Build Profiles.

## Organização

- `Assets/Scenes` contém as três fases.
- `Assets/Scripts` contém as mecânicas em C#.
- `Assets/Resources/AnimacoesFarol` contém os clipes e controladores.
- `Assets/Resources/AudioFarol` contém as músicas e os efeitos.
- `Assets/Sprites` contém a arte utilizada no jogo.

### Árvore do projeto

```text
EcoDoFarol/
├── Assets/
│   ├── Editor/                 # Ferramentas do editor
│   ├── Resources/
│   │   ├── AnimacoesFarol/      # Clipes e controladores
│   │   ├── AudioFarol/          # Músicas e efeitos
│   │   └── UI/                 # Fonte e licença
│   ├── Scenes/                 # Praia, Mata e Torre
│   ├── Scripts/                # Mecânicas em C#
│   ├── Settings/               # Configurações visuais da Unity
│   ├── Sprites/                # Arte dos cenários e personagens
│   └── TextMesh Pro/           # Recursos de texto
├── Capturas/                   # Prévias das três cenas
├── Packages/                   # Dependências da Unity
├── ProjectSettings/            # Configurações do projeto
└── README.md                   # Documentação
```

## Créditos

- Personagem, inimigos e elementos de plataforma baseados em **Pixel Platformer Starter Kit**, Stonebit Studio, https://stonebit-studio.itch.io. Consulte a licença em `Assets/Sprites/platformer-starter-kit-32x32-free/License.txt`.
- Efeitos de áudio jump, gem, hurt, magic e bump do **New Platformer Pack**, Kenney, CC0, https://kenney.nl/assets/new-platformer-pack.
- Fonte **Exo 2**, distribuída sob SIL Open Font License. A licença acompanha `Assets/Resources/UI/OFL.txt`.
- Cenários próprios da Praia e da Torre, músicas e efeitos de energia e vitória produzidos para este projeto.

Os recursos de terceiros são usados no contexto do jogo. Ao publicar o repositório, inclua apenas os recursos necessários ao projeto e preserve as licenças. Não redistribua os pacotes originais como coleções de assets.
