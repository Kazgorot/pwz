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

В Unity выбери `PVZ > Build Blockout Scene`. Editor-скрипт создаст `Assets/Scenes/PVZBlockout.unity` с помещениями, игроком, интерактивными зонами, обычным и аномальным клиентом.

Unity в песочнице недоступен, поэтому код не компилировался и не запускался в редакторе.

## Управление

- `WASD` — движение.
- Мышь — look.
- `E` — взаимодействие.
- `R` — отказать у стойки.
- `L` — запереть дверь со складом.
- `Esc` — освободить/захватить курсор.
