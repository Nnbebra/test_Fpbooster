using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Reflection;

// Псевдонимы для устранения неоднозначности
using WpfApplication = System.Windows.Application;
using MessageBox = System.Windows.MessageBox;

namespace FPBooster
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "FPBooster_Final_Mutex", out createdNew))
            {
                if (!createdNew) return;

                // Используем полное имя System.Windows.Application для устранения ошибки CS0104
                if (System.Windows.Application.Current != null)
                {
                    // === РЕЖИМ ЛАУНЧЕРА (INJECTED) ===
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            // 1. РЕГИСТРИРУЕМ СБОРКУ КАК РЕСУРСНУЮ
                            var asm = Assembly.GetExecutingAssembly();
                            
                            // Устанавливаем ResourceAssembly для корректной работы парсера XAML
                            var field = typeof(System.Windows.Application).GetField("_resourceAssembly", BindingFlags.NonPublic | BindingFlags.Static);
                            field?.SetValue(null, asm);

                            // 2. ЗАГРУЖАЕМ РЕСУРСЫ
                            string asmName = asm.GetName().Name;
                            var resources = new List<string>
                            {
                                "UI/GlobalResources.xaml",
                                "UI/Styles/Text.xaml",
                                "UI/Styles/Buttons.xaml",
                                "UI/Styles/Cards.xaml",
                                "UI/Themes/MidnightBlue.xaml"
                            };

                            foreach (var file in resources)
                            {
                                try {
                                    var uri = new Uri($"/{asmName};component/{file}", UriKind.Relative);
                                    // Явное указание класса WPF
                                    var dict = (ResourceDictionary)System.Windows.Application.LoadComponent(uri);
                                    System.Windows.Application.Current.Resources.MergedDictionaries.Add(dict);
                                } catch { }
                            }

                            // 3. ЗАПУСК ОКНА
                            var win = new MainWindow();
                            win.Show();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка Injected: {ex.Message}\n{ex.InnerException?.Message}");
                        }
                    });
                    
                    System.Windows.Threading.Dispatcher.Run();
                }
                else
                {
                    // === ОБЫЧНЫЙ ЗАПУСК ===
                    var app = new App();
                    app.InitializeComponent();
                    app.Run();
                }
            }
        }
    }
}