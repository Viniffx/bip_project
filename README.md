# bip_project

Protótipo de ação 3D feito em Unity 6 com URP.

## Como abrir

1. Abra o projeto pelo Unity Hub usando a versão **6000.6.10f1** indicada em `ProjectSettings/ProjectVersion.txt`.
2. No menu do Editor, execute `bip_project > Tela Inicial > Criar ou Atualizar Cena`.
3. A cena `Assets/Scenes/MainMenu.unity` será aberta. Pressione **Play** e escolha **Iniciar Jogo** para carregar `SampleScene`.

O comando mantém `SampleScene` nas Build Settings e coloca `MainMenu` como primeira cena para iniciar por ela.

## Controles

- **WASD**, setas, analógico esquerdo ou direcional: mover.
- **Mouse**: olhar ao redor. Com a janela do jogo em foco, o cursor é capturado ao iniciar; pressione **Esc** para liberá-lo e clique para capturá-lo novamente.
- **Espaço** ou botão sul do controle: pular.
- **E** ou botão norte do controle: interagir com o Lumen e avançar o diálogo.
- **Botão esquerdo do mouse**, **Enter** ou botão oeste do controle: ataque corpo a corpo.
- **Q** ou **botão direito do mouse**: Pulso de Luz, depois de desbloqueá-lo no diálogo com o Lumen.

## Estrutura

```text
Assets/
├── Scenes/
│   ├── MainMenu.unity       # Gerada pelo menu Tela Inicial
│   └── SampleScene.unity
├── _Project/
│   ├── Art/Characters/
│   ├── Data/
│   ├── Editor/       # Preparação das Aulas 2 a 4
│   ├── Materials/
│   ├── Prefabs/
│   └── Scripts/
│       ├── AI/
│       ├── Boss/
│       ├── Core/
│       ├── Player/
│       └── UI/              # Inclui MainMenuController
└── Project/Editor/   # Preparação da Aula 1
```

Os scripts de preparação no Editor aparecem no menu `bip_project`. O comando da Tela Inicial cria `MainMenu`, atualiza a ordem das cenas de build e abre a cena para edição. Os demais scripts ajudam a montar e configurar elementos da cena.
