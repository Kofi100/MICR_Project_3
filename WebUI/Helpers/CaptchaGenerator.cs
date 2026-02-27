//using System.Text;

//namespace WebUI
//{
//    public static class CaptchaGenerator
//    {
//        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // exclude confusing chars

//        public static string GenerateCode(int length = 6)
//        {
//            var rnd = new Random();
//            var chars = new char[length];
//            for (int i = 0; i < length; i++)
//            {
//                chars[i] = Alphabet[rnd.Next(Alphabet.Length)];
//            }
//            return new string(chars);
//        }

//        // Returns an SVG with random noise lines, jitter, and per-character transforms
//        public static byte[] RenderSvg(string code, int width = 180, int height = 50)
//        {
//            var rnd = new Random();
//            var sb = new StringBuilder();

//            sb.AppendLine($@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""{width}"" height=""{height}"">");

//            // Background
//            sb.AppendLine($@"<rect width=""100%"" height=""100%"" fill=""#F5F5F5""/>");

//            // Random noise lines
//            for (int i = 0; i < 14; i++)
//            {
//                var x1 = rnd.Next(width);
//                var y1 = rnd.Next(height);
//                var x2 = rnd.Next(width);
//                var y2 = rnd.Next(height);
//                var opacity = rnd.NextDouble() * 0.35 + 0.15; // 0.15..0.5
//                sb.AppendLine($@"<line x1=""{x1}"" y1=""{y1}"" x2=""{x2}"" y2=""{y2}"" stroke=""#9aa"" stroke-width=""{rnd.Next(1, 3)}"" opacity=""{opacity:0.00}""/>");
//            }

//            // Text baseline and per-character placement
//            int startX = 15;
//            int step = Math.Max(20, (width - 30) / Math.Max(code.Length, 1));
//            int baseY = height / 2 + 10;

//            for (int i = 0; i < code.Length; i++)
//            {
//                var ch = code[i];
//                var x = startX + i * step + rnd.Next(-2, 3); // small jitter
//                var y = baseY + rnd.Next(-4, 5);
//                var rotate = rnd.Next(-20, 21);
//                var fill = $"hsl({rnd.Next(0, 360)},70%,30%)";

//                sb.AppendLine($@"<text x=""{x}"" y=""{y}"" font-family=""monospace"" font-size=""28"" font-weight=""bold"" fill=""{fill}"" transform=""rotate({rotate},{x},{y})"">{ch}</text>");
//            }

//            // More sparse dots
//            for (int i = 0; i < 40; i++)
//            {
//                var cx = rnd.Next(width);
//                var cy = rnd.Next(height);
//                var r = rnd.NextDouble() * 1.6 + 0.4;
//                var opacity = rnd.NextDouble() * 0.6 + 0.2;
//                sb.AppendLine($@"<circle cx=""{cx}"" cy=""{cy}"" r=""{r:0.0}"" fill=""#667"" opacity=""{opacity:0.00}""/>");
//            }

//            sb.AppendLine("</svg>");

//            return Encoding.UTF8.GetBytes(sb.ToString());
//        }
//    }
//}



using System;
using System.Text;

public static class CaptchaGenerator
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string GenerateCode(int length = 6)
    {
        var rnd = new Random();
        var chars = new char[length];
        for (int i = 0; i < length; i++)
            chars[i] = Alphabet[rnd.Next(Alphabet.Length)];
        return new string(chars);
    }

    public static byte[] RenderSvg(string code, int width = 180, int height = 50)
    {
        var rnd = new Random();
        var sb = new StringBuilder();
        sb.AppendLine($@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""{width}"" height=""{height}"">");

        sb.AppendLine(@"<rect width=""100%"" height=""100%"" fill=""#F5F5F5""/>");

        for (int i = 0; i < 12; i++)
        {
            var x1 = rnd.Next(width);
            var y1 = rnd.Next(height);
            var x2 = rnd.Next(width);
            var y2 = rnd.Next(height);
            var op = (0.15 + rnd.NextDouble() * 0.25).ToString("0.00");
            var sw = rnd.Next(1, 3);
            sb.AppendLine($@"<line x1=""{x1}"" y1=""{y1}"" x2=""{x2}"" y2=""{y2}"" stroke=""#9aa"" stroke-width=""{sw}"" opacity=""{op}""/>");
        }

        int startX = 15;
        int step = Math.Max(20, (width - 30) / Math.Max(code.Length, 1));
        int baseY = height / 2 + 10;

        for (int i = 0; i < code.Length; i++)
        {
            var ch = code[i];
            var x = startX + i * step + rnd.Next(-2, 3);
            var y = baseY + rnd.Next(-4, 5);
            var rotate = rnd.Next(-20, 21);
            var hue = rnd.Next(0, 360);
            var fill = $"hsl({hue},75%,30%)";
            sb.AppendLine($@"<text x=""{x}"" y=""{y}"" font-family=""'DejaVu Sans Mono', monospace"" font-size=""28"" font-weight=""700"" fill=""{fill}"" transform=""rotate({rotate},{x},{y})"">{ch}</text>");
        }

        for (int i = 0; i < 50; i++)
        {
            var cx = rnd.Next(width);
            var cy = rnd.Next(height);
            var r = (0.6 + rnd.NextDouble() * 1.6).ToString("0.0");
            var op = (0.2 + rnd.NextDouble() * 0.6).ToString("0.00");
            sb.AppendLine($@"<circle cx=""{cx}"" cy=""{cy}"" r=""{r}"" fill=""#667"" opacity=""{op}""/>");
        }

        sb.AppendLine("</svg>");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
