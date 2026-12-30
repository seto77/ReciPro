# ReciPro

[![Latest Release](https://img.shields.io/github/v/release/seto77/ReciPro?logo=github)](https://github.com/seto77/ReciPro/releases/latest)
[![Documentation](https://img.shields.io/badge/%F0%9F%93%96_Manual-11_languages-blue)](https://seto77.github.io/ReciPro/ru/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](https://github.com/seto77/ReciPro/blob/master/LICENSE.md)
[![GitHub Stars](https://img.shields.io/github/stars/seto77/ReciPro?style=social)](https://github.com/seto77/ReciPro/stargazers)

<!-- 260804Cl: ../../README.md (英語) の翻訳版。英語版を更新したら本ファイルも追随させること。 -->
[English](../../README.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Español](README.es.md) | [Italiano](README.it.md) | **Русский** | [简体中文](README.zh-Hans.md) | [繁體中文](README.zh-Hant.md) | [한국어](README.ko.md) | [Português](README.pt.md)

**Бесплатная программа для Windows с открытым исходным кодом для кристаллографии и электронной микроскопии.**

Выберите кристалл и поверните его мышью: трёхмерная структура, стереосеть и дифракционная картина меняются в реальном времени. Для того же кристалла ReciPro моделирует SAED, CBED, HRTEM, STEM, STEM-EDX и EBSD по динамической теории (метод блоховских волн). Программа также индексирует ваши экспериментальные картины SAED и EBSD.

### [⬇ Скачать](https://github.com/seto77/ReciPro/releases/latest) &nbsp;·&nbsp; [📖 Руководство](https://seto77.github.io/ReciPro/ru/) &nbsp;·&nbsp; [🆕 Что нового](https://seto77.github.io/ReciPro/ru/release-notes/) &nbsp;·&nbsp; [📝 Цитирование](#цитирование)

https://github.com/user-attachments/assets/6b0234dd-f2d6-49db-b146-bb74cf6021b6

| [<img src="../src/assets/readme/structure.png" width="270" alt="Трёхмерная структура">](https://seto77.github.io/ReciPro/ru/5-structure-viewer/) | [<img src="../src/assets/readme/saed-kikuchi.png" width="270" alt="SAED + полосы Кикучи">](https://seto77.github.io/ReciPro/ru/7-diffraction-simulator/) | [<img src="../src/assets/readme/cbed.png" width="270" alt="CBED">](https://seto77.github.io/ReciPro/ru/7-diffraction-simulator/3-cbed-simulation/) |
|:---:|:---:|:---:|
| **Трёхмерная структура**<br>шпинель | **SAED + полосы Кикучи**<br>шпинель [111] | **CBED**<br>кремний [111] |
| [<img src="../src/assets/readme/stem-edx.png" width="270" alt="Карта STEM-EDX">](https://seto77.github.io/ReciPro/ru/9-hrtem-stem-simulator/2-stem-simulation/) | [<img src="../src/assets/readme/ebsd.png" width="270" alt="EBSD">](https://seto77.github.io/ReciPro/ru/12-ebsd-simulation/) | [<img src="../src/assets/readme/symmetry.png" width="270" alt="Диаграммы пространственных групп">](https://seto77.github.io/ReciPro/ru/2-symmetry-information/) |
| **Карта STEM-EDX**<br>Al-K, шпинель [110] | **EBSD**<br>шпинель, 20 кВ | **Диаграммы пространственных групп**<br>*P*4₂/*mnm* |

## Новое в 2026 году

* **Работа с ReciPro через ИИ-ассистента** (предварительная версия). Зарегистрируйте ReciPro в Claude, ChatGPT (Codex) или Google Antigravity и сформулируйте задачу обычными словами: *«Рассчитай динамическую картину SAED кварца вдоль [0001] при 200 кВ для толщин от 10 до 200 нм».* Расчёт выполняется на вашем компьютере. [Настройка](https://seto77.github.io/ReciPro/ru/20-macro/4-ai-mcp/)
* **Индексирование ваших картин EBSD.** Загрузите экспериментальную картину, найдите ориентацию, автоматически откалибруйте геометрию детектора и сравните картину с динамическим расчётом. [EBSD](https://seto77.github.io/ReciPro/ru/12-ebsd-simulation/)
* **Карты элементов STEM-EDX** для оболочек K, L и M, рассчитываемые вместе с изображением STEM. Вдоль осей зон с малыми индексами новый метод STEM (*Общая матрица*) обходится без интерполяции между направлениями падения. [STEM](https://seto77.github.io/ReciPro/ru/9-hrtem-stem-simulator/2-stem-simulation/)
* **ALCHEMI** (предварительная версия). Рассчитайте, как выход рентгеновского излучения каждой атомной позиции меняется при наклоне кристалла, чтобы выяснить, какую позицию занимает примесный атом. [ALCHEMI](https://seto77.github.io/ReciPro/ru/7-diffraction-simulator/4-alchemi-simulation/)
* **Диаграммы пространственных групп и отношения группа–подгруппа.** Изображайте элементы симметрии как в *International Tables* Vol. A или прямо на трёхмерной структуре и прослеживайте подгруппы и надгруппы по деревьям Бернигхаузена. [Симметрия](https://seto77.github.io/ReciPro/ru/2-symmetry-information/)
* **Удобнее работать и готовить публикации.** 11 языков, тёмная тема, собственные пакеты для Windows on Arm, рисунки в SVG и PDF, трёхмерные модели в 3MF, STL и GLB.

Все изменения перечислены в [примечаниях к выпускам](https://seto77.github.io/ReciPro/ru/release-notes/).

## Что можно делать

| Задача | Возможности ReciPro |
|---|---|
| **Найти кристалл** | Более 21 000 структур (AMCSD) входят в комплект и доступны без подключения к интернету; ещё около 535 000 (COD) можно загрузить дополнительно; импорт CIF и AMC. [База данных](https://seto77.github.io/ReciPro/ru/1-crystal-database/) |
| **Рассмотреть структуру** | Атомы, связи, полиэдры, плоскости решётки, огранка кристаллов и элементы симметрии в 3D; видео вращения. [Просмотр структуры](https://seto77.github.io/ReciPro/ru/5-structure-viewer/) |
| **Работать с симметрией** | Все 230 пространственных групп в 530 установках: позиции Уайкоффа, правила погасания, переход между установками, подгруппы и надгруппы. [Симметрия](https://seto77.github.io/ReciPro/ru/2-symmetry-information/) |
| **Построить направления и плоскости** | Сетки Вульфа и Шмидта с большими кругами, сохранение в векторном формате. [Стереосеть](https://seto77.github.io/ReciPro/ru/6-stereonet/) |
| **Моделировать дифракцию** | Электроны: SAED, прецессия (PED), CBED, LACBED, полосы Кикучи. Рентгеновские лучи и нейтроны: картины монокристаллов и кольца Дебая; рентгеновская прецессионная камера и обратная съёмка Лауэ. [Симулятор дифракции](https://seto77.github.io/ReciPro/ru/7-diffraction-simulator/) |
| **Моделировать изображения TEM и STEM** | HRTEM с линейной или нелинейной (TCC) моделью формирования изображения; STEM в режимах BF, ABF, LAADF и HAADF; STEM-EDX; серии по толщине и дефокусировке. [HRTEM](https://seto77.github.io/ReciPro/ru/9-hrtem-stem-simulator/1-hrtem-simulation/), [STEM](https://seto77.github.io/ReciPro/ru/9-hrtem-stem-simulator/2-stem-simulation/) |
| **Моделировать сигналы РЭМ** | Картины EBSD, взвешенные по распределениям обратно рассеянных электронов из метода Монте-Карло; траектории электронов. [EBSD](https://seto77.github.io/ReciPro/ru/12-ebsd-simulation/), [Траектории](https://seto77.github.io/ReciPro/ru/8-electron-trajectory/) |
| **Индексировать экспериментальные картины** | Изображения SAED (TIFF, DM3/DM4 и другие) с автоматическим поиском и аппроксимацией рефлексов; картины EBSD — поиск по Радону или по словарю. [Spot ID](https://seto77.github.io/ReciPro/ru/11-spot-id-v2/), [EBSD](https://seto77.github.io/ReciPro/ru/12-ebsd-simulation/) |
| **Спланировать наклон** | Углы гониометра или двухосного держателя, при которых ось зоны совпадает с направлением пучка. [Геометрия вращения](https://seto77.github.io/ReciPro/ru/4-rotation-geometry/) |
| **Найти данные о рассеянии** | Факторы рассеяния, поглощение, флуоресценция и тормозная способность для рентгеновских лучей, электронов и нейтронов. [Взаимодействие пучка](https://seto77.github.io/ReciPro/ru/3-beam-interaction/) |
| **Автоматизировать работу** | Макросы с синтаксисом Python: запуск из редактора, командной строки или другой программы. [Макрос](https://seto77.github.io/ReciPro/ru/20-macro/) |

Впервые работаете с ReciPro? Начните с [руководства](https://seto77.github.io/ReciPro/ru/). Уравнения, лежащие в основе расчётов, приведены в [приложении о методе блоховских волн](https://seto77.github.io/ReciPro/ru/appendix/a3-bloch-wave/). ReciPro использует правую [систему координат](https://seto77.github.io/ReciPro/ru/appendix/a1-coordinate-system/1-orientation/), совместимую с программным обеспечением EBSD компании Thermo Fisher Scientific.

## Установка

| Пакет | Для кого | Требования |
|---|---|---|
| [**ReciPro-setup.msi**](https://github.com/seto77/ReciPro/releases/latest/download/ReciPro-setup.msi) | Для большинства пользователей | Windows и [.NET Desktop Runtime 11.0](https://dotnet.microsoft.com/download/dotnet/11.0) |
| [**ReciPro-v.X.XXX.zip**](https://github.com/seto77/ReciPro/releases/latest) (портативный) | Для компьютеров, на которых нельзя устанавливать программы: распакуйте и запустите | Только Windows |
| [**arm64**: MSI и ZIP](https://github.com/seto77/ReciPro/releases/latest) (экспериментально) | Windows on Arm | MSI: .NET Desktop Runtime 11.0 (Arm64); ZIP: только Windows |

* **Windows показывает предупреждение?** SmartScreen или Smart App Control может предупреждать о программах, которые пока скачали немногие. Загружайте ReciPro только с [официальной страницы выпусков](https://github.com/seto77/ReciPro/releases/latest). Версии x64 имеют цифровую подпись; как её проверить, описано в [политике подписи кода](../../CODE_SIGNING.md).
* **macOS** официально не поддерживается, но сообщалось, что портативный ZIP для x64 работает на Apple Silicon через Wine. См. [руководство](https://github.com/Ryo-fkushima/ReciPro_macOS_memo) Ryo Fukushima (JAMSTEC) и раздел [Устранение неполадок](https://seto77.github.io/ReciPro/ru/troubleshooting/).

## Политика подписи кода

[<img src="https://signpath.org/assets/favicon-50x50.png" alt="SignPath" height="20">](https://about.signpath.io/) Бесплатная подпись кода для Windows предоставлена [SignPath.io](https://about.signpath.io/), сертификат — [SignPath Foundation](https://signpath.org/).

Начиная с версии 4.942 артефакты выпуска (установщик *ReciPro-setup.msi* и портативный *ReciPro.exe*) подписываются с помощью Windows Authenticode в рамках автоматизированного конвейера выпуска, а каждый запрос на подпись перед публикацией проверяется и вручную утверждается сопровождающим. Полная политика — включая область подписи, способ проверки установщика и порядок сообщения о подозрительных файлах — приведена в [CODE_SIGNING.md](../../CODE_SIGNING.md).

## Цитирование

Если вы используете ReciPro в исследованиях, пожалуйста, цитируйте:

> Seto, Y. & Ohtsuka, M. (2022). *J. Appl. Cryst.* **55**, 397–410. [doi:10.1107/S1600576722000139](https://doi.org/10.1107/S1600576722000139) ([PDF](https://github.com/seto77/ReciPro/blob/master/docs/ReciProSetoOhtsuka2022.pdf))

Если вы используете результаты STEM-EDX или ALCHEMI, цитируйте также набор данных по ионизации ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468)). Ссылка **Cite this repository** на боковой панели выдаёт описание статьи в форматах BibTeX и APA.

ReciPro разрабатывается с 2002 года и доступна на GitHub с 2020 года. Программу скачали более 37 000 раз, а статью процитировали более 200 раз (Dimensions, декабрь 2026 г.).

## Конфиденциальность

ReciPro работает на вашем компьютере. В программе нет телеметрии, и она не отправляет ваши данные. К интернету она подключается, только когда вы проверяете обновления или загружаете базу COD: база скачивается, если её нет на компьютере или она изменилась.

Интеграция с ИИ неактивна, пока вы её не зарегистрируете. Когда вы ею пользуетесь, текст чата и результаты ReciPro обычно передаются поставщику ИИ-ассистента. По умолчанию для ваших собственных файлов CIF ReciPro не передаёт координаты атомов, а также рассчитанные по ним рисунки и интенсивности. [Подробнее](https://seto77.github.io/ReciPro/ru/20-macro/4-ai-mcp/#own-crystals)

## Авторы, лицензия и источники данных

* Разработчики: [Yusuke Seto](https://yseto.net/en/home-e) и [Masahiro Ohtsuka](https://researchmap.jp/7000002999?lang=en). Вопросы и сообщения об ошибках можно оставить в разделе [Issues](https://github.com/seto77/ReciPro/issues).
* ReciPro распространяется по [лицензии MIT](../../LICENSE.md).
* Таблицы ионизации и один из наборов атомных факторов рассеяния взяты из [Temari](https://github.com/seto77/Temari) и распространяются отдельно по лицензии CC BY 4.0 ([doi:10.5281/zenodo.22643468](https://doi.org/10.5281/zenodo.22643468), [doi:10.5281/zenodo.22820415](https://doi.org/10.5281/zenodo.22820415)). ReciPro содержит их изменённые (переупакованные и заново квантованные) копии. См. [уведомления о стороннем ПО](../../THIRD-PARTY-NOTICES.md).
* Кристаллографические данные: AMCSD (Downs & Hall-Wallace, 2003, *Am. Mineral.* **88**, 247–250) и COD ([Gražulis et al., 2009](https://doi.org/10.1107/S0021889809016690); [2012](https://doi.org/10.1093/nar/gkr900)).
