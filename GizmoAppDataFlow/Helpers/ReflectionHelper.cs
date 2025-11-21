using System.Reflection;
using System.Text.RegularExpressions;

namespace GizmoAppDataFlow.Helpers;

public class ReflectionHelper
{
    private static ILogger _logger = null!;

    public static void InitializeLogger(ILogger logger)
    {
        _logger = logger;
    }
    
    public static T? GetPropertyValue<T>(object? obj, string? propertyName)
    {
        if (!string.IsNullOrEmpty(propertyName))
        {
            var propertyInfo = GetPropertyInfo(obj, propertyName);
            return (T?)propertyInfo?.GetValue(obj);
        }

        return default;
    }
    
    public static void SetPropertyValue<T>(object obj, string propertyName, T newValue)
    {
        var property = GetPropertyInfo(obj, propertyName);
        if (property is not null && property.CanWrite)
        {
            property.SetValue(obj, newValue);
            return;
        }

        _logger.LogError($"The '{propertyName}' property of the '{obj.GetType().Name}' object does not support writing new data");
    }
    
    public static string IncrementName(string name)
    {
        var match = Regex.Match(name, @"^(.*) \((\d+)\)$");

        if (match.Success)
        {
            var baseName = match.Groups[1].Value;
            var number = int.Parse(match.Groups[2].Value) + 1;
            return $"{baseName} ({number})";
        }
        
        return $"{name} (1)";
    }

    private static PropertyInfo? GetPropertyInfo<T>(T obj, string propertyName)
    {
        if (obj is null) return null;
        
        var propertyInfo = obj.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        if (propertyInfo is null)
            _logger.LogError($"The property '{propertyName}' not found in the type '{obj.GetType().Name}'");

        return propertyInfo;

    }
}