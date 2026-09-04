using GuidaSharedCode;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace GuidaBossRework.Content.Particles
{
    public class EnemyHitEffectParticle : EffectParticle {
        public float globalOpacity = 0.5f, time = 3f;
        public Vector2 globalOffset = Vector2.Zero;
        private float[] randomSeed = new float[10], bladeScales = new float[11];
        private bool updatedTime = false;
        internal bool fancy;

        protected override void SetupParticleDefaults() {
            timeLeft = 50;
            scale = 10;
        }

        protected override void SetupEffectLayers() {
            var layer = new EffectParticleLayer(ModAsset.TexCircleLight.Value, BlendState.Additive) {
                BaseColor = Color.Red,
                EndFrame = (int)(6),
                PositionOffset = globalOffset,
                CustomScaleCurve = t => scale * GuidaUtils.Smoothstep(-0.3f, 0.3f, t) * GuidaUtils.Smoothstep(1f, 0.6f, t) * 0.6f * 3,
                CustomOpacityCurve = t => GuidaUtils.Smoothstep(1f, 0.3f, t) * globalOpacity * 1f
            };
            AddEffectLayer(layer);

            layer = new EffectParticleLayer(ModAsset.TexCircleLight.Value, BlendState.Additive) {
                BaseColor = Color.White,
                EndFrame = (int)(4),
                PositionOffset = globalOffset,
                CustomScaleCurve = t => scale * GuidaUtils.Smoothstep(-0.3f, 0.3f, t) * GuidaUtils.Smoothstep(1f, 0.6f, t) * 0.6f * 2,
                CustomOpacityCurve = t => GuidaUtils.Smoothstep(1f, 0.3f, t) * globalOpacity * 1f
            };
            AddEffectLayer(layer);

            layer = new EffectParticleLayer(ModAsset.TexImpact.Value, BlendState.Additive) {
                BaseColor = Color.White,
                EndFrame = (int)(4),
                PositionOffset = globalOffset,
                CustomScaleCurve = t => scale * GuidaUtils.Smoothstep(-0.3f, 1.3f, t) * 0.6f * 2,
                CustomOpacityCurve = t => GuidaUtils.Smoothstep(1f, 0.3f, t) * globalOpacity * 1f
            };
            AddEffectLayer(layer);


            for (int i = 0; i < 4; i++) bladeScales[i] = Main.rand.NextFloat(0.7f, 1.3f);

            for (int i = 0; i < 4; i++) {
                float currentBladeScale = bladeScales[i];
                Vector2 randomOffset = Main.rand.NextVector2Circular(5f, 5f);
                int randomNum = Main.rand.Next(255);

                layer = new EffectParticleLayer(ModAsset.TexCircleBlade.Value, BlendState.Additive) {
                    BaseColor = new Color(255, randomNum, randomNum, 255),
                    EndFrame = 7 + Main.rand.Next(7),
                    BaseRotation = Main.rand.NextFloat(MathHelper.TwoPi),
                    PositionOffset = randomOffset,
                    CustomScaleCurve = t => 0.4f * currentBladeScale * 3 * scale / 10,
                    CustomScaleVector2Curve = t => new Vector2(1 - t, (t * 2 + 1) * 0.8f) * 1.1f,
                    CustomOpacityCurve = t => 0.25f * globalOpacity
                };
                AddEffectLayer(layer);
            }
        }

        public override void AI() {
            if (!updatedTime) {
                updatedTime = true;
                foreach (var ly in _effectLayers) ly.EndFrame = (int)(ly.EndFrame * time);
            }
            Lighting.AddLight(position, globalOpacity * GuidaUtils.Smoothstep(20, 50, timeLeft) * 2f, 0f, 0f);
            base.AI();
        }
    }
}
