using System;
using System.ComponentModel;
using System.Reflection;

public static class EnumExtensions
{
    private static readonly Dictionary<Type, Dictionary<Enum, string>> _cache = new();

    public static string GetDescription(this Enum value)
    {
        var type = value.GetType();

        if (!_cache.TryGetValue(type, out var map))
        {
            map = new Dictionary<Enum, string>();

            foreach (Enum e in Enum.GetValues(type))
            {
                var field = type.GetField(e.ToString());
                var attribute = field?.GetCustomAttribute<DescriptionAttribute>();

                map[e] = attribute?.Description ?? e.ToString();
            }

            _cache[type] = map;
        }

        return map[value];
    }

    public class ComboItem<T> where T : struct, Enum
    {
        public T? Value { get; set; }
        public string Text { get; set; } = "";

        public override string ToString() => Text;
    }

    public static List<ComboItem<T>> ToComboBoxList<T>() where T : struct, Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e => new ComboItem<T>
            {
                Value = e,
                Text = ((Enum)(object)e).GetDescription()
            })
            .ToList();
    }

    public static List<ComboItem<T>> ToComboBoxList<T>(string firstItemText) where T : struct, Enum
    {
        var list = ToComboBoxList<T>();

        list.Insert(0, new ComboItem<T>
        {
            Value = default,
            Text = firstItemText
        });

        return list;
    }

    public static T? GetSelectedValue<T>(this ComboBox combo) where T : struct, Enum
    {
        if (combo.SelectedItem is ComboItem<T> item)
            return item.Value;

        return null;
    }

    public static Color GetColor(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = field?.GetCustomAttribute<ColorAttribute>();

        return attribute?.Color ?? Color.Black;
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class ColorAttribute : Attribute
    {
        public Color Color { get; }

        public ColorAttribute(int r, int g, int b)
        {
            Color = Color.FromArgb(r, g, b);
        }
    }
}