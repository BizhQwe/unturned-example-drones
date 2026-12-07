# ExampleDrones

[English](README.md) | **Русский**

Открытый шаблон мода военных дронов для Unturned с примерами дрона-носителя со сбросом и ударного дрона-камикадзе, собранными полностью на стандартных **Unturned ModHooks**, физике Unity и серверном плагине **RocketMod**.

[![Unity](https://img.shields.io/badge/Unity-2022.3.62f3-black.svg)](https://unity.com/)
[![Unturned](https://img.shields.io/badge/Unturned-MasterBundle%20v6-2563eb.svg)](https://docs.smartlydressedgames.com/)
[![RocketMod](https://img.shields.io/badge/RocketMod-.NET%204.8-512bd4.svg)](https://github.com/SmartlyDressedGames/Legally-Distinct-Missile)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

---

## О проекте

Реализация полноценных управляемых дронов в Unturned без клиентских модов требует точной связки физики транспорта, отвязанного сиденья оператора, живых RenderTexture-мониторов, зон потери сигнала и триггеров турели. **ExampleDrones** предоставляет чистый Unity-проект, готовый экспортированный MasterBundle и серверный RocketMod-плагин — как учебный пример и базу для собственных дронов.

> **Заглушки моделей:** у всех `.fbx` моделей в этом шаблоне намеренно удалена UV-развёртка (`LayerElementUV`), а альбедо-текстуры залиты однотонным синим цветом, чтобы репозиторий использовался именно как технический шаблон. Перед публикацией собственного мода замените меши и текстуры на свои.

---

## Возможности

- **DropDrone (`55005`)** — квадрокоптер со сбросом (встроенный `ProjectilePool` на 60 зарядов `Rocket` с эффектом `DropPayloadExplosion`), подвесами `DropPayloadBarricade`, 10-ступенчатым наклоном камеры, зумом и тепловизором.
- **KamikazeDrone (`55000`)** — высокоскоростной одноразовый дрон-камикадзе с выделенной боевой турелью подрыва (`KamikazeController`) и многоуровневым `ExplosionSpawner`.
- **Ломающиеся винты** — отдельные триггеры столкновения на каждом луче (`Propeller0`–`Propeller3`) ломают конкретный винт с обломками, звуком поломки, звуком повреждённого мотора и асимметричным креном.
- **14 уровней помех сигнала** — вложенные триггеры дальности постепенно накладывают шейдерные помехи (`level-0`–`level-13`), звук слабого сигнала и полное пропадание видео на пределе дистанции.
- **Без клиентского кода** — 100% стандартные Unturned ModHooks и компоненты Unity.
- **Серверный плагин RocketMod (`ExampleDronesFix`)** — в репозитории лежат и скомпилированная DLL, и чистые исходники C# для снятия ограничения дальности прорисовки игроков и подгрузки регионов баррикад вокруг дрона в мультиплеере.

---

## Быстрый старт

### 1. Установка мода (одиночная игра / сервер)

1. Скопируйте папку [`Mod/ExampleDrones`](Mod/ExampleDrones) в:
   - **Одиночная игра:** `<Unturned>/Sandbox/ExampleDrones`
   - **Выделенный сервер:** `<Unturned>/Servers/<ServerName>/Bundles/ExampleDrones` (или загрузите в Steam Workshop)
2. Запустите Unturned (с включёнными читами в одиночной игре) и выдайте предметы командами:

| Ассет | Команда | Назначение |
|---|---|---|
| Дрон со сбросом (предмет) | `/give 55005` | Поставить на землю — спавнит транспорт `DropDrone` (`55005`) |
| Заряд сброса (баррикада) | `/give 55300` | Подвесной боеприпас (`DropPayloadBarricade`) |
| Дрон-камикадзе (предмет) | `/give 55000` | Поставить на землю — спавнит транспорт `KamikazeDrone` (`55000`) |
| Пульт управления (турель) | `/give 55100` | Автоматически установлен на `DropDrone` (`Turret_0_Item_ID 55100`) |
| Пульт камикадзе (турель) | `/give 55101` | Автоматически установлен на `KamikazeDrone` (`Turret_0_Item_ID 55101`) |
| Батарея пульта (магазин) | `/give 55200` | Питание турели обоих пультов |

Прямой спавн техники: `/vehicle 55005` или `/vehicle 55000`.

### 2. Установка плагина RocketMod (для мультиплеера)

В мультиплеере Unturned клиент получает обновления игроков и построек только вокруг физической позиции персонажа. Чтобы пилот дрона видел цели и базы на большой дистанции:

1. Скопируйте [`Plugin/ExampleDronesFix.dll`](Plugin/ExampleDronesFix.dll) в `<Server>/Rocket/Plugins/`.
2. Запустите сервер для генерации `ExampleDronesFix.configuration.xml`:
   ```xml
   <Config>
     <AllPlayerRenderUnlimiter>false</AllPlayerRenderUnlimiter>
     <BarricadeRefreshIntervalSeconds>2</BarricadeRefreshIntervalSeconds>
     <BarricadeRegionRadius>3</BarricadeRegionRadius>
     <VehicleIds>
       <unsignedShort>55000</unsignedShort>
       <unsignedShort>55005</unsignedShort>
     </VehicleIds>
   </Config>
   ```
3. Если измените ID дронов, добавьте новые ID в `<VehicleIds>`.

---

## Как это устроено

Вся клиентская логика построена на стандартных Unturned ModHooks (`VehicleEventHook`, `VehicleTurretEventHook`, `ActivationEventHook`, `CollisionEventHook`, `TimerEventHook`, `DestroyEventHook`, `BarricadeDestroyerComponent`, `EffectSpawner`, `ExplosionSpawner`, `Rocket`) и штатных компонентах Unity (`ConfigurableJoint`, `ConstantForce`, `Animator`, `RenderTexture`).

1. **Спавн через баррикаду:** `DropDroneBarricade` (`55005`) и `KamikazeDroneBarricade` (`55000`) используют `Build Vehicle` + `Explosion <ID_транспорта>`, автоматически создавая транспорт при установке.
2. **Оператор и полёт:** оба дрона работают как `Engine Plane` (`LockMouse`, `Reclined`). `Seat_0` и `LaptopLods` остаются на точке запуска (`SeatAnchor` / `PlayerRemoteSeat`), а корпус дрона летит независимо. `EngineHoverMode` включает `ConfigurableJoint` + `ConstantForce` для зависания.
3. **Двигатель и звук:** контроллер `engine-torque.controller` управляется параметрами `IsOff`, `IsIdling`, `IsRunning` и синхронно меняет скорость вращения винтов и параметры `DroneEngineAudio` (громкость/питч).
4. **Наклон камеры, зум и тепловизор:** `camera-rotation.controller` переключает 10 углов наклона (`CameraRotation0`–`CameraRotation9`) на объекте `Rotation`. Камеры рендерят картинку в `standard-camera.renderTexture` и `thermal-camera.renderTexture` через связку шейдеров `thermal-projector.shader` + `thermal-monitor.shader`.
5. **Потеря сигнала:** 14 зон дальности (`Level0`–`Level13`) переключают материалы помех `MonitorNoise/level-0.mat`–`level-13.mat`, включают звуки `LowSignalAudioSource` / `NoSignalAudioSource` и экран `NoSignal` на пределе дальности.
6. **Сброс и подрыв:**
   - **DropDrone** сбрасывает снаряды `Rocket` (`explosion: 55002` -> `DropPayloadExplosion`) по выстрелу из турели `DroneController` (`55100`).
   - **KamikazeDrone** подрывается через турель `KamikazeController` (`55101`, `Invulnerable`, `Vehicle_Damage 1750`, `Player_Damage 500`) и три вложенных кольца `ExplosionSpawner`.
7. **Серверная прорисовка (`ExampleDronesFix`):** работает строго в основном потоке Unity (`Update()`), включает `Player.ServerAllowKnowledgeOfAllClientPositions` на время пилотирования дронов из `VehicleIds` и периодически отправляет клиенту регионы `BarricadeManager.regions` вокруг текущей позиции дрона.

---

## Таблица ID

| Папка ассета | Тип | ID | Связи |
|---|---|---|---|
| `Vehicles/DropDrone` | Vehicle | `55005` | `Turret_0_Item_ID 55100` |
| `Items/Barricades/DropDroneBarricade` | Barricade (`Build Vehicle`) | `55005` | `Explosion 55005` |
| `Items/Barricades/DropPayloadBarricade` | Barricade (`Build Door`) | `55300` | — |
| `Vehicles/KamikazeDrone` | Vehicle | `55000` | `Turret_0_Item_ID 55101` |
| `Items/Barricades/KamikazeDroneBarricade` | Barricade (`Build Vehicle`) | `55000` | `Explosion 55000` |
| `Items/Guns/DroneController` | Gun (`Turret`) | `55100` | `Magazine 55200`, `Caliber 55100` |
| `Items/Guns/KamikazeController` | Gun (`Turret`) | `55101` | `Magazine 55200`, `Caliber 55100` |
| `Items/Magazines/ControllerBattery` | Magazine | `55200` | `Caliber_0 55100` |
| `Effects/KamikazeExplosion` | Effect | `55000` | — |
| `Effects/DropPayloadExplosion` | Effect | `55002` | `explosion: 55002` в `DropDrone/Vehicle.prefab` |

---

## Структура репозитория

```text
ExampleDrones/
├── Assets/
│   ├── ExampleDrones/
│   │   ├── Bundles/                 # Корень MasterBundle (example-drones.masterbundle)
│   │   │   ├── Effects/
│   │   │   ├── Items/
│   │   │   └── Vehicles/
│   │   ├── Content/                 # Модели, материалы, текстуры, звуки, анимации, шейдеры, UI
│   │   │   ├── DropDrone/
│   │   │   ├── DropPayload/
│   │   │   ├── KamikazeDrone/
│   │   │   └── Shared/
│   │   └── Editor/
│   │       └── ExportExampleDrones.cs
│   └── ThirdParty/                  # Unturned SDK
├── Mod/
│   └── ExampleDrones/               # Экспортированный MasterBundle + .dat конфиги
├── Plugin/
│   ├── ExampleDronesFix.dll         # Скомпилированный плагин RocketMod (.NET Framework 4.8)
│   └── Source/                      # Исходный код плагина (ExampleDronesFix.sln)
├── Packages/
├── ProjectSettings/
├── LICENSE
├── README.md
└── README.ru.md
```

### Соглашение об именовании

- **Папки:** `PascalCase` (`DropDrone`, `KamikazeDrone`, `MonitorNoise`, `Shared`).
- **Ресурсные файлы и MasterBundle:** `kebab-case` без тавтологии (`DropDrone/Models/body.fbx`, `Materials/base-color.mat`, `Audio/Drone/engine-0.wav`, `example-drones.masterbundle`).
- **Игровые объекты (GameObjects):** `PascalCase` (`DroneHud`, `Propeller0Lods`, `AngleSlider`, `ThermalVisionEnable`).
- **Системные исключения движка (не переименовывать):**
  - Имена префабов Unturned: `Vehicle.prefab`, `Barricade.prefab`, `Item.prefab`, `Animations.prefab`, `Magazine.prefab`, `Projectile.prefab`, `Effect.prefab`.
  - Конфиги: `MasterBundle.dat`, `English.dat`, `<ИмяПапки>.dat`.
  - Служебные GameObject-хуки и пути анимаций: `Seat_0`, `Turret_0`, `Clip_0`–`Clip_8`, `Model_0`, `Model_1`, `Aim`, `Bumper`, `Sirens`, `Taillights`, `Nav`, `Center`, `Tire`, `Steer`, `Hinge`, `Door`, `Fire`, `Smoke_0`, `Smoke_1`, `Rotation`, `DroneEngineAudio`, `Skeleton`.

---

## Сборка и доработка

### Требования

- **Unity `2022.3.62f3`** с модулями Linux и macOS Build Support (для мультиплатформенного MasterBundle).
- **Visual Studio 2022+ / MSBuild (.NET Framework 4.8)** для пересборки плагина RocketMod.

### Экспорт MasterBundle из Unity

1. Откройте корень репозитория в **Unity 2022.3.62f3**.
2. Замените модели и текстуры в `Assets/ExampleDrones/Content/` и задайте собственные GUID и ID в `.dat` файлах внутри `Mod/ExampleDrones/`.
   - При смене ID эффекта `DropPayloadExplosion` (`55002`) обновите поле `explosion` у компонентов `Rocket` в `Assets/ExampleDrones/Bundles/Vehicles/DropDrone/Vehicle.prefab`.
3. Выберите **`Window -> Unturned -> Export ExampleDrones`** — бандл `example-drones.masterbundle` (Windows, Linux, macOS + `.hash` + `.manifest`) соберётся в `Mod/ExampleDrones/`.
   - Либо через CLI:
     ```bash
     Unity -batchmode -nographics -quit -projectPath . -executeMethod ExportExampleDrones.Build -exportPath "./Mod/ExampleDrones"
     ```

### Сборка плагина из исходников

```bash
msbuild Plugin/Source/ExampleDronesFix.csproj /p:Configuration=Release /t:Rebuild
```

Готовая библиотека появится в `Plugin/Source/bin/Release/ExampleDronesFix.dll`.

---

## Лицензия

Проект распространяется под лицензией MIT. Подробнее в файле [`LICENSE`](LICENSE).
