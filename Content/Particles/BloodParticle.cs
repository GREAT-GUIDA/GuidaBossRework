using GuidaSharedCode;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Microsoft.Xna.Framework;

namespace GuidaBossRework.Content.Particles
{
    public class BloodParticle : Particle {
        public override void SetDefaults() {
            drawLayer = ParticleLayer.BeforeNPCs;
            base.SetDefaults();
            light = 0.0f;
            cutOffscreen = true;
            frame = Main.rand.Next(3);
            ai[0] = Main.rand.NextFloat();
            maxTimeLeft = 40;
            useLighting = true;
        }

        public override void AI() {
            velocity *= 0.99f;
            velocity.Y += 0.1f;
            position += velocity;
            timeLeft--;

            alpha = GuidaUtils.Smoothstep(0, 40, timeLeft);
            if (timeLeft <= 0) {
                Kill();
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Color lightColor) {
            Texture2D texture = ModAsset.BloodParticle.Value;
            var rect = new Rectangle(0, texture.Height / 3 * frame, texture.Width, texture.Height / 3);
            var drawColor = Color.Lerp(color.OffsetHSL(ai[0] * 0.2f - 0.1f, 0, 0), lightColor.MultiplyRGBA(color), 0.5f);
            var pos = position - Main.screenPosition;
            var scl = scale * 1.2f;
            if(light > 0f)spriteBatch.EndAndBeginAdd();
            spriteBatch.Draw(texture, pos, rect, drawColor * alpha, rotation, rect.Size() / 2, scl, SpriteEffects.None, 0f);
            spriteBatch.EndAndBeginDefault();
            //if (type == 1) scl = scale * GuidaUtils.Smoothstep(0, 60, timeLeft);
            //var pos = position - Main.screenPosition;
            //if (type == 2) pos = position;
            //spriteBatch.EndAndBeginAdd();
            //spriteBatch.Draw(texture, pos, rect, drawColor * alpha, rotation, rect.Size() / 2, scl, SpriteEffects.None, 0f);
            //if (type == 2) spriteBatch.Draw(ModAssets.glowTexture, pos, null, new Color(0, 120, 200, 150) * alpha * 0.4f, rotation, ModAssets.glowTexture.Size() / 2, scl * 0.2f, SpriteEffects.None, 0f);
            //spriteBatch.EndAndBeginDefault();

            return false;
        }
    }
}
