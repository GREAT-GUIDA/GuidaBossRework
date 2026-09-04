using GuidaSharedCode;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace GuidaBossRework // 替换为你的命名空间
{
    public class VirtualPlayerTargetSystem : ModSystem {
        // 这就是你要画上去的“表面”
        public static RenderTarget2D PlayerTarget;

        public override void Load() {
            if (!Main.dedServ) {
                Main.QueueMainThreadAction(() => {
                    PlayerTarget = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
                });

                Main.OnResolutionChanged += ResizeTarget;
            }
        }

        public override void Unload() {
            if (!Main.dedServ) {
                Main.OnResolutionChanged -= ResizeTarget;
                Main.RunOnMainThread(() => {
                    PlayerTarget?.Dispose();
                    PlayerTarget = null;
                });
            }
        }

        private void ResizeTarget(Vector2 obj) {
            if (Main.dedServ) return;
            Main.QueueMainThreadAction(() => {
                PlayerTarget?.Dispose();
                PlayerTarget = new RenderTarget2D(Main.graphics.GraphicsDevice, Main.screenWidth, Main.screenHeight);
            });
        }



        public static void UpdateVirtualPlayer(Player virtualPlayer) {
            if (Main.dedServ || VirtualPlayerTargetSystem.PlayerTarget == null || VirtualPlayerTargetSystem.PlayerTarget.IsDisposed)
                return;

            GraphicsDevice gd = Main.graphics.GraphicsDevice;
            //GuidaUtils.NewScreenTarget();
            Main.spriteBatch.End();

            RenderTargetBinding[] oldTargets = gd.GetRenderTargets();
            gd.SetRenderTarget(VirtualPlayerTargetSystem.PlayerTarget);

            gd.Clear(Color.Transparent);

            Main.PlayerRenderer.DrawPlayer(Main.Camera, virtualPlayer, virtualPlayer.position, 0f, virtualPlayer.fullRotationOrigin, 0f, 1f);

            gd.SetRenderTargets(oldTargets);

            Main.spriteBatch.Begin();
        }
    }
}