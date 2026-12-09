using Godot;

namespace TalaRover;

internal partial class CampaignRouteView : Control
{
    internal static readonly Vector2[] Stops =
        [new(242, 327), new(699, 664), new(1027, 686), new(1573, 501), new(1328, 295), new(680, 285)];

    // The survey route skirts the front of the ravine and climbs the visible eastern road.
    private static readonly Vector2[] Route =
    [
        Stops[0], new(305, 329), new(384, 326), new(465, 322), new(505, 333), new(539, 353),
        new(554, 378), new(515, 403), new(436, 420), new(335, 430), new(228, 427), new(130, 430),
        new(63, 440), new(35, 469), new(32, 523), new(27, 578), new(27, 635), new(45, 680),
        new(97, 720), new(176, 726), new(256, 714), new(346, 700), new(437, 696), new(536, 694),
        new(614, 676), Stops[1],
        new(678, 689), new(650, 711), new(650, 739), new(685, 762), new(733, 790), new(779, 820),
        new(837, 836), new(902, 833), new(953, 810), new(984, 778), new(988, 749), new(1003, 719), Stops[2],
        new(1097, 681), new(1175, 674), new(1266, 675), new(1321, 687), new(1382, 711),
        new(1455, 710), new(1512, 690), new(1558, 667), new(1564, 640), new(1547, 623),
        new(1571, 602), new(1620, 584), new(1654, 565), new(1654, 548), new(1620, 525), Stops[3],
        new(1574, 480), new(1604, 458), new(1636, 438), new(1628, 420), new(1589, 401), new(1545, 378),
        new(1536, 358), new(1553, 338), new(1581, 320), new(1554, 311), new(1480, 308), new(1400, 302), Stops[4],
        new(1268, 297), new(1192, 301), new(1113, 302), new(1046, 298), new(977, 292), new(942, 311),
        new(951, 342), new(989, 367), new(984, 393), new(945, 418), new(880, 430), new(815, 425),
        new(748, 417), new(681, 411), new(620, 395), new(598, 374), new(615, 349),
        new(654, 330), new(681, 311), Stops[5]
    ];

    internal Texture2D Terrain { get; init; } = null!;

    internal Vector2 MapPoint(Vector2 point) => (point * Size / Terrain.GetSize()).Round();

    public override void _Draw()
    {
        var region = new Rect2(Vector2.Zero, Size);
        DrawTextureRect(Terrain, region, false, new Color("c6b7d1"));
        DrawRect(region, new Color("140f231e"));

        DrawRoute();
        DrawRect(region, Ui.Line, false, 1);
    }

    private void DrawRoute()
    {
        var points = Route.Select(MapPoint).ToArray();
        using var route = new Curve2D { BakeInterval = 3 };
        for (int i = 0; i < points.Length; i++)
        {
            Vector2 tangent = (points[Math.Min(i + 1, points.Length - 1)] - points[Math.Max(i - 1, 0)]) / 6;
            route.AddPoint(points[i], -tangent, tangent);
        }
        const float dashLength = 7, gapLength = 5;
        Color edge = new("151020e0");
        Color trail = new("dfccabe8");
        float length = route.GetBakedLength();
        for (float start = 0; start < length; start += dashLength + gapLength)
        {
            float end = Math.Min(start + dashLength, length);
            Vector2[] dash = [route.SampleBaked(start), route.SampleBaked((start + end) * .5f), route.SampleBaked(end)];
            DrawPolyline(dash, edge, 3.6f, antialiased: true);
            DrawPolyline(dash, trail, 1.8f, antialiased: true);
        }
    }
}
