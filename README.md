# Ночная смена: ПВЗ — Аномалии

## Текущий прототип

- `TZ.md` — согласованное ТЗ.
- `docs/blockout-pvz.png` — top-down blockout планировки.
- `Assets/Scripts` — first-person контроллер и интерактивные зоны.

## Настройка в Unity

1. Создай проект Unity 2022.3 LTS (3D).
2. Добавь папку `Assets/Scripts` из этого репозитория в проект.
3. На объекте игрока добавь `CharacterController`, `FirstPersonController` и `PlayerInteraction`.
4. Назначь камеру игрока полем `cameraTransform` у `FirstPersonController`.
5. Добавь компоненты зон на соответствующие объекты:
   - `OrderCounter` — стойка выдачи;
   - `CameraStation` — компьютер с камерами;
   - `FittingRoom` — примерочная;
   - `WarehouseDoor` — дверь со складом;
   - `ShiftManager` — объект управления сменой.

## Blockout сцена

Сначала в Unity выбери `PVZ > Create Human Blockout Prefab`, затем `PVZ > Build Blockout Scene`.
Editor-скрипты создадут `Assets/Prefabs/HumanBlockout.prefab` и `Assets/Scenes/PVZBlockout.unity` с расширенными комнатами, полом, стенами, потолком, текстурами, игроком, зонами и клиентами.

## Аномалии

`AnomalyController` содержит все 50 типов из `TZ.md`. Тип выбирается полем `kind` в inspector или в `PVZSceneBuilder`.

## Аудио и перезапуск

Scene builder подключает `footsteps.wav`, `jumpscare.wav` и `ambience.wav`. После победы или поражения нажми `Enter` для перезапуска. Сцену нужно добавить в Build Settings.

## Условия проигрыша

При 5 неправильных выдачах (заказ монстру или отказ человеку) включается последовательность: топот шагов → скример → поражение.

Монстр у двери появляется через 10 секунд; если дверь не заперта — скример и поражение.

Unity в песочнице недоступен, поэтому код не компилировался и не запускался в редакторе.

## Управление

- `WASD` — движение.
- Мышь — look.
- `E` — взаимодействие, спрятаться или подглядывать.
- `R` — отказать у стойки.
- `L` — запереть дверь со складом.
- `Esc` — освободить/захватить курсор.
