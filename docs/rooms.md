# Комнаты ПВЗ (realistic horror blockout)

Три комнаты в реалистичной тёмной стилистике по референсам: грязный бетон, потемневшие доски, изношенный пол, приглушённый свет. Геометрия — примитивы, поверхности — CC0 PBR-текстуры.

## Что в репозитории

- `Assets/Editor/PVZRoomBuilder.cs` — editor-скрипт, собирающий комнаты и сохраняющий их в префабы.
- `Assets/PVZ/Textures/` — текстуры Poly Haven (CC0), 1K JPG: diffuse, normal (OpenGL), roughness.
- `docs/rooms.md` — этот файл.

## Как собрать в Unity

1. Открой Unity 2022.3 LTS и добавь папку `Assets` из этого репозитория в проект.
2. В меню выбери `PVZ > Build Room Assets`.
3. Скрипт выставит нормал-карты в режим Normal Map, включит Repeat и сохранит префабы:
   - `Assets/PVZ/Rooms/PVZ_Room_Counter.prefab` — вход + стойка выдачи + парковка за окном;
   - `Assets/PVZ/Rooms/PVZ_Room_OfficeFitting.prefab` — офис с CRT-мониторами камер + примерочная с 2 кабинами;
   - `Assets/PVZ/Rooms/PVZ_Room_Warehouse.prefab` — склад со стеллажами, запираемой дверью и укрытием.
4. Перетащи префабы в сцену. Компоненты зон (`OrderCounter`, `CameraStation`, `FittingRoom`, `WarehouseDoor`, `HidingSpot`) на якорях не висят — назначаются вручную, чтобы не было незаполненных ссылок.

## Якоря (empty GameObjects)

- Counter: `Counter Point`, `Player Point`, `Exit Point`, `Parking Point`, `CAM Counter`.
- Office/Fitting: `Camera Station`, `Peek Point`, `Client Spot Fitting`, `CAM 1 Office`, `CAM 2 Hall`.
- Warehouse: `Warehouse Door Point`, `Hide Point`, `CAM 3 Warehouse`.

## Текстуры и лицензии

Все текстуры — [Poly Haven](https://polyhaven.com), лицензия **CC0** (public domain, атрибуция не обязательна):

- `concrete_wall_006` — стены: https://polyhaven.com/a/concrete_wall_006
- `dark_planks` — доски, двери, мебель: https://polyhaven.com/a/dark_planks
- `concrete_floor_worn_001` — пол: https://polyhaven.com/a/concrete_floor_worn_001
- `metal_plate` — металлические двери и стеллажи: https://polyhaven.com/a/metal_plate

Файлы скачаны с `dl.polyhaven.org` (1K JPG). Для финального рендера можно заменить на 4K/8K теми же именами файлов.

## Ограничения

- Unity в песочнице недоступен: код не компилировался и не запускался в редакторе. Перед использованием проверь компиляцию в Unity.
- В материалах используется shader Standard: diffuse + normal, гладкость постоянная низкая. Roughness-карты лежат в папках текстур и пока не подключены к шейдеру.
- Потолков нет (как в блок-ауте), чтобы было видно интерьер; светильники висят на шнуре до высоты стен.
- `.meta`-файлы сгенерируются Unity при импорте.
