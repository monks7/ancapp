namespace AncestralApp.Controls;

public class NullableDatePicker : DatePicker
{
    public static readonly BindableProperty NullableDateProperty =
        BindableProperty.Create(nameof(NullableDate), typeof(DateTime?), typeof(NullableDatePicker),
            default(DateTime?), propertyChanged: OnNullableDateChanged);

    public DateTime? NullableDate
    {
        get => (DateTime?)GetValue(NullableDateProperty);
        set => SetValue(NullableDateProperty, value);
    }

    static void OnNullableDateChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var dp = (NullableDatePicker)bindable;
        if (newValue is DateTime dt)
        {
            dp.Date = dt;
            dp.Format = "dd/MM/yyyy";
        }
        else
        {
            // “vacío” visual
            dp.Format = " ";
        }
    }

    public NullableDatePicker()
    {
        // si el usuario toca y el valor estaba vacío, se fija el formato normal
        DateSelected += (_, __) => { Format = "dd/MM/yyyy"; NullableDate ??= Date; };
    }
}
