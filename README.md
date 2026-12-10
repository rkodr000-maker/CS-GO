# Mirage Mobile

Мобильный тактический шутер для Android на Unity 6.

## Текущая основа проекта
- Unity 6000.0.40f1.
- Контроллер игрока на CharacterController с видом от первого лица.
- Сенсорный HUD для Android: виртуальный джойстик, область поворота камеры и кнопка прыжка.
- Начальный серый блок-аут оригинальной карты в духе Mirage с площадками A и B.
- Базовые компоненты здоровья, ботов, перезарядки и цели-бомбы.

## Подключение мобильного управления
1. Добавить компонент `MobileControlsHUD` на пустой объект стартовой сцены.
2. На объект игрока добавить `CharacterController` и `PlayerMotor`.
3. Указать камеру игрока в поле `Camera Pivot` (или пометить камеру тегом MainCamera).
4. На Android HUD создаётся автоматически при запуске. Для проверки в Unity Editor включить `Show In Editor`.

Управление: левый джойстик — движение, свайп по правой части экрана — обзор, кнопка JUMP — прыжок. На ПК остаются стандартные оси Horizontal/Vertical и мышь.

## Android-сборка
GitHub Actions workflow `.github/workflows/android-build.yml` собирает APK вручную через **Actions → Unity Android build → Run workflow**. Для сборки должны быть настроены секреты Unity: `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`.

## Что ещё не готово
Это ранняя программная основа, а не готовая игра: полноценная игровая сцена, финальные 3D-модели и анимации, оружейная стрельба, сетевой режим, звуки, скины и оптимизация ещё требуют разработки и проверки на реальном Android-устройстве. Размер APK будет зависеть от реальных ресурсов, его нельзя честно обещать заранее.


## Android build

Pull request updates trigger the Unity Android build workflow. The repository must define the Unity license, email, and password Actions secrets before the build can complete. The generated APK is published as the `Mirage-Android` workflow artifact.
