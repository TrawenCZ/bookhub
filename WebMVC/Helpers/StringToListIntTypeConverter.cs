namespace WebMVC.Helpers;

using System;
using System.ComponentModel;
using System.Globalization;

public class StringToListIntTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
    {
        return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
    }

    public override object ConvertFrom(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object value
    )
    {
        if (value is string stringValue)
        {
            return stringValue
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Aggregate(
                    new List<int>(),
                    (acc, currVal) =>
                    {
                        if (int.TryParse(currVal, out var currValNum))
                        {
                            acc.Add(currValNum);
                        }

                        return acc;
                    }
                );
        }
        return base.ConvertFrom(context, culture, value);
    }
}
