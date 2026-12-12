# Купальская ноч

[Музыка главного меню](../../Assets/Main/General/MenuAudio/KupalskajaNoc.wav) длится 1 минуту 40 секунд. Один цикл занимает 40 тактов в размере 6/8. В конце остаётся послезвучие струнных, которое переходит в начало темы. Для повтора нужен весь файл без паузы и обрезки.

Мелодия и аранжировка написаны для игры. Тембры белорусских цимбал и дудки синтезированы. Партии скрипки и виолончелей собраны из отдельных нот [VS Chamber Orchestra 2 Community Edition](https://github.com/sgossner/VSCO-2-CE) по [лицензии CC0](https://github.com/sgossner/VSCO-2-CE/blob/master/LICENSE). Записи сделали Sam Gossner и Simon Dalzell, подготовкой сэмплов занимался Elan Hickler. Звуки нажатий синтезированы отдельно.

## Настройка в Unity

<<<<<<< Updated upstream
В сцене [MainMenu](../../Assets/Main/MainMenu/MainMenu.unity) у компонента MainMenu есть два независимых параметра. Music Volume задаёт начальную громкость музыки (0,52), Button Volume — громкость кнопок (0,55).

В правом верхнем углу находится [«Золотая нить»](MusicVolume/Thread.png). Перетащите ромб влево, чтобы увеличить громкость, или вправо, чтобы уменьшить. Щелчок по динамику [отключает музыку](MusicVolume/ThreadMuted.png), повторный возвращает предыдущую громкость. В окнах выбора уровня и авторов регулятор скрыт.

Объект `Main Menu → Music volume` содержит [MusicVolumeControl](../../Assets/Main/MainMenu/MusicVolumeControl.cs). Настройки игрока хранятся в PlayerPrefs под ключами `MainMenu.MusicLevel` и `MainMenu.MusicMuted`. Сохранённый уровень имеет приоритет над начальным значением из инспектора.
=======
В сцене [MainMenu](../../Assets/Main/MainMenu/MainMenu.unity) на компоненте MainMenu есть два независимых регулятора. Music Volume задаёт уровень фоновой музыки, Button Volume — уровень кнопок. Значения при запуске составляют 0,52 и 0,55 соответственно. Чтобы их изменить, выставьте нужные значения в инспекторе до запуска сцены.
>>>>>>> Stashed changes

| Действие | Звук |
| --- | --- |
| Начать игру | [Confirm](../../Assets/Main/General/MenuAudio/Confirm.wav) |
| Авторы, выход | [Select](../../Assets/Main/General/MenuAudio/Select.wav) |
| Стрелка назад, Esc | [Back](../../Assets/Main/General/MenuAudio/Back.wav) |
