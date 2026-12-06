using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Cleanloads
{
    public partial class Form1 : Form
    {
        private List<(string Source, string Destination)> _lastMoves = new List<(string, string)>();
        public Form1()

        {
            InitializeComponent();

        }
        public static class FastFileMover
        {
            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
            private struct SHFILEOPSTRUCT
            {
                public IntPtr hwnd;
                public uint wFunc;
                public string pFrom;
                public string pTo;
                public ushort fFlags;
                public bool fAnyOperationsAborted;
                public IntPtr hNameMappings;
                public string lpszProgressTitle;
            }

            [DllImport("shell32.dll", CharSet = CharSet.Auto)]
            private static extern int SHFileOperation(ref SHFILEOPSTRUCT FileOp);

            private const uint FO_MOVE = 0x0001;
            private const ushort FOF_SILENT = 0x0004;          // Без окна прогресса Windows
            private const ushort FOF_NOCONFIRMATION = 0x0010;  // Без вопросов "Заменить?"
            private const ushort FOF_NOERRORUI = 0x0400;       // Не показывать системные ошибки

            public static void Move(string source, string destination)
            {
                var fs = new SHFILEOPSTRUCT
                {
                    wFunc = FO_MOVE,
                    pFrom = source + '\0' + '\0', // Обязательный двойной ноль в конце строки для WinAPI
                    pTo = destination + '\0' + '\0',
                    fFlags = FOF_SILENT | FOF_NOCONFIRMATION | FOF_NOERRORUI
                };
                SHFileOperation(ref fs);
            }
        }
        private string GetCategoryFile(string file)
        {
            switch (file)
            {
                // Документы и книги
                case ".doc":
                case ".docx":
                case ".odt":
                case ".pdf":
                case ".ods":
                case ".odp":
                case ".pptx":
                case ".ppt":
                case ".xls":
                case ".xlsx":
                case ".txt":
                case ".rtf":
                case ".csv":
                case ".fb2":
                case ".epub":
                case ".mobi":
                case ".djvu":
                case ".md":
                    return "Документы";

                // Изображения и фото
                case ".jpg":
                case ".jpeg":
                case ".png":
                case ".gif":
                case ".bmp":
                case ".heic":
                case ".heif":
                case ".webp":
                case ".svg":
                case ".ico":
                case ".tiff":
                    return "Картинки";

                // Программы, установщики и ярлыки
                case ".exe":
                case ".msi":
                case ".lnk":
                case ".bat":
                case ".cmd":
                case ".com":
                    return "Приложения";

                // Дизайн
                case ".psd":
                case ".psb":
                case ".ai":
                case ".eps":
                case ".fig":
                case ".xd":
                case ".cdr":
                    return "Дизайн";

                // Архивы
                case ".zip":
                case ".rar":
                case ".7z":
                case ".tar":
                case ".gz":
                case ".iso":
                case ".cab":
                    return "Архивы";

                // Видео
                case ".mp4":
                case ".mkv":
                case ".avi":
                case ".mov":
                case ".wmv":
                case ".flv":
                case ".webm":
                case ".3gp":
                    return "Видео";

                // Аудио
                case ".mp3":
                case ".wav":
                case ".flac":
                case ".ogg":
                case ".m4a":
                case ".aac":
                case ".wma":
                    return "Аудио";

                // Исходный код
                case ".html":
                case ".css":
                case ".js":
                case ".ts":
                case ".json":
                case ".xml":
                case ".cs":
                case ".py":
                case ".cpp":
                case ".php":
                    return "Исходный код";

                default:
                    return "Другое";
            }
        }
        
        private async Task SortFolder(string path, Button clickedButton)
        {
            clickedButton.Enabled = false;
            string currentExe = Path.GetFileName(Application.ExecutablePath);
            string currentDir = Path.GetDirectoryName(Application.ExecutablePath);

            _lastMoves.Clear();

            await Task.Run(() =>
            {
                foreach (var file in Directory.GetFileSystemEntries(path))
                {
                    try
                    {
                        if (file.Equals(currentDir, StringComparison.OrdinalIgnoreCase)) continue;

                        string name = Path.GetFileName(file);

                        if (name.Equals(currentExe, StringComparison.OrdinalIgnoreCase) ||
                            name.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase) ||
                            name == "Документы" || name == "Картинки" || name == "Приложения" ||
                            name == "Дизайн" || name == "Архивы" || name == "Видео" ||
                            name == "Аудио" || name == "Исходный код" || name == "Папки" || name == "Другое")
                        {
                            continue;
                        }

                        string ext = Path.GetExtension(file).ToLower();
                        string folder = Directory.Exists(file) ? "Папки" : GetCategoryFile(file);

                        Directory.CreateDirectory(Path.Combine(path, folder));
                        string destinationPath = Path.Combine(path, folder, name);

                        if (Directory.Exists(file))
                        {
                            // Если папка с таким именем уже есть в целевой директории, добавляем к имени время
                            if (Directory.Exists(destinationPath))
                            {
                                string newName = name + "_" + DateTime.Now.ToString("HHmmss");
                                destinationPath = Path.Combine(path, folder, newName);
                            }
                            Directory.Move(file, destinationPath);
                            _lastMoves.Add((file, destinationPath));
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
            });

            clickedButton.Enabled = true;
            MessageBox.Show("Готово! Папка очищена.");
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        // КНОПКА 1: Сортировка папки "Загрузки"
        private async void button1_Click(object sender, EventArgs e)
        { 
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            await SortFolder(path, button1);
        }
        
        // КНОПКА 2: Сортировка "Рабочего стола"
        private async void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string currentExe = Path.GetFileName(Application.ExecutablePath);
            string currentDir = Path.GetDirectoryName(Application.ExecutablePath);

            _lastMoves.Clear();

            await Task.Run(() =>
            {
                foreach (var file in Directory.GetFileSystemEntries(path))
                {
                    try
                    {
                        if (file.Equals(currentDir, StringComparison.OrdinalIgnoreCase)) continue;

                        string name = Path.GetFileName(file);

                        if (name.Equals(currentExe, StringComparison.OrdinalIgnoreCase) ||
                            name.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase) ||
                            name == "Документы" || name == "Картинки" || name == "Приложения" ||
                            name == "Дизайн" || name == "Архивы" || name == "Видео" ||
                            name == "Аудио" || name == "Исходный код" || name == "Папки" || name == "Другое")
                        {
                            continue;
                        }

                        // Определяем папку всего в 2 строчки:
                        string ext = Path.GetExtension(file).ToLower();
                        string folder = Directory.Exists(file) ? "Папки" : GetCategoryFile(file);

                        Directory.CreateDirectory(Path.Combine(path, folder));
                        string destinationPath = Path.Combine(path, folder, name);

                        if (Directory.Exists(file))
                        {
                            MoveDirectoryWithMerge(file, destinationPath);
                            _lastMoves.Add((file, destinationPath));
                        }
                        else if (File.Exists(file))
                        {
                            if (File.Exists(destinationPath)) File.Delete(destinationPath);
                            FastFileMover.Move(file, destinationPath);
                            _lastMoves.Add((file, destinationPath));
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
            });

            button2.Enabled = true;
            MessageBox.Show("Рабочий стол очищен!");
        }


        /// <summary>
        /// Вспомогательный метод для безопасного перемещения папок слиянием
        /// </summary>
        private static void MoveDirectoryWithMerge(string sourceDir, string targetDir)
        {
            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string targetFile = Path.Combine(targetDir, Path.GetFileName(file));

                if (File.Exists(targetFile))
                {
                    File.Delete(targetFile);
                }
                File.Move(file, targetFile);
            }

            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string targetSubDir = Path.Combine(targetDir, Path.GetFileName(subDir));
                MoveDirectoryWithMerge(subDir, targetSubDir);
            }

            if (Directory.Exists(sourceDir))
            {
                Directory.Delete(sourceDir, true);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

