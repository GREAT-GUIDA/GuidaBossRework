using GuidaSharedCode;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;
using Terraria;
using Terraria.ID;
using ReLogic.Content;
using Terraria.Graphics.Shaders;

namespace GuidaBossRework.Content.BoC {
    public class BoCEffect : ScreenEffectSystem.IScreenEffect {
        public string Name => "BoCEffect";
        public float Intensity { get; set; } = 0f;

        public float Brightness = 1f;
        public bool IsActive => Intensity > 0.01f;

        public float FadeSpeed { get; set; }

        public Color EffectColor = new Color(200, 230, 255);

        public bool ForceActive = false;
        public bool ForceInactive = false;

        public float lastCheckResult = 0;
        public int lastCheckFrame = -1;
        public float targetIntensity;

        public String skyName = "GuidaBossRework:BoCSky";
        public String filterName = "GuidaBossRework:BoCScreenDistortion";
        public float screenScale = 1;
        public float screenRot = 0;
        public float distortion = 0;

        public void Initialize() {
            if (!Main.dedServ) {
                SkyManager.Instance[skyName] = new BoCSky();

                var shaderRef = ModAsset.BoCScreenDistortion;
                var shaderData = new ScreenShaderData(shaderRef, "P0");
                shaderData.UseImage(ModAsset.TexScreenDistortion);
                Filters.Scene[filterName] = new Filter(shaderData, EffectPriority.Medium);
            }
        }

        public float TargetIntensity() {
            if (ForceInactive) return 0;
            if (ForceActive) return 0;

            if (Main.GameUpdateCount == lastCheckFrame) {
                return lastCheckResult;
            }
            lastCheckFrame = (int)Main.GameUpdateCount;

            bool bossActive = CheckBossConditions();

            lastCheckResult = (bossActive) ? targetIntensity : 0;
            return lastCheckResult;
        }

        public void OnActivate() {
            if (SkyManager.Instance[skyName] != null) {
                SkyManager.Instance.Activate(skyName);
            }
        }

        public void OnUpdate() {
            EffectColor = new Color(100, 130, 155);
            ScreenEffectSystem.GlowColor = Color.Lerp(Color.White, EffectColor, Intensity);
            if (SkyManager.Instance[skyName] is BoCSky sky) {
                sky.Intensity = Intensity;
                sky.Brightness = Brightness;
            }
            if (IsActive) {
                if (!SkyManager.Instance[skyName].IsActive()) {
                    SkyManager.Instance.Activate(skyName);
                }

            } else {
                if (SkyManager.Instance[skyName].IsActive()) {
                    SkyManager.Instance.Deactivate(skyName);
                }
            }

            if (IsActive) {
                Vector2 screenSize = new Vector2(
                    Main.graphics.GraphicsDevice.PresentationParameters.BackBufferWidth,
                    Main.graphics.GraphicsDevice.PresentationParameters.BackBufferHeight
                );

                if (!Filters.Scene[filterName].IsActive()) {
                    Filters.Scene.Activate(filterName).GetShader()
                        .UseImage(ModAsset.TexScreenDistortion)
                        .UseImageOffset(Main.screenPosition / screenSize)
                        .UseIntensity(Intensity + distortion)
                        .UseColor(new Vector3(screenScale, screenRot, 0));
                } else {
                    Filters.Scene[filterName].GetShader()
                        .UseImageOffset(Main.screenPosition / screenSize)
                        .UseIntensity(Intensity * 1 + distortion)
                        .UseProgress(screenScale)
                        .UseColor(new Vector3(screenScale, screenRot, 0));
                }
            } else if (Filters.Scene[filterName].IsActive()) {
                Filters.Scene[filterName].GetShader()
                    .UseIntensity(Intensity);

                if (Intensity <= 0.01f) {
                    Filters.Scene[filterName].Deactivate();
                }
            }

        }

        public void OnDeactivate() {
            if (SkyManager.Instance[skyName] != null &&
                SkyManager.Instance[skyName].IsActive()) {
                SkyManager.Instance[skyName].Deactivate();
            }
        }

        public void Unload() {
            lastCheckResult = 0;
            lastCheckFrame = -1;
        }

        private bool CheckBossConditions() {

            for (int i = 0; i < Main.maxNPCs; i++) {
                NPC npc = Main.npc[i];
                if (!npc.active) continue;

                if (npc.type == NPCID.EyeofCthulhu) {

                    return true;
                }
            }
            return false;
        }
    }

    public class BoCSky : MyCustomSky {
        public override void Update(GameTime gameTime) {
            base.Update(gameTime);
        }
        public override Color OnTileColor(Color inColor) {
            float intensity = Intensity;
            Main.ColorOfTheSkies = Color.Lerp(Main.ColorOfTheSkies, new Color(50, 50, 50, 255), intensity);
            return Color.Lerp(Main.ColorOfTheSkies, new Color(180, 180, 180, 255), intensity);
        }
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth) {
            float width = Main.screenWidth * 2.5f;
            float height = Main.screenHeight * 3f;

            int offx = (int)(width - Main.screenWidth) / 2;
            int offy = (int)(height - Main.screenHeight) / 2;

        }
    }
}
