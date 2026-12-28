using System.Collections.Generic;

namespace DiscordChatExporter.Gui.Localization;

public partial class LocalizationManager
{
    private static readonly IReadOnlyDictionary<string, string> RussianLocalization =
        new Dictionary<string, string>
        {
            // Dashboard
            [nameof(PullGuildsTooltip)] = "Получить список доступных серверов и каналов (Enter)",
            [nameof(SettingsTooltip)] = "Настройки",
            [nameof(LastMessageSentTooltip)] = "Последнее сообщение отправлено:",
            [nameof(TokenPlaceholderText)] = "Токен",
            // Token instructions (personal account)
            [nameof(TokenPersonalHeader)] = "Как получить токен для личного аккаунта:",
            [nameof(TokenPersonalTosWarning)] =
                "*  Автоматизация пользовательских аккаунтов формально нарушает Условия использования Discord — **действуйте на свой страх и риск**!",
            [nameof(TokenPersonalInstructions)] = """
                1. Откройте Discord в браузере и войдите в аккаунт
                2. Откройте любой сервер или канал личных сообщений
                3. Нажмите **Ctrl+Shift+I**, чтобы открыть инструменты разработчика
                4. Перейдите на вкладку **Network** (Сеть)
                5. Нажмите **Ctrl+R**, чтобы перезагрузить страницу
                6. Переключайтесь между каналами, чтобы вызвать сетевые запросы
                7. Найдите запрос, начинающийся с **messages**
                8. Выберите вкладку **Headers** (Заголовки) справа
                9. Прокрутите до раздела **Request Headers** (Заголовки запроса)
                10. Скопируйте значение заголовка **authorization**
                """,
            // Token instructions (bot)
            [nameof(TokenBotHeader)] = "Как получить токен для бота:",
            [nameof(TokenBotInstructions)] = """
                Токен создаётся при регистрации бота. Если вы его потеряли, создайте новый:

                1. Откройте [портал разработчика](https://discord.com/developers/applications) Discord
                2. Откройте настройки вашего приложения
                3. Перейдите в раздел **Bot** (Бот) слева
                4. В разделе **Token** нажмите **Reset Token** (Сбросить токен)
                5. Нажмите **Yes, do it!** и подтвердите вход
                *  Интеграции, использующие предыдущий токен, перестанут работать до обновления
                *  У бота должна быть включена опция **Message Content Intent**, чтобы читать сообщения
                """,
            [nameof(TokenHelpText)] =
                "Если у вас есть вопросы или проблемы, обратитесь к [документации](https://github.com/jdh-lololosha/DiscordChatExporter-ru/tree/main/.docs)",
            // Settings
            [nameof(SettingsTitle)] = "Настройки",
            [nameof(ThemeLabel)] = "Тема",
            [nameof(ThemeTooltip)] = "Предпочтительная тема интерфейса",
            [nameof(LanguageLabel)] = "Язык",
            [nameof(LanguageTooltip)] = "Предпочтительный язык интерфейса",
            [nameof(AutoUpdateLabel)] = "Автообновление",
            [nameof(AutoUpdateTooltip)] = "Проверять и устанавливать обновления при каждом запуске",
            [nameof(PersistTokenLabel)] = "Сохранять токен",
            [nameof(PersistTokenTooltip)] = """
                Сохранять последний использованный токен в файл, чтобы он не вводился заново при следующем запуске.
                **Внимание**: несмотря на шифрование токена, злоумышленник с доступом к вашему компьютеру может его извлечь.
                """,
            [nameof(RateLimitPreferenceLabel)] = "Соблюдение ограничений частоты запросов",
            [nameof(RateLimitPreferenceTooltip)] =
                "Учитывать рекомендуемые лимиты запросов Discord. При отключении учитываются только жёсткие лимиты (ответы 429).",
            [nameof(ShowThreadsLabel)] = "Показывать ветки",
            [nameof(ShowThreadsTooltip)] = "Какие типы веток показывать в списке каналов",
            [nameof(LocaleLabel)] = "Локаль",
            [nameof(LocaleTooltip)] = "Локаль для форматирования дат и чисел",
            [nameof(NormalizeToUtcLabel)] = "Привести к UTC",
            [nameof(NormalizeToUtcTooltip)] = "Нормализовать все временные метки к UTC+0",
            [nameof(ParallelLimitLabel)] = "Параллельность",
            [nameof(ParallelLimitTooltip)] = "Сколько каналов можно экспортировать одновременно",
            // Export Setup
            [nameof(ChannelsSelectedText)] = "каналов выбрано",
            [nameof(OutputPathLabel)] = "Путь сохранения",
            [nameof(OutputPathTooltip)] = """
                Путь к файлу или каталогу для сохранения.

                Если указан каталог, имена файлов будут сформированы автоматически на основе названий каналов и параметров экспорта.

                Путь к каталогу должен заканчиваться слешем, чтобы избежать неоднозначности.

                Доступные шаблонные переменные:
                **%g** — ID сервера
                **%G** — название сервера
                **%t** — ID категории
                **%T** — название категории
                **%c** — ID канала
                **%C** — название канала
                **%p** — позиция канала
                **%P** — позиция категории
                **%a** — дата «после»
                **%b** — дата «до»
                **%d** — текущая дата
                """,
            [nameof(FormatLabel)] = "Формат",
            [nameof(FormatTooltip)] = "Формат экспорта",
            [nameof(AfterDateLabel)] = "После (дата)",
            [nameof(AfterDateTooltip)] = "Включать только сообщения, отправленные после этой даты",
            [nameof(BeforeDateLabel)] = "До (дата)",
            [nameof(BeforeDateTooltip)] = "Включать только сообщения, отправленные до этой даты",
            [nameof(AfterTimeLabel)] = "После (время)",
            [nameof(AfterTimeTooltip)] =
                "Включать только сообщения, отправленные после этого времени",
            [nameof(BeforeTimeLabel)] = "До (время)",
            [nameof(BeforeTimeTooltip)] =
                "Включать только сообщения, отправленные до этого времени",
            [nameof(PartitionLimitLabel)] = "Лимит части файла",
            [nameof(PartitionLimitTooltip)] =
                "Разбивать результат на части по указанному количеству сообщений (например, '100') или размеру файла (например, '10mb')",
            [nameof(MessageFilterLabel)] = "Фильтр сообщений",
            [nameof(MessageFilterTooltip)] =
                "Включать только сообщения, соответствующие фильтру (например, 'from:foo#1234' или 'has:image'). Подробности в документации.",
            [nameof(ReverseMessageOrderLabel)] = "Обратный порядок",
            [nameof(ReverseMessageOrderTooltip)] =
                "Экспортировать сообщения в обратном хронологическом порядке (сначала новые)",
            [nameof(FormatMarkdownLabel)] = "Обрабатывать Markdown",
            [nameof(FormatMarkdownTooltip)] =
                "Обрабатывать markdown, упоминания и другие специальные токены",
            [nameof(DownloadAssetsLabel)] = "Скачивать вложения",
            [nameof(DownloadAssetsTooltip)] =
                "Скачивать ресурсы, упомянутые в экспорте (аватары, вложения, изображения в embed-сообщениях и т. д.)",
            [nameof(ReuseAssetsLabel)] = "Переиспользовать вложения",
            [nameof(ReuseAssetsTooltip)] =
                "Использовать ранее скачанные ресурсы, чтобы не делать повторные запросы",
            [nameof(AssetsDirPathLabel)] = "Каталог ресурсов",
            [nameof(AssetsDirPathTooltip)] =
                "Скачивать ресурсы в этот каталог. Если не указан, путь определяется на основе пути сохранения.",
            [nameof(AdvancedOptionsTooltip)] = "Показать расширенные параметры",
            [nameof(ExportButton)] = "ЭКСПОРТ",
            // Common buttons
            [nameof(CloseButton)] = "ЗАКРЫТЬ",
            [nameof(CancelButton)] = "ОТМЕНА",
            // Dialog messages
            [nameof(UnstableBuildTitle)] = "Предупреждение о нестабильной сборке",
            [nameof(UnstableBuildMessage)] = """
                Вы используете сборку для разработчиков {0}. Такие сборки не проходят полного тестирования и могут содержать ошибки.

                Автообновление для сборок для разработчиков отключено.

                Нажмите ПЕРЕЙТИ К РЕЛИЗАМ, чтобы скачать стабильную версию.
                """,
            [nameof(SeeReleasesButton)] = "ПЕРЕЙТИ К РЕЛИЗАМ",
            [nameof(UpdateDownloadingMessage)] = "Загрузка обновления до {0} v{1}...",
            [nameof(UpdateReadyMessage)] =
                "Обновление загружено и будет установлено при выходе из приложения",
            [nameof(UpdateInstallNowButton)] = "УСТАНОВИТЬ СЕЙЧАС",
            [nameof(UpdateFailedMessage)] = "Не удалось обновить приложение",
            [nameof(ErrorPullingGuildsTitle)] = "Ошибка получения списка серверов",
            [nameof(ErrorPullingChannelsTitle)] = "Ошибка получения списка каналов",
            [nameof(ErrorExportingTitle)] = "Ошибка экспорта канала(ов)",
            [nameof(SuccessfulExportMessage)] = "Успешно экспортировано канала(ов): {0}",
        };
}
