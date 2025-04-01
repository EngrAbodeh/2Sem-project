using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using SHOP.ViewModels;

namespace SHOP;

public class ViewLocater : IDataTemplate
{
    public Control? Build(object? data)
    {
        if (data == null)
            return null;
        
        var viewName = data.GetType().FullName!.Replace("ViewModels", "View", StringComparison.InvariantCulture);
        var typeype = Type.GetType(viewName);
        
        if (typeype == null)
            return null;
        
        var control = (Control)Activator.CreateInstance(typeype)!;
        control.DataContext = data;
        return control;
    }

    public bool Match(object? data) => data is ViewModelBase;
}