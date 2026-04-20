using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Light;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.Graphics.Light.LegacyLighting;

namespace GuidaBossRework.Content.Systems
{
    public class LightMultiplyerSystem : ModSystem {
        public static float GlobalLightMultiplier = 1f;

        public override void Load() {
            On_TileLightScanner.ExportTo += On_TileLightScanner_ExportTo;
            On_LightingEngine.ProcessArea += On_LightingEngine_ProcessArea;
            On_LegacyLighting.ProcessArea += On_LegacyLighting_ProcessArea;
        }

        private void On_TileLightScanner_ExportTo(On_TileLightScanner.orig_ExportTo orig, TileLightScanner self, Rectangle area, LightMap outputMap, TileLightScannerOptions options) {
            orig(self, area, outputMap, options);

            float mult = GlobalLightMultiplier;
            if (mult == 1f) return;

            for (int i = 0; i < outputMap.Width; i++) {
                for (int j = 0; j < outputMap.Height; j++) {
                    outputMap[i, j] *= mult;
                }
            }
        }

        private void On_LightingEngine_ProcessArea(On_LightingEngine.orig_ProcessArea orig, LightingEngine self, Rectangle area) {
            float mult = GlobalLightMultiplier;
            
            if (mult != 1f) {
                for (int i = 0; i < self._perFrameLights.Count; i++) {
                    var light = self._perFrameLights[i];
                    self._perFrameLights[i] = new LightingEngine.PerFrameLight(light.Position, light.Color * mult);
                }
            }
            orig(self, area);
        }

        private void On_LegacyLighting_ProcessArea(On_LegacyLighting.orig_ProcessArea orig, LegacyLighting self, Rectangle area) {
            float mult = GlobalLightMultiplier;

            if (mult != 1f) {
                var keys = new List<Point16>(self._tempLights.Keys);
                foreach (var key in keys) {
                    var color = self._tempLights[key];
                    self._tempLights[key] = new LegacyLighting.ColorTriplet(
                        color.R * mult,
                        color.G * mult,
                        color.B * mult
                    );
                }
            }
            orig(self, area);
        }

    }
}
