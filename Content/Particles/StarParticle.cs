using GuidaSharedCode;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameContent;
using Terraria.ID;
using Terraria;

namespace GuidaBossRework.Content.Particles
{
    public class StarParticle : Particle {
        public bool star = true;
        public bool ring = true;
        public bool setDrawColor = true;
        public float starWidthMulti = 1f;
        public float ringWidthMulti = 1f;
        public Color bloomColor = Color.White;

        public override Texture2D Texture => TextureAssets.Extra[ExtrasID.ThePerfectGlow].Value;

        public override void SetDefaults() {
            base.SetDefaults();
            timeLeft = 15;
            maxTimeLeft = 15;
            scale = 1f;

            star = true;
            ring = true;
            setDrawColor = true;

            localAI[0] = 1f;
            localAI[1] = 12f;
        }

        public override void AI() {
            if (setDrawColor) {
                color = Color.Lerp(bloomColor, Color.White, 0.5f);
            }

            localAI[0] += 2f;

            if (timeLeft < 15) {
                localAI[1] -= 0.8f;
            }

            timeLeft--;
            if (timeLeft <= 0) {
                Kill();
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Color lightColor) {
            Color drawColor = color * alpha * GuidaUtils.Smoothstep(0, 10, timeLeft);

            if (ring) {
                var bars = new List<GuidaSharedCode.VertexPositionColorTexture>();
                int segments = 20;
                float ringWidth = localAI[1] * ringWidthMulti;
                float ringRadius = localAI[0] * scale;

                for (int i = 0; i <= segments; i++) {
                    float angle = i * MathHelper.TwoPi / segments;
                    Vector2 vec = angle.ToRotationVector2();
                    Vector2 screenPos = position - Main.screenPosition;

                    bars.Add(new GuidaSharedCode.VertexPositionColorTexture(screenPos + vec * ringRadius, new Vector3((float)i / segments, 0f, 1f), drawColor * 1.2f));
                    bars.Add(new GuidaSharedCode.VertexPositionColorTexture(screenPos + vec * (ringRadius + ringWidth), new Vector3((float)i / segments, 1f, 1f), drawColor * 1.2f));
                }

                spriteBatch.EndAndBegin(BlendState.Additive, SamplerState.PointWrap);

                Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
                if (bars.Count >= 3) {
                    Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, bars.ToArray(), 0, bars.Count - 2);
                }

                spriteBatch.EndAndBeginDefault();
            }

            if (star) {
                Color starColor = drawColor;
                starColor.A = 0;
                Vector2 screenPos = position - Main.screenPosition;
                Vector2 origin = Texture.Size() / 2f;
                float starScale = scale * localAI[1] * starWidthMulti / 20f;

                var rot = MathHelper.PiOver2 + rotation;
                spriteBatch.Draw(Texture, screenPos, null, starColor, rot, origin, new Vector2(starScale, (2f + (float)Math.Abs(Math.Sin(rot) * 1)) * scale) * 0.6f, SpriteEffects.None, 0f);

                rot -= MathHelper.PiOver2;
                spriteBatch.Draw(Texture, screenPos, null, starColor, rot, origin, new Vector2(starScale, (2f + (float)Math.Abs(Math.Sin(rot) * 1)) * scale) * 0.6f, SpriteEffects.None, 0f);
            }

            return false;
        }
    }
}
