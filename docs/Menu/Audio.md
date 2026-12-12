# Купальская ноч

[Музыка главного меню](../../Assets/Main/General/MenuAudio/KupalskajaNoc.wav) длится 1 минуту 40 секунд. Один цикл занимает 40 тактов в размере 6/8. В конце остаётся послезвучие струнных, которое переходит в начало темы. Для повтора нужен весь файл без паузы и обрезки.

Мелодия и аранжировка написаны для игры. Тембры белорусских цимбал и дудки синтезированы. Партии скрипки и виолончелей собраны из отдельных нот [VS Chamber Orchestra 2 Community Edition](https://github.com/sgossner/VSCO-2-CE) по [лицензии CC0](https://github.com/sgossner/VSCO-2-CE/blob/master/LICENSE). Записи сделали Sam Gossner и Simon Dalzell, подготовкой сэмплов занимался Elan Hickler. Звуки нажатий синтезированы отдельно.

## Настройка в Unity

В сцене [MainMenu](../../Assets/Main/MainMenu/MainMenu.unity) на компоненте MainMenu есть два независимых регулятора. Music Volume задаёт уровень фоновой музыки, Button Volume — уровень кнопок. Значения при запуске составляют 0,52 и 0,55 соответственно. Чтобы их изменить, выставьте нужные значения в инспекторе до запуска сцены.

| Действие | Звук |
| --- | --- |
| Начать игру | [Confirm](../../Assets/Main/General/MenuAudio/Confirm.wav) |
| Авторы, выход | [Select](../../Assets/Main/General/MenuAudio/Select.wav) |
| Стрелка назад, Esc | [Back](../../Assets/Main/General/MenuAudio/Back.wav) |
