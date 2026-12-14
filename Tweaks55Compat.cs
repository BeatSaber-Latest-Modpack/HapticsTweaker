using System;
using System.Collections.Generic;
using System.Reflection;
using IPA.Loader;

namespace HapticsTweaker
{
    internal static class Tweaks55Compat
    {
        private static bool _resolved;
        private static FieldInfo _instanceField;
        private static Type _configType;

        public static List<string> GetConflicts()
        {
            var conflicts = new List<string>();
            try
            {
                var config = GetConfigInstance();
                if (config == null) return conflicts;

                if (Get<bool>(config, "enableCustomRumble") &&
                    (Get<float>(config, "cutRumbleStrength") > 0f || Get<float>(config, "rumbleChainElementsStrength") > 0f))
                {
                    conflicts.Add("Tweaks55 custom rumble is on: both mods vibrate on note cuts.");
                }
                if (Get<bool>(config, "disableSaberClash"))
                {
                    conflicts.Add("Tweaks55 disables saber clash: Saber Clash strength is ignored.");
                }
                if (Get<bool>(config, "disableWallRumbleAndParticles"))
                {
                    conflicts.Add("Tweaks55 disables wall rumble: Wall Clash strength is ignored.");
                }
            }
            catch (Exception)
            {
                // Tweaks55 changed its config layout; don't break anything over a warning.
            }
            return conflicts;
        }

        private static object GetConfigInstance()
        {
            if (!_resolved)
            {
                _resolved = true;
                var plugin = PluginManager.GetPluginFromId("Tweaks55");
                if (plugin == null || !PluginManager.IsEnabled(plugin)) return null;
                _configType = plugin.Assembly?.GetType("Tweaks55.Config");
                _instanceField = _configType?.GetField("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            }
            return _instanceField?.GetValue(null);
        }

        private static T Get<T>(object config, string field)
        {
            var info = _configType.GetField(field, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            return info != null && info.GetValue(config) is T value ? value : default;
        }
    }
}
