using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Chat;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;
using Terraria.UI.Gamepad;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.UI;

class TextureResizer
{
    public static RenderTarget2D RenderTexture(int num)
    {
        var graphicsDevice = Terraria.Main.instance.GraphicsDevice;
        var renderTarget = new RenderTarget2D(graphicsDevice, 52, 52);
        graphicsDevice.SetRenderTarget(renderTarget);
        graphicsDevice.Clear(Color.Transparent);
        
        var trashTexture = TextureAssets.Trash.Value;
        Color[] textureData = new Color[trashTexture.Width * trashTexture.Height];
        trashTexture.GetData(textureData);
        for (int i = 0; i < textureData.Length; i++)
        {
            textureData[i] = Color.Transparent;
        }
        trashTexture.SetData(textureData);
        
        

        //使用 SpriteBatch 绘制并调整纹理大小
        using (var spriteBatch = new SpriteBatch(graphicsDevice))
        {
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);
            Item item = new Item(num, 1);
            var s = Main.inventoryScale;
            
            Main.inventoryScale = 1;
            ItemSlot.Draw(spriteBatch,ref item, 1, new Vector2(0, 0) );
            Main.inventoryScale = s;
            spriteBatch.End();
        }

        return renderTarget;
        
    }
}