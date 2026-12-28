using Library.Factories;
using Library.Models;
using Library.Models.Enums;
using Library.ViewModels.Administration;
using System;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace Library.Views.Administration;

public partial class ShowPage : Page
{
    private readonly AdminTable _table;

    public ShowPage(AdminTable table, AdminAction action, ShowViewModelFactory viewModelFactory)
    {
        InitializeComponent();
        _table = table;
        DataContext = viewModelFactory.Create(table, action);
    }

    private void TableDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TableDataGrid.SelectedItem == null)
            return;

        int readOnlyColumnsCount = _table == AdminTable.AddBook ? 2 : 1;
        for (int i = 0; i < readOnlyColumnsCount && i < TableDataGrid.Columns.Count; i++)
        {
            TableDataGrid.Columns[i].IsReadOnly = true;
        }
    }

    private void TableDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit)
            return;

        if (e.Column is not DataGridBoundColumn column || column.Binding is not Binding binding)
            return;

        string propertyName = binding.Path?.Path;
        if (string.IsNullOrWhiteSpace(propertyName) || propertyName.Contains('.'))
            return;

        var entity = e.Row.Item;
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            if (DataContext is ShowViewModel viewModel)
            {
                viewModel.UpdateItemCommand.Execute(
                    new CellEditInfo
                    {
                        Entity = entity,
                        PropertyName = propertyName
                    });
            }
        }));
    }
}
