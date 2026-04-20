using GuidaSharedCode;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using VertexPositionColorTexture = GuidaSharedCode.VertexPositionColorTexture;
using ReLogic.Peripherals.RGB;

namespace YetAnotherBossRework.Content.Particles
{
    public class WarningLineParticle : Particle {
        public float lineLength = 400f;
        public float lineWidth = 100f;
        public float lineRotation = 10f;
        public float timer = 0;
        public float time = 100;
        public float curve = 0;
        public bool smaller;
        public float arrowSpeed = 1;

        public override void SetDefaults() {
            drawLayer = ParticleLayer.BeforeNPCs;
            color = Color.Red;
            cutOffscreen = false;
            base.SetDefaults();
        }
        public override void AI() {
            timer += 1;
            if (timer >= time) Kill();
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Color lightColor) {
            Texture2D texture = ModAsset.TexArrow.Value;
            Texture2D texture2 = ModAsset.TexArrowLine.Value;
            
            float progress = timer / time;

            float scale = GuidaUtils.Smoothstep(0, 0.15f, progress) * GuidaUtils.Smoothstep(1, 0.85f, progress);


            float singleArrowLength = 20f;
            float drawscl = lineWidth / texture.Width;
            singleArrowLength = drawscl * texture.Height;
            float radius = 0;
            if (curve != 0) {
                radius = lineLength / curve;
            }
            for (float i = 0; i < lineLength; i += singleArrowLength) {
                float ins = i + (float)(Main.timeForVisualEffects * 6f * arrowSpeed) % singleArrowLength;
                float curveNow = (curve * ins / lineLength);
                Vector2 drawOffset = new Vector2(0, -ins);
                if (curveNow != 0) {
                    drawOffset = new Vector2(radius - (float)Math.Cos(curveNow) * radius, -(float)Math.Sin(curveNow) * radius);
                }
                drawOffset = drawOffset.RotatedBy(lineRotation);
                Vector2 drawPosition = position + drawOffset;

                Vector2 origin = texture.Size() / 2f;

                Vector2 drawScale = new Vector2(drawscl * scale, drawscl);

                if (!smaller) spriteBatch.Draw(
                    texture,
                    drawPosition - Main.screenPosition,
                    null,
                    color * (1 - (float)ins / lineLength) * Math.Min((float)ins / lineLength * 10, 1) * alpha,
                    lineRotation + curveNow,
                    origin,
                    drawScale,
                    SpriteEffects.None,
                    0f
                );
            }
            //spriteBatch.EndAndBeginAdd();
            for (int i = 1; i <= 2; i++) {
                float inss = (float)i - (float)(Main.timeForVisualEffects * 0.03f) % 1;

                spriteBatch.EndAndBeginDefault();

                Main.EntitySpriteDraw(
                    texture2,
                    position - Main.screenPosition,
                    null,
                    color2 * MathHelper.Lerp(0, 1, inss) * MathHelper.Lerp(2, 1, inss) * scale * alpha,
                    lineRotation,
                    new Vector2(texture2.Width / 2, texture2.Height),
                    new Vector2(lineWidth / texture2.Width * (GuidaUtils.Smoothstep(0, 1, 2 - inss) * 0.95f + (2 - inss) * 0.1f), lineLength / texture2.Height),
                    SpriteEffects.None,
                    0
                );


                spriteBatch.EndAndBeginAdd();
                //spriteBatch.EndAndBegin(SpriteSortMode.Deferred, BlendState.NonPremultiplied);
                //spriteBatch.EndAndBegin(SpriteSortMode.Immediate, BlendState.Additive);
                Main.EntitySpriteDraw(
                    texture2,
                    position - Main.screenPosition,
                    null,
                    color * MathHelper.Lerp(0, 1, inss) * MathHelper.Lerp(2, 1, inss) * scale * alpha,
                    lineRotation,
                    new Vector2(texture2.Width / 2, texture2.Height),
                    new Vector2(lineWidth / texture2.Width * (GuidaUtils.Smoothstep(0, 1, 2 - inss) * 0.95f + (2 - inss) * 0.1f), lineLength / texture2.Height),
                    SpriteEffects.None,
                    0
                );
                /*List<VertexPositionColorTexture> vertices = new List<VertexPositionColorTexture>();
                for (float j = 0; j < lineLength; j += singleArrowLength) {
                    float ins = j + (float)(Main.timeForVisualEffects * 6f) % singleArrowLength;
                    float curveNow = (curve * ins / lineLength);
                    Vector2 drawOffset = new Vector2(0, -ins);
                    if (curveNow != 0) {
                        //drawOffset = new Vector2(radius - (float)Math.Cos(curveNow) * radius, -(float)Math.Sin(curveNow) * radius);
                    }
                    drawOffset = drawOffset.RotatedBy(lineRotation);
                    Vector2 drawPosition = position + drawOffset;

                    float alpha = 1f - (float)j / lineLength;
                    Color trailColor = Color.White;//color * alpha;

                    float width = lineWidth * 1;

                    Vector2 offset = new Vector2(0, width);//.RotatedBy(lineRotation + curveNow + float.Pi / 2);

                    vertices.Add(new VertexPositionColorTexture(
                        drawPosition + offset - Main.screenPosition,
                        new Vector3(j / (float)lineLength, 1, 1),
                        trailColor
                    ));

                    vertices.Add(new VertexPositionColorTexture(
                        drawPosition - offset - Main.screenPosition,
                        new Vector3(j / (float)lineLength, 0, 1),
                        trailColor
                    ));
                }

                if (vertices.Count >= 3) {
                    //Main.NewText(1);

                    Main.graphics.GraphicsDevice.Textures[0] = texture2;
                    Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, vertices.ToArray(), 0, vertices.Count - 2);
                }
                spriteBatch.EndAndBeginDefault();*/
            }
            spriteBatch.EndAndBeginDefault();
            return false;
        }
    }
}
