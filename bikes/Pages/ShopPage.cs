using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;

namespace TradePractice
{
    internal class ShopPage : Page
    {
        protected readonly MainWindow owner;
        protected Store store => owner.Store;

        protected ShopPage(MainWindow owner)
        {
            this.owner = owner;
        }

        protected bool Confirm(string text) => Dialogs.Confirm(owner, text);

        protected void Inform(string text) => Dialogs.Inform(owner, text);

        protected void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex) when (ex is SqlException or EntityException or DbUpdateException or IOException or InvalidOperationException or UnauthorizedAccessException)
            {
                Dialogs.Error(owner, ex is SqlException or EntityException or DbUpdateException ?
                    "Операция с базой данных не выполнена. Проверьте подключение и повторите действие." : ex.Message);
            }
        }
    }
}
