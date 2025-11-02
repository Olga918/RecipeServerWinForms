using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace RecipeServerWinForms
{
    public partial class Form1 : Form
    {
        private UdpClient udpServer;
        private Thread listenThread;
        private bool running = false;
        

        // Задание 2: лимит запросов
        private Dictionary<IPEndPoint, List<DateTime>> clientRequests = new Dictionary<IPEndPoint, List<DateTime>>();
        private const int MAX_REQUESTS_PER_HOUR = 10;
        // Задание 3: отслеживание активности клиентов
        private Dictionary<IPEndPoint, DateTime> clientActivity = new Dictionary<IPEndPoint, DateTime>();
        private const int MAX_ACTIVE_CLIENTS = 5;
        private readonly TimeSpan INACTIVITY_LIMIT = TimeSpan.FromMinutes(10);
        

        public Form1()
        {
            InitializeComponent();
        }

        // ====== Функция логирования ======
        private void WriteLog(string message)
        {
            string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

            // Записываем лог в файл
            try
            {
                File.AppendAllText("server_log.txt", logMessage + Environment.NewLine);
            }
            catch { /* Игнорируем ошибки записи в файл */ }

            // Отображаем в окне программы
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() =>
                {
                    txtLog.AppendText(logMessage + Environment.NewLine);
                }));
            }
            else
            {
                txtLog.AppendText(logMessage + Environment.NewLine);
            }
        }

        // ====== Кнопка запуска сервера ======
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!running)
            {
                udpServer = new UdpClient(5000);
                running = true;

                listenThread = new Thread(Listen);
                listenThread.IsBackground = true;
                listenThread.Start();

                WriteLog("Сервер запущен на порту 5000");
            }
        }

        // ====== Основной метод прослушивания ======

        private void Listen()
        {
            var recipes = new Dictionary<string, string>()
    {
        {"Цезарь", "Курица, салат, сыр, соус Цезарь"},
        {"Борщ", "Свекла, капуста, мясо, морковь, картофель"},
        {"Омлет", "Яйца, молоко, соль, масло"}
    };

            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

            while (running)
            {
                try
                {
                    IPEndPoint clientEP = new IPEndPoint(IPAddress.Any, 0);
                    byte[] receivedData = udpServer.Receive(ref clientEP);
                    string message = Encoding.UTF8.GetString(receivedData).Trim();

                    WriteLog($"Получен запрос от {clientEP}: {message}");
                    WriteLog($"Активных клиентов: {clientActivity.Count}");

                    // ====== Очистка неактивных клиентов ======
                    var inactiveClients = clientActivity
                        .Where(kv => DateTime.Now - kv.Value > INACTIVITY_LIMIT)
                        .Select(kv => kv.Key)
                        .ToList();

                    foreach (var inactive in inactiveClients)
                    {
                        clientActivity.Remove(inactive);
                        clientRequests.Remove(inactive);
                        RemoveClientFromListBox(inactive);
                        WriteLog($"Клиент {inactive} отключён из-за неактивности более 10 минут");
                    }

                    // ====== Проверка лимита активных клиентов ======
                    if (!clientActivity.ContainsKey(clientEP) && clientActivity.Count >= MAX_ACTIVE_CLIENTS)
                    {
                        string overloadMsg = "Сервер перегружен. Попробуйте позже.";
                        byte[] overloadData = Encoding.UTF8.GetBytes(overloadMsg);
                        udpServer.Send(overloadData, overloadData.Length, clientEP);
                        WriteLog($"Отказ клиенту {clientEP}: сервер перегружен");
                        continue;
                    }

                    // ====== Обновление активности и лимитов ======
                    clientActivity[clientEP] = DateTime.Now;
                    if (!clientRequests.ContainsKey(clientEP))
                        clientRequests[clientEP] = new List<DateTime>();

                    // Ограничение по количеству запросов за час
                    clientRequests[clientEP].RemoveAll(t => t < DateTime.Now.AddHours(-1));
                    if (clientRequests[clientEP].Count >= MAX_REQUESTS_PER_HOUR)
                    {
                        string limitMsg = "Превышен лимит запросов (10 в час)";
                        byte[] limitData = Encoding.UTF8.GetBytes(limitMsg);
                        udpServer.Send(limitData, limitData.Length, clientEP);
                        WriteLog($"Ограничение для {clientEP}: превышен лимит запросов");
                        continue;
                    }

                    clientRequests[clientEP].Add(DateTime.Now);

                    // ====== Поиск рецепта ======
                    string foundRecipe = null;
                    foreach (var recipe in recipes)
                    {
                        bool match = true;
                        string[] ingredients = message.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var ing in ingredients)
                        {
                            if (!recipe.Value.ToLower().Contains(ing.Trim().ToLower()))
                            {
                                match = false;
                                break;
                            }
                        }
                        if (match)
                        {
                            foundRecipe = recipe.Key;
                            break;
                        }
                    }

                    // ====== Отправка ответа ======
                    if (foundRecipe == null)
                    {
                        string response = "Рецепты не найдены";
                        byte[] responseData = Encoding.UTF8.GetBytes(response);
                        udpServer.Send(responseData, responseData.Length, clientEP);
                        WriteLog($"Ответ клиенту {clientEP}: {response}");
                    }
                    else
                    {
                        // 1. Отправляем текст
                        string response = $"Рецепт: {foundRecipe} - {recipes[foundRecipe]}";
                        byte[] textData = Encoding.UTF8.GetBytes(response);
                        udpServer.Send(textData, textData.Length, clientEP);
                        WriteLog($"Отправлен текст рецепта клиенту {clientEP}");

                        // Добавляем клиента в ListBox безопасно
                        AddClientToListBox(clientEP);

                        // 2. Отправляем картинку
                        string foundImage = Directory.GetFiles(imagesFolder)
                            .FirstOrDefault(f => Path.GetFileNameWithoutExtension(f).ToLower() == foundRecipe.ToLower());

                        if (foundImage != null && File.Exists(foundImage))
                        {
                            byte[] imageData = File.ReadAllBytes(foundImage);
                            udpServer.Send(imageData, imageData.Length, clientEP);
                            WriteLog($"Отправлено изображение '{Path.GetFileName(foundImage)}' клиенту {clientEP}");
                        }
                        else
                        {
                            WriteLog($"Изображение для '{foundRecipe}' не найдено");
                        }
                    }
                }
                catch (Exception ex)
                {
                    WriteLog("Ошибка: " + ex.Message);
                }
            }
        }

        // ====== Безопасное добавление клиента в ListBox ======
        private void AddClientToListBox(IPEndPoint clientEP)
        {
            if (lstClients.InvokeRequired)
            {
                lstClients.Invoke(new Action(() => AddClientToListBox(clientEP)));
            }
            else
            {
                if (!lstClients.Items.Contains(clientEP.ToString()))
                    lstClients.Items.Add(clientEP.ToString());
            }
        }

        // ====== Безопасное удаление клиента из ListBox ======
        private void RemoveClientFromListBox(IPEndPoint clientEP)
        {
            if (lstClients.InvokeRequired)
            {
                lstClients.Invoke(new Action(() => RemoveClientFromListBox(clientEP)));
            }
            else
            {
                if (lstClients.Items.Contains(clientEP.ToString()))
                    lstClients.Items.Remove(clientEP.ToString());
            }
        }
    }
}



