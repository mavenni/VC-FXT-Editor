using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            "B"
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
            "VEHICLE_FIREWEAPON",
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
    }
}

/*
~b~Bu bir mavi yazidir.
~g~Bu bir pembe (1) yazidir.
~h~Bu bir beyaz yazidir.
~o~Bu bir pembe (2) yazidir.
~p~Bu bir mor yazidir.
~q~Bu bir koyu pembe yazidir.
~r~Bu bir pembe (3) yazidir.
~t~Bu bir yesil yazidir.
~w~Bu bir gri yazidir.
~x~Bu bir acik mavi yazidir.
~y~Bu bir sari yazidir.
~l~Bu bir varsayilan rengi zorlayici yazidir.
*/