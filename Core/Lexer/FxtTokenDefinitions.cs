using Core.Models;
using System.Drawing;

namespace Core.Lexer
{
    public static class FxtTokenDefinitions
    {
        public static readonly string[] ColorCodes =
        {
            "b", "g", "h", "o", "p", "q",
            "r", "t", "w", "x", "y", "l"
        };

        public static readonly string[] FormattingCodes =
        {
            "B", "f", "n"
        };

        public static readonly string[] ControlCodes =
        {
            "PED_FIREWEAPON",
            "PED_CYCLE_WEAPON_RIGHT",
            "PED_CYCLE_WEAPON_LEFT",
            "GO_FORWARD",
            "GO_BACK",
            "GO_LEFT",
            "GO_RIGHT",
            "PED_SNIPER_ZOOM_IN",
            "PED_SNIPER_ZOOM_OUT",
            "VEHICLE_ENTER_EXIT",
            "CAMERA_CHANGE_VIEW_ALL_SITUATIONS",
            "PED_JUMPING",
            "PED_SPRINT",
            "PED_LOCK_TARGET",
            "PED_DUCK",
            "PED_LOOKBEHIND",
            "PED_ANSWER_PHONE",
            "PED_1RST_PERSON_LOOK_LEFT",
            "PED_1RST_PERSON_LOOK_RIGHT",
            "PED_1RST_PERSON_LOOK_UP",
            "PED_1RST_PERSON_LOOK_DOWN",
            "PED_CYCLE_TARGET_LEFT", // [
            "PED_CYCLE_TARGET_RIGHT", // ]
            "PED_CENTER_CAMERA_BEHIND_PLAYER", // # (küçük diaz işareti)
            "VEHICLE_FIREWEAPON", // Şartlı yüklendiği için her versiyonda çalışmayabilir.
            "VEHICLE_ACCELERATE",
            "VEHICLE_BRAKE",
            "VEHICLE_CHANGE_RADIO_STATION",
            "VEHICLE_HORN",
            "TOGGLE_SUBMISSIONS",
            "VEHICLE_HANDBRAKE",
            "VEHICLE_LOOKLEFT",
            "VEHICLE_LOOKRIGHT",
            "VEHICLE_TURRETLEFT",
            "VEHICLE_TURRETRIGHT",
            "VEHICLE_TURRETUP",
            "VEHICLE_TURRETDOWN",
            "VEHICLE_LOOKBEHIND"
        };

        public static readonly List<FxtColor> Colors =
        [
            new() { Name = "Blue", Code = "b", Rgba = Color.FromArgb(27, 89, 130) },
            new() { Name = "Green", Code = "t", Rgba = Color.FromArgb(86, 212, 146) },
            new() { Name = "Gray", Code = "w", Rgba = Color.FromArgb(175, 175, 175) },
            new() { Name = "Pink", Code = "o", Rgba = Color.FromArgb(229, 125, 126) },
            new() { Name = "Hot Pink (~r~)", Code = "r", Rgba = Color.FromArgb(255, 150, 225) },
            new() { Name = "Hot Pink (~g~)", Code = "g", Rgba = Color.FromArgb(255, 150, 225) },
            new() { Name = "Purple", Code = "p", Rgba = Color.FromArgb(168, 110, 252) },
            new() { Name = "Plum Pink", Code = "q", Rgba = Color.FromArgb(199, 144, 203) },
            new() { Name = "Light Blue", Code = "x", Rgba = Color.FromArgb(132, 146, 197) },
            new() { Name = "Yellow", Code = "y", Rgba = Color.FromArgb(255, 227, 79) },
            new() { Name = "White", Code = "h", Rgba = Color.FromArgb(225, 225, 225) },
            new() { Name = "Color Lock", Code = "l", Rgba = Color.Black }
        ];
    }
}