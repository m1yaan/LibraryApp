using System;
using System.Windows;
using LibraryApp.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            try
            {
                Console.WriteLine("App.OnStartup начат");
                MessageBox.Show("App.OnStartup запущен!", "Отладка");
                
                base.OnStartup(e);
                
                Console.WriteLine("Создание главного окна...");
                var mainWindow = new MainWindow();
                
                Console.WriteLine("Показ главного окна...");
                mainWindow.Show();
                
                Console.WriteLine("App.OnStartup завершен");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\n{ex.StackTrace}", "Критическая ошибка");
                Console.WriteLine($"ОШИБКА: {ex}");
            }
        }
    }
}