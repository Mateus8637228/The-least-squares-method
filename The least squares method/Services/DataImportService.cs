using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using The_least_squares_method.Models;

namespace The_least_squares_method.Services
{
    /// <summary>
    /// Загрузка исходных точек из CSV, Excel (.xlsx / .xls) и Google Таблиц.
    /// Для .xlsx используется прямое чтение ZIP + XML, поэтому внешние драйверы
    /// и установленный Microsoft Office не нужны.
    /// </summary>
    public class DataImportService
    {
        private const int MaximumPoints = 100000;

        private static readonly XNamespace MainNamespace =
            "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

        private static readonly XNamespace DocumentRelationshipNamespace =
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        private static readonly XNamespace PackageRelationshipNamespace =
            "http://schemas.openxmlformats.org/package/2006/relationships";

        private static readonly HttpClient HttpClient = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            try
            {
                // .NET Framework 4.7.2 по умолчанию может не включать TLS 1.2.
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }
            catch (NotSupportedException)
            {
                // Если платформа не поддерживает TLS 1.2, оставляем настройки по умолчанию.
            }

            var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "User-Agent",
                "Mozilla/5.0 (compatible; LeastSquaresLab/1.0)");

            return client;
        }

        /// <summary>
        /// Загрузка точек из файла. Поддерживаются .csv, .txt, .xlsx, .xlsm и .xls.
        /// </summary>
        public List<DataPoint> ImportFromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не указан путь к файлу.", nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new InvalidOperationException("Файл не найден: " + filePath);
            }

            string extension = Path.GetExtension(filePath).ToLowerInvariant();

            try
            {
                switch (extension)
                {
                    case ".csv":
                    case ".txt":
                        return ParseDelimitedText(ReadTextFile(filePath), Path.GetFileName(filePath));

                    case ".xlsx":
                    case ".xlsm":
                        return ImportFromXlsx(filePath);

                    case ".xls":
                        return ImportFromXls(filePath);

                    default:
                        throw new InvalidOperationException(
                            "Неподдерживаемый формат файла «" + extension + "». " +
                            "Используйте CSV, XLSX или XLS.");
                }
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (IOException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось прочитать файл. Возможно, он открыт в другой программе.", exception);
            }
            catch (UnauthorizedAccessException exception)
            {
                throw new InvalidOperationException("Нет доступа к файлу: " + filePath, exception);
            }
        }

        /// <summary>
        /// Импорт из Google Таблиц по ссылке на документ.
        /// </summary>
        public async Task<List<DataPoint>> ImportFromGoogleSheetsAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new InvalidOperationException("Ссылка на Google Таблицу пуста.");
            }

            Match match = Regex.Match(
                url,
                @"docs\.google\.com/spreadsheets/d/([a-zA-Z0-9\-_]+)",
                RegexOptions.IgnoreCase);

            if (!match.Success)
            {
                throw new InvalidOperationException(
                    "Не удалось распознать ссылку на Google Таблицу. " +
                    "Ожидается ссылка вида https://docs.google.com/spreadsheets/d/…/edit.");
            }

            string spreadsheetId = match.Groups[1].Value;
            string exportUrl = "https://docs.google.com/spreadsheets/d/" + spreadsheetId + "/export?format=csv";

            Match gidMatch = Regex.Match(url, @"[?&#]gid=([0-9]+)", RegexOptions.IgnoreCase);

            if (gidMatch.Success)
            {
                exportUrl += "&gid=" + gidMatch.Groups[1].Value;
            }

            HttpResponseMessage response;

            try
            {
                response = await HttpClient.GetAsync(exportUrl).ConfigureAwait(false);
            }
            catch (TaskCanceledException exception)
            {
                throw new InvalidOperationException(
                    "Превышено время ожидания ответа от Google Таблиц. " +
                    "Проверьте подключение к интернету и повторите попытку.", exception);
            }
            catch (HttpRequestException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось подключиться к Google Таблицам. " +
                    "Проверьте подключение к интернету и правильность ссылки.", exception);
            }

            using (response)
            {
                int statusCode = (int)response.StatusCode;

                if (!response.IsSuccessStatusCode)
                {
                    if (statusCode == 401 || statusCode == 403)
                    {
                        throw new InvalidOperationException(
                            "Нет доступа к Google Таблице. Откройте доступ по ссылке " +
                            "(«Все, у кого есть ссылка» → «Просмотр») и попробуйте снова.");
                    }

                    if (statusCode == 404)
                    {
                        throw new InvalidOperationException(
                            "Google Таблица не найдена. Проверьте ссылку — возможно, документ удалён.");
                    }

                    throw new InvalidOperationException(
                        "Не удалось скачать Google Таблицу (HTTP " + statusCode + "). " +
                        "Проверьте ссылку и права доступа.");
                }

                string csv = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                string trimmed = csv.TrimStart('\uFEFF', ' ', '\t', '\r', '\n');

                if (trimmed.StartsWith("<", StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "Google вернул веб-страницу вместо данных. Скорее всего, таблица не открыта " +
                        "для просмотра по ссылке. Включите доступ «Все, у кого есть ссылка» → «Просмотр» " +
                        "и повторите попытку.");
                }

                return ParseDelimitedText(csv, "Google Таблицы");
            }
        }

        /// <summary>
        /// Разбор текста CSV / TSV с разделителями «;», «,» или табуляцией.
        /// Берутся первые два числовых значения в каждой строке.
        /// </summary>
        public List<DataPoint> ParseDelimitedText(string text, string sourceName)
        {
            if (text == null)
            {
                throw new InvalidOperationException("Источник данных пуст.");
            }

            text = text.TrimStart('\uFEFF');

            if (text.Trim().Length == 0)
            {
                throw new InvalidOperationException(
                    "Источник «" + sourceName + "» не содержит данных.");
            }

            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            List<string> meaningfulLines = lines
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Take(100000)
                .ToList();

            if (meaningfulLines.Count == 0)
            {
                throw new InvalidOperationException(
                    "Источник «" + sourceName + "» не содержит данных.");
            }

            char delimiter = DetectDelimiter(meaningfulLines);
            var points = new List<DataPoint>();

            foreach (string line in meaningfulLines)
            {
                List<string> fields = SplitDelimitedLine(line, delimiter);
                var numbers = new List<double>(2);

                foreach (string field in fields)
                {
                    double number;

                    if (NumberParser.TryParse(field.Trim().Trim('"'), out number))
                    {
                        numbers.Add(number);

                        if (numbers.Count == 2)
                        {
                            break;
                        }
                    }
                }

                if (numbers.Count >= 2)
                {
                    points.Add(new DataPoint(numbers[0], numbers[1]));

                    if (points.Count > MaximumPoints)
                    {
                        throw new InvalidOperationException(
                            "Слишком много строк: допустимо не более " + MaximumPoints + " точек.");
                    }
                }
            }

            if (points.Count == 0)
            {
                throw new InvalidOperationException(
                    "В источнике «" + sourceName + "» не найдено числовых данных. " +
                    "Ожидались два числовых столбца X и Y.");
            }

            return points;
        }

        private static string ReadTextFile(string filePath)
        {
            byte[] bytes = File.ReadAllBytes(filePath);

            try
            {
                var utf8 = new UTF8Encoding(false, true);
                return utf8.GetString(bytes).TrimStart('\uFEFF');
            }
            catch (DecoderFallbackException)
            {
                // Файл сохранён в ANSI / Windows-1251.
                return Encoding.Default.GetString(bytes);
            }
        }

        private static char DetectDelimiter(IList<string> lines)
        {
            char[] candidates = { ';', '\t', ',' };
            int sampleCount = Math.Min(lines.Count, 30);
            char bestDelimiter = ',';
            int bestScore = -1;

            foreach (char candidate in candidates)
            {
                int score = 0;

                for (int i = 0; i < sampleCount; i++)
                {
                    if (CountOutsideQuotes(lines[i], candidate) > 0)
                    {
                        score++;
                    }
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    bestDelimiter = candidate;
                }
            }

            return bestDelimiter;
        }

        private static int CountOutsideQuotes(string line, char delimiter)
        {
            int count = 0;
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char symbol = line[i];

                if (symbol == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (symbol == delimiter && !inQuotes)
                {
                    count++;
                }
            }

            return count;
        }

        private static List<string> SplitDelimitedLine(string line, char delimiter)
        {
            var fields = new List<string>();
            var builder = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char symbol = line[i];

                if (symbol == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        builder.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (symbol == delimiter && !inQuotes)
                {
                    fields.Add(builder.ToString());
                    builder.Length = 0;
                }
                else
                {
                    builder.Append(symbol);
                }
            }

            fields.Add(builder.ToString());

            return fields;
        }

        private static List<DataPoint> ImportFromXlsx(string filePath)
        {
            try
            {
                using (ZipArchive archive = ZipFile.OpenRead(filePath))
                {
                    List<string> sharedStrings = ReadSharedStrings(archive);
                    string sheetPath = ResolveFirstSheetPath(archive);
                    string sheetXml = ReadArchiveText(archive, sheetPath);

                    if (sheetXml == null)
                    {
                        throw new InvalidOperationException(
                            "В книге Excel не найден лист с данными.");
                    }

                    return ParseWorksheet(sheetXml, sharedStrings);
                }
            }
            catch (InvalidDataException exception)
            {
                throw new InvalidOperationException(
                    "Файл повреждён или не является книгой Excel (.xlsx).", exception);
            }
        }

        private static List<DataPoint> ImportFromXls(string filePath)
        {
            // Для устаревшего формата .xls пробуем OleDb. Драйверы Office на компьютере
            // могут отсутствовать, поэтому ниже предусмотрено понятное сообщение.
            string[] providers = { "Microsoft.ACE.OLEDB.12.0", "Microsoft.Jet.OLEDB.4.0" };
            Exception lastException = null;

            foreach (string provider in providers)
            {
                string extendedProperties = provider.IndexOf("ACE", StringComparison.OrdinalIgnoreCase) >= 0
                    ? "Excel 12.0 Xml;HDR=NO;IMEX=1"
                    : "Excel 8.0;HDR=NO;IMEX=1";

                string connectionString = string.Format(
                    CultureInfo.InvariantCulture,
                    "Provider={0};Data Source=\"{1}\";Extended Properties=\"{2}\";",
                    provider,
                    filePath,
                    extendedProperties);

                try
                {
                    using (var connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();

                        DataTable schema = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                        if (schema == null || schema.Rows.Count == 0)
                        {
                            throw new InvalidOperationException("В книге Excel не найдено листов.");
                        }

                        string sheetName = Convert.ToString(schema.Rows[0]["TABLE_NAME"]);

                        using (var command = new OleDbCommand("SELECT * FROM [" + sheetName + "]", connection))
                        using (OleDbDataReader reader = command.ExecuteReader())
                        {
                            List<DataPoint> points = ReadPointsFromReader(reader, "Excel (.xls)");

                            if (points.Count == 0)
                            {
                                throw new InvalidOperationException(
                                    "В файле Excel не найдено числовых данных в первых двух столбцах.");
                            }

                            return points;
                        }
                    }
                }
                catch (Exception exception)
                {
                    lastException = exception;
                }
            }

            throw new InvalidOperationException(
                "Не удалось прочитать файл .xls. Установите драйвер Microsoft Access Database " +
                "Engine либо пересохраните книгу в формат .xlsx или .csv.", lastException);
        }

        private static List<DataPoint> ReadPointsFromReader(IDataReader reader, string sourceName)
        {
            var points = new List<DataPoint>();
            int fieldCount = reader.FieldCount;

            while (reader.Read())
            {
                var numbers = new List<double>(2);

                for (int i = 0; i < fieldCount; i++)
                {
                    if (reader.IsDBNull(i))
                    {
                        continue;
                    }

                    double number;

                    if (NumberParser.TryParse(Convert.ToString(reader.GetValue(i), CultureInfo.InvariantCulture), out number))
                    {
                        numbers.Add(number);

                        if (numbers.Count == 2)
                        {
                            break;
                        }
                    }
                }

                if (numbers.Count >= 2)
                {
                    points.Add(new DataPoint(numbers[0], numbers[1]));
                }
            }

            return points;
        }

        private static List<string> ReadSharedStrings(ZipArchive archive)
        {
            var strings = new List<string>();
            string xml = ReadArchiveText(archive, "xl/sharedStrings.xml");

            if (xml == null)
            {
                return strings;
            }

            XDocument document = XDocument.Parse(xml);

            if (document.Root == null)
            {
                return strings;
            }

            foreach (XElement item in document.Root.Elements(MainNamespace + "si"))
            {
                strings.Add(string.Concat(item.Descendants(MainNamespace + "t").Select(node => node.Value)));
            }

            return strings;
        }

        private static string ResolveFirstSheetPath(ZipArchive archive)
        {
            try
            {
                string workbookXml = ReadArchiveText(archive, "xl/workbook.xml");
                string relationshipsXml = ReadArchiveText(archive, "xl/_rels/workbook.xml.rels");

                if (workbookXml == null || relationshipsXml == null)
                {
                    return "xl/worksheets/sheet1.xml";
                }

                XDocument workbook = XDocument.Parse(workbookXml);
                XDocument relationships = XDocument.Parse(relationshipsXml);

                XElement sheet = workbook.Descendants(MainNamespace + "sheet").FirstOrDefault();

                if (sheet == null)
                {
                    return "xl/worksheets/sheet1.xml";
                }

                string relationshipId = (string)sheet.Attribute(DocumentRelationshipNamespace + "id");
                XElement relationship = relationships
                    .Descendants(PackageRelationshipNamespace + "Relationship")
                    .FirstOrDefault(element => (string)element.Attribute("Id") == relationshipId);

                if (relationship == null)
                {
                    return "xl/worksheets/sheet1.xml";
                }

                string target = (string)relationship.Attribute("Target");

                if (string.IsNullOrWhiteSpace(target))
                {
                    return "xl/worksheets/sheet1.xml";
                }

                target = target.Replace('\\', '/');

                if (target.StartsWith("/", StringComparison.Ordinal))
                {
                    target = target.TrimStart('/');
                }
                else
                {
                    target = "xl/" + target;
                }

                target = CollapsePath(target);

                return archive.GetEntry(target) != null
                    ? target
                    : "xl/worksheets/sheet1.xml";
            }
            catch (Exception)
            {
                return "xl/worksheets/sheet1.xml";
            }
        }

        private static string CollapsePath(string path)
        {
            var parts = new List<string>();

            foreach (string part in path.Split('/'))
            {
                if (part.Length == 0 || part == ".")
                {
                    continue;
                }

                if (part == "..")
                {
                    if (parts.Count > 0)
                    {
                        parts.RemoveAt(parts.Count - 1);
                    }
                }
                else
                {
                    parts.Add(part);
                }
            }

            return string.Join("/", parts);
        }

        private static string ReadArchiveText(ZipArchive archive, string entryPath)
        {
            ZipArchiveEntry entry = archive.GetEntry(entryPath);

            if (entry == null)
            {
                return null;
            }

            using (Stream stream = entry.Open())
            using (var reader = new StreamReader(stream, Encoding.UTF8, true))
            {
                return reader.ReadToEnd();
            }
        }

        private static List<DataPoint> ParseWorksheet(string sheetXml, IList<string> sharedStrings)
        {
            XDocument document = XDocument.Parse(sheetXml);

            if (document.Root == null)
            {
                throw new InvalidOperationException("Лист Excel пуст.");
            }

            var points = new List<DataPoint>();

            foreach (XElement row in document.Descendants(MainNamespace + "row"))
            {
                var cells = row
                    .Elements(MainNamespace + "c")
                    .Select(cell => new
                    {
                        Column = GetColumnIndex((string)cell.Attribute("r")),
                        Text = GetCellText(cell, sharedStrings)
                    })
                    .Where(cell => cell.Column >= 0 && cell.Text != null)
                    .OrderBy(cell => cell.Column);

                var numbers = new List<double>(2);

                foreach (var cell in cells)
                {
                    double number;

                    if (NumberParser.TryParse(cell.Text, out number))
                    {
                        numbers.Add(number);

                        if (numbers.Count == 2)
                        {
                            break;
                        }
                    }
                }

                if (numbers.Count >= 2)
                {
                    points.Add(new DataPoint(numbers[0], numbers[1]));

                    if (points.Count > MaximumPoints)
                    {
                        throw new InvalidOperationException(
                            "Слишком много строк: допустимо не более " + MaximumPoints + " точек.");
                    }
                }
            }

            if (points.Count == 0)
            {
                throw new InvalidOperationException(
                    "В файле Excel не найдено числовых данных в первых двух столбцах.");
            }

            return points;
        }

        private static string GetCellText(XElement cell, IList<string> sharedStrings)
        {
            string type = (string)cell.Attribute("t");

            if (string.Equals(type, "s", StringComparison.Ordinal))
            {
                XElement valueElement = cell.Element(MainNamespace + "v");

                if (valueElement == null)
                {
                    return null;
                }

                int index;

                if (!int.TryParse(valueElement.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out index))
                {
                    return null;
                }

                return index >= 0 && index < sharedStrings.Count ? sharedStrings[index] : null;
            }

            if (string.Equals(type, "inlineStr", StringComparison.Ordinal))
            {
                XElement inline = cell.Element(MainNamespace + "is");

                return inline == null
                    ? null
                    : string.Concat(inline.Descendants(MainNamespace + "t").Select(node => node.Value));
            }

            XElement value = cell.Element(MainNamespace + "v");

            return value == null ? null : value.Value;
        }

        private static int GetColumnIndex(string cellReference)
        {
            if (string.IsNullOrEmpty(cellReference))
            {
                return -1;
            }

            int index = 0;
            int letters = 0;

            foreach (char symbol in cellReference)
            {
                if (symbol >= 'A' && symbol <= 'Z')
                {
                    index = index * 26 + (symbol - 'A' + 1);
                    letters++;
                }
                else if (symbol >= 'a' && symbol <= 'z')
                {
                    index = index * 26 + (symbol - 'a' + 1);
                    letters++;
                }
                else
                {
                    break;
                }
            }

            return letters == 0 ? -1 : index - 1;
        }
    }
}
