# Atividade 09 — Joints 2D e Effectors 2D (Unity)

Projeto desenvolvido para a disciplina **Jogos Digitais** demonstrando **4 tipos diferentes de Joints 2D** e **4 tipos diferentes de Effectors 2D** na Unity.

## Exemplos Implementados

### 4 Tipos de Joints 2D (`Cena 01_Joints2D` e `03_PlaygroundCompleto`)
1. **`HingeJoint2D`** — Catavento / hélice motorizada que gira continuamente em torno de um pivô fixo (`useMotor = true`).
2. **`SpringJoint2D`** — Bloco suspenso por mola elástica com oscilação amortecida (`distance`, `frequency`, `dampingRatio`) e desenho dinâmico de mola.
3. **`DistanceJoint2D`** — Pêndulo / bola de demolição que oscila mantendo distância fixa em relação ao ponto de ancoragem.
4. **`SliderJoint2D`** — Plataforma elevador restrita ao eixo vertical (`angle = 90`, `useLimits = true`, `useMotor = true`) com inversão automática nos limites.

### 4 Tipos de Effectors 2D (`Cena 02_Effectors2D` e `03_PlaygroundCompleto`)
1. **`PlatformEffector2D`** — Plataformas de mão única (*one-way*): o personagem atravessa pulando por baixo e pousa por cima.
2. **`SurfaceEffector2D`** — Esteira rolante motorizada que desloca o personagem e caixas automaticamente sobre a superfície.
3. **`AreaEffector2D`** — Túnel de vento vertical (`Is Trigger` + `Used By Effector`) que aplica força ascendente contínua na área.
4. **`PointEffector2D`** — Campo gravitacional / ímã atrator (`Is Trigger` + `Used By Effector`, `Force Magnitude` negativa) que puxa o personagem e objetos próximos para o centro.

## Como Abrir e Executar na Unity
1. Abra o **Unity Hub** → **Add** → **Add project from disk** e selecione esta pasta.
2. Abra com **Unity 2022.3 LTS** ou **Unity 6** (se o Hub avisar sobre versão diferente, clique para abrir com a versão instalada).
3. Ao abrir o projeto pela primeira vez, o script `Assets/Editor/Atividade09SceneBuilder.cs` gera automaticamente os sprites e as 3 cenas em `Assets/Scenes/` (também disponível manualmente no menu superior **`Atividade 09 → Reconstruir Cenas e Sprites`**).
4. Dê **Play** na cena `Assets/Scenes/03_PlaygroundCompleto.unity` (ou navegue entre `01_Joints2D` e `02_Effectors2D`).

## Controles
- **`A` / `D`** ou **`←` / `→`**: Mover personagem
- **`Espaço` / `W` / `↑`**: Pular
- **`E`**: Soltar caixa de física na posição do personagem (para testar Joints e Effectors)
- **`1` / `2` / `3`**: Trocar entre as cenas (`Joints`, `Effectors`, `Completo`)
- **`R`**: Reiniciar a cena atual
- **Botões no HUD superior**: Teletransportar a câmera/personagem rapidamente para cada estação ou trocar de cena
"# atividade09-joints-effectors" 
