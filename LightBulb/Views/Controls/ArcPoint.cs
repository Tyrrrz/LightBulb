using System;
using Avalonia;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace LightBulb.Views.Controls;

public partial class ArcPoint : Shape
{
    private static double CoerceAngle(AvaloniaObject sender, double value) => value % 360.0;

    [GeneratedStyledProperty(CoerceMethodName = nameof(CoerceAngle))]
    public partial double Angle { get; set; }

    [GeneratedStyledProperty]
    public partial double Size { get; set; }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs args)
    {
        base.OnPropertyChanged(args);

        if (args.Property == AngleProperty || args.Property == SizeProperty)
            InvalidateGeometry();
    }

    protected override Geometry CreateDefiningGeometry()
    {
        var radius = new Size(Width / 2.0, Height / 2.0);

        var center = new Point(
            radius.Width + radius.Width * Math.Sin(Angle * Math.PI / 180.0) - Size / 2.0,
            radius.Height - radius.Height * Math.Cos(Angle * Math.PI / 180.0) - Size / 2.0
        );

        return new EllipseGeometry(new Rect(center, new Size(Size, Size)));
    }
}
