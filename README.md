# bip_project

Protótipo de ação 3D feito em Unity 6 com URP.

## Como abrir

1. Abra o projeto pelo Unity Hub usando a versão **6000.6.10f1** indicada em `ProjectSettings/ProjectVersion.txt`.
2. Abra `Assets/Scenes/SampleScene.unity`.
3. Pressione **Play**.

Essa é a única cena habilitada atualmente em `ProjectSettings/EditorBuildSettings.asset`.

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
│       └── UI/
└── Project/Editor/   # Preparação da Aula 1
```

Os scripts de preparação no Editor aparecem no menu `bip_project`. Eles ajudam a montar e configurar elementos da cena; não são necessários para iniciar a `SampleScene` já configurada.
