using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>One item as a small drawing, in its own colour.</summary>
    public class ItemIcon : VisualElement
    {
        Item item;

        public ItemIcon()
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("icon");
            generateVisualContent += Draw;
        }

        public Item Item { get => item; set { item = value; MarkDirtyRepaint(); } }

        void Draw(MeshGenerationContext context)
        {
            float size = Mathf.Min(contentRect.width, contentRect.height);
            if (item == null || float.IsNaN(size) || size <= 0f) return;
            var p = context.painter2D;
            var o = new Vector2((contentRect.width - size) * 0.5f, (contentRect.height - size) * 0.5f);
            Color body = item.colour, light = Color.Lerp(body, Color.white, 0.38f), dark = Color.Lerp(body, Color.black, 0.42f);
            // Dark things on a dark sheet need an edge.
            var edge = body.maxColorComponent < 0.35f ? Color.Lerp(body, Color.white, 0.45f) : dark;

            void Fill(Color colour, params float[] xy)
            {
                p.fillColor = colour;
                p.BeginPath();
                for (int i = 0; i < xy.Length; i += 2) { var v = o + new Vector2(xy[i], xy[i + 1]) * size; if (i == 0) p.MoveTo(v); else p.LineTo(v); }
                p.ClosePath();
                p.Fill();
            }
            void Edge(params float[] xy)
            {
                p.strokeColor = edge;
                p.lineWidth = Mathf.Max(1f, size * 0.035f);
                p.lineJoin = LineJoin.Round;
                p.BeginPath();
                for (int i = 0; i < xy.Length; i += 2) { var v = o + new Vector2(xy[i], xy[i + 1]) * size; if (i == 0) p.MoveTo(v); else p.LineTo(v); }
                p.ClosePath();
                p.Stroke();
            }

            switch (item.shape)
            {
                case Shape.Gem:
                    Fill(body, .5f, .08f, .84f, .36f, .5f, .93f, .16f, .36f);
                    Fill(light, .5f, .08f, .62f, .36f, .38f, .36f);
                    Fill(dark, .62f, .36f, .84f, .36f, .5f, .93f);
                    Edge(.5f, .08f, .84f, .36f, .5f, .93f, .16f, .36f);
                    break;
                case Shape.Plate:
                    Fill(body, .10f, .40f, .60f, .22f, .92f, .44f, .42f, .66f);
                    Fill(dark, .10f, .40f, .42f, .66f, .42f, .78f, .10f, .52f);
                    Fill(light, .42f, .66f, .92f, .44f, .92f, .56f, .42f, .78f);
                    break;
                case Shape.Plank:
                    for (int i = 0; i < 3; i++) Fill(i == 1 ? light : body, .10f, .24f + i * .19f, .74f, .16f + i * .19f, .90f, .26f + i * .19f, .26f, .35f + i * .19f);
                    Fill(dark, .10f, .62f, .26f, .73f, .26f, .84f, .10f, .72f);
                    Fill(body, .26f, .73f, .90f, .64f, .90f, .74f, .26f, .84f);
                    break;
                case Shape.Cloth:
                    Fill(body, .14f, .22f, .80f, .16f, .88f, .74f, .22f, .84f);
                    Fill(light, .14f, .22f, .80f, .16f, .56f, .42f, .18f, .46f);
                    Fill(dark, .22f, .84f, .88f, .74f, .84f, .60f, .20f, .70f);
                    break;
                case Shape.Pick:
                    Fill(new Color(.55f, .38f, .22f), .20f, .84f, .60f, .34f, .68f, .41f, .28f, .91f);
                    Fill(body, .28f, .16f, .60f, .16f, .84f, .40f, .84f, .72f, .74f, .48f, .54f, .27f);
                    Fill(light, .28f, .16f, .60f, .16f, .70f, .26f, .54f, .27f);
                    break;
                case Shape.Helmet:
                    Fill(body, .18f, .50f, .24f, .26f, .42f, .12f, .60f, .12f, .77f, .26f, .82f, .50f, .82f, .82f, .64f, .82f, .64f, .54f, .36f, .54f, .36f, .82f, .18f, .82f);
                    Fill(light, .24f, .26f, .42f, .12f, .50f, .12f, .46f, .42f, .20f, .42f);
                    Fill(dark, .18f, .46f, .82f, .46f, .82f, .55f, .18f, .55f);
                    break;
                case Shape.Chest:
                    Fill(body, .10f, .24f, .34f, .13f, .42f, .24f, .58f, .24f, .66f, .13f, .90f, .24f, .85f, .48f, .74f, .44f, .72f, .88f, .28f, .88f, .26f, .44f, .15f, .48f);
                    Fill(light, .34f, .32f, .48f, .36f, .48f, .56f, .34f, .52f);
                    Fill(dark, .52f, .36f, .66f, .32f, .66f, .52f, .52f, .56f);
                    break;
                case Shape.Legs:
                    Fill(body, .22f, .12f, .78f, .12f, .82f, .88f, .57f, .88f, .52f, .40f, .48f, .40f, .43f, .88f, .18f, .88f);
                    Fill(light, .22f, .12f, .78f, .12f, .785f, .24f, .215f, .24f);
                    Fill(dark, .20f, .56f, .45f, .56f, .44f, .66f, .195f, .66f);
                    Fill(dark, .55f, .56f, .80f, .56f, .805f, .66f, .56f, .66f);
                    break;
                case Shape.Boots:
                    foreach (float x in new[] { 0f, .43f })
                    {
                        Fill(body, .16f + x, .22f, .36f + x, .22f, .37f + x, .58f, .50f + x, .68f, .50f + x, .80f, .14f + x, .80f);
                        Fill(dark, .14f + x, .76f, .50f + x, .76f, .50f + x, .84f, .14f + x, .84f);
                        Fill(light, .16f + x, .22f, .36f + x, .22f, .36f + x, .31f, .16f + x, .31f);
                    }
                    break;
                case Shape.Sword:
                    Fill(new Color(.42f, .29f, .18f), .30f, .62f, .38f, .70f, .20f, .88f, .12f, .80f);
                    Fill(body, .90f, .08f, .87f, .24f, .44f, .67f, .33f, .56f, .76f, .11f);
                    Fill(light, .90f, .08f, .76f, .11f, .33f, .56f, .385f, .615f);
                    Edge(.90f, .08f, .87f, .24f, .44f, .67f, .33f, .56f, .76f, .11f);
                    Fill(dark, .22f, .50f, .29f, .43f, .57f, .71f, .50f, .78f);
                    break;
                case Shape.Axe:
                    Fill(new Color(.42f, .29f, .18f), .20f, .86f, .62f, .20f, .70f, .25f, .28f, .91f);
                    Fill(body, .58f, .22f, .74f, .30f, .84f, .50f, .72f, .66f, .56f, .56f, .50f, .40f);
                    Fill(light, .84f, .50f, .72f, .66f, .56f, .56f, .60f, .52f, .70f, .56f, .77f, .46f);
                    Fill(body, .58f, .22f, .52f, .34f, .36f, .22f, .44f, .12f);
                    Edge(.58f, .22f, .74f, .30f, .84f, .50f, .72f, .66f, .56f, .56f, .50f, .40f);
                    break;
                case Shape.Spear:
                    Fill(new Color(.42f, .29f, .18f), .10f, .86f, .64f, .30f, .69f, .35f, .15f, .91f);
                    Fill(body, .92f, .06f, .88f, .28f, .70f, .38f, .61f, .29f, .71f, .11f);
                    Fill(light, .92f, .06f, .71f, .11f, .61f, .29f, .655f, .335f);
                    Edge(.92f, .06f, .88f, .28f, .70f, .38f, .61f, .29f, .71f, .11f);
                    break;
                case Shape.Naginata:
                    Fill(new Color(.42f, .29f, .18f), .08f, .88f, .56f, .38f, .61f, .43f, .13f, .93f);
                    Fill(dark, .50f, .34f, .54f, .30f, .69f, .45f, .65f, .49f);
                    Fill(body, .56f, .36f, .66f, .20f, .78f, .10f, .95f, .05f, .90f, .20f, .80f, .33f, .65f, .45f);
                    Fill(light, .95f, .05f, .90f, .20f, .80f, .33f, .65f, .45f, .605f, .405f, .74f, .27f, .85f, .16f);
                    Edge(.56f, .36f, .66f, .20f, .78f, .10f, .95f, .05f, .90f, .20f, .80f, .33f, .65f, .45f);
                    break;
                case Shape.Scythe when item.id == Arms.Id(Grip.Scythe, Arms.Mascar):
                    Fill(Arms.Mascar.body, .80f, .04f, .86f, .04f, .86f, .90f, .83f, .97f, .80f, .90f);
                    for (int i = 0; i < 4; i++)
                    {
                        float y = i * .15f;
                        Fill(Arms.Mascar.body, .82f, .07f + y, .58f, .04f + y, .34f, .10f + y, .18f, .20f + y, .06f, .36f + y, .22f, .27f + y, .38f, .20f + y, .58f, .16f + y, .82f, .16f + y);
                        Fill(Arms.Mascar.glow, .78f, .11f + y, .58f, .10f + y, .37f, .15f + y, .22f, .23f + y, .10f, .33f + y, .23f, .255f + y, .38f, .185f + y, .58f, .145f + y, .78f, .145f + y);
                        Fill(Arms.Mascar.edge, .78f, .06f + y, .88f, .06f + y, .88f, .16f + y, .78f, .16f + y);
                    }
                    break;
                case Shape.Scythe:
                    Fill(new Color(.42f, .29f, .18f), .30f, .92f, .70f, .12f, .77f, .15f, .37f, .95f);
                    Fill(body, .76f, .10f, .54f, .05f, .30f, .11f, .13f, .26f, .05f, .46f, .20f, .32f, .36f, .24f, .54f, .22f, .71f, .27f);
                    Fill(light, .05f, .46f, .20f, .32f, .36f, .24f, .54f, .22f, .71f, .27f, .73f, .20f, .54f, .15f, .33f, .18f, .17f, .29f);
                    Edge(.76f, .10f, .54f, .05f, .30f, .11f, .13f, .26f, .05f, .46f, .20f, .32f, .36f, .24f, .54f, .22f, .71f, .27f);
                    break;
                case Shape.Rifle:
                    Fill(dark, .10f, .82f, .24f, .66f, .34f, .74f, .20f, .94f);
                    Fill(new Color(.19f, .17f, .21f), .24f, .66f, .56f, .34f, .66f, .44f, .34f, .74f);
                    Fill(new Color(.30f, .29f, .33f), .56f, .36f, .90f, .04f, .95f, .09f, .62f, .42f);
                    Fill(Arms.Carapace.edge, .50f, .36f, .56f, .20f, .66f, .28f, .60f, .38f); Fill(Arms.Carapace.edge, .62f, .25f, .68f, .11f, .77f, .18f, .71f, .28f);
                    Fill(new Color(.19f, .17f, .21f), .40f, .62f, .50f, .72f, .44f, .84f, .36f, .76f);
                    Fill(Arms.Carapace.glow, .36f, .60f, .54f, .42f, .565f, .445f, .385f, .625f);
                    break;
                case Shape.Goods:
                    Goods(Fill, body, light, dark);
                    break;
                default:
                    Fill(body, .28f, .22f, .62f, .16f, .86f, .40f, .82f, .72f, .52f, .86f, .18f, .74f, .12f, .44f);
                    Fill(light, .28f, .22f, .62f, .16f, .54f, .42f, .30f, .46f, .12f, .44f);
                    Fill(dark, .54f, .42f, .86f, .40f, .82f, .72f, .52f, .86f);
                    Edge(.28f, .22f, .62f, .16f, .86f, .40f, .82f, .72f, .52f, .86f, .18f, .74f, .12f, .44f);
                    break;
            }
        }

        delegate void Filler(Color colour, params float[] xy);

        void Goods(Filler fill, Color body, Color light, Color dark)
        {
            switch (item.id)
            {
                case "table":
                    fill(dark, .16f, .42f, .24f, .42f, .24f, .86f, .16f, .86f);
                    fill(dark, .76f, .42f, .84f, .42f, .84f, .86f, .76f, .86f);
                    fill(body, .08f, .32f, .92f, .32f, .92f, .46f, .08f, .46f);
                    fill(light, .16f, .22f, .84f, .22f, .92f, .32f, .08f, .32f);
                    break;
                case "furnace":
                    fill(body, .16f, .26f, .84f, .26f, .84f, .88f, .16f, .88f);
                    fill(light, .12f, .18f, .88f, .18f, .88f, .28f, .12f, .28f);
                    fill(new Color(1f, .55f, .2f), .32f, .52f, .68f, .52f, .68f, .80f, .32f, .80f);
                    break;
                case "bed":
                    fill(dark, .08f, .34f, .16f, .34f, .16f, .82f, .08f, .82f);
                    fill(dark, .86f, .52f, .92f, .52f, .92f, .82f, .86f, .82f);
                    fill(body, .16f, .54f, .86f, .54f, .86f, .74f, .16f, .74f);
                    fill(new Color(.88f, .89f, .92f), .17f, .44f, .38f, .44f, .38f, .56f, .17f, .56f);
                    break;
                case "chest":
                    fill(body, .12f, .42f, .88f, .42f, .88f, .82f, .12f, .82f);
                    fill(light, .12f, .30f, .20f, .20f, .80f, .20f, .88f, .30f, .88f, .42f, .12f, .42f);
                    fill(new Color(.88f, .74f, .32f), .44f, .38f, .56f, .38f, .56f, .54f, .44f, .54f);
                    break;
                case "mannequin":
                    fill(body, .42f, .10f, .58f, .10f, .60f, .26f, .40f, .26f);
                    fill(body, .26f, .30f, .74f, .30f, .62f, .60f, .38f, .60f);
                    fill(dark, .47f, .60f, .53f, .60f, .53f, .84f, .47f, .84f);
                    fill(dark, .28f, .84f, .72f, .84f, .72f, .90f, .28f, .90f);
                    break;
                case "sign":
                    fill(dark, .46f, .56f, .54f, .56f, .54f, .92f, .46f, .92f);
                    fill(body, .10f, .16f, .90f, .16f, .90f, .58f, .10f, .58f);
                    fill(dark, .20f, .27f, .80f, .27f, .80f, .32f, .20f, .32f);
                    fill(dark, .28f, .41f, .72f, .41f, .72f, .46f, .28f, .46f);
                    break;
                case "lantern":
                    fill(new Color(.35f, .38f, .43f), .30f, .20f, .50f, .08f, .70f, .20f, .70f, .28f, .30f, .28f);
                    fill(body, .34f, .28f, .66f, .28f, .66f, .74f, .34f, .74f);
                    fill(light, .44f, .36f, .56f, .36f, .56f, .66f, .44f, .66f);
                    fill(new Color(.35f, .38f, .43f), .28f, .74f, .72f, .74f, .72f, .84f, .28f, .84f);
                    break;
                case "teleporter":
                    fill(new Color(.30f, .34f, .42f), .08f, .72f, .30f, .60f, .70f, .60f, .92f, .72f, .70f, .86f, .30f, .86f);
                    fill(body, .20f, .72f, .36f, .65f, .64f, .65f, .80f, .72f, .64f, .80f, .36f, .80f);
                    fill(light, .47f, .10f, .53f, .10f, .53f, .62f, .47f, .62f);
                    fill(body, .26f, .24f, .31f, .24f, .31f, .60f, .26f, .60f);
                    fill(body, .69f, .24f, .74f, .24f, .74f, .60f, .69f, .60f);
                    break;
                case "rover":
                    fill(body, .06f, .44f, .34f, .44f, .44f, .24f, .76f, .24f, .90f, .46f, .94f, .64f, .06f, .64f);
                    fill(new Color(.10f, .16f, .24f), .48f, .30f, .73f, .30f, .82f, .46f, .42f, .46f);
                    foreach (float x in new[] { .12f, .40f, .68f }) fill(new Color(.55f, .58f, .64f), x + .05f, .58f, x + .15f, .58f, x + .20f, .68f, x + .15f, .80f, x + .05f, .80f, x, .68f);
                    break;
                case "lettuce":
                    fill(dark, .50f, .12f, .78f, .24f, .90f, .50f, .78f, .78f, .50f, .88f, .22f, .78f, .10f, .50f, .22f, .24f);
                    fill(body, .50f, .20f, .72f, .30f, .80f, .52f, .68f, .74f, .46f, .80f, .26f, .68f, .20f, .46f, .30f, .28f);
                    fill(light, .48f, .32f, .64f, .40f, .66f, .58f, .52f, .68f, .36f, .60f, .34f, .42f);
                    break;
                case "tomato":
                    fill(body, .34f, .26f, .66f, .26f, .86f, .44f, .86f, .66f, .68f, .86f, .32f, .86f, .14f, .66f, .14f, .44f);
                    fill(light, .30f, .36f, .44f, .34f, .36f, .50f, .24f, .54f);
                    fill(new Color(.35f, .58f, .25f), .50f, .30f, .28f, .34f, .42f, .24f, .46f, .10f, .54f, .10f, .58f, .24f, .72f, .34f);
                    break;
                case "pumpkin":
                    fill(dark, .28f, .30f, .72f, .30f, .92f, .48f, .90f, .70f, .72f, .86f, .28f, .86f, .10f, .70f, .08f, .48f);
                    fill(body, .36f, .28f, .64f, .28f, .72f, .58f, .64f, .88f, .36f, .88f, .28f, .58f);
                    fill(light, .44f, .30f, .54f, .30f, .57f, .58f, .54f, .84f, .44f, .84f, .41f, .58f);
                    fill(new Color(.35f, .50f, .22f), .46f, .30f, .48f, .12f, .60f, .10f, .55f, .30f);
                    break;
                case "salad": case "soup":
                    fill(light, .12f, .46f, .30f, .36f, .70f, .36f, .88f, .46f, .70f, .54f, .30f, .54f);
                    fill(body, .20f, .46f, .32f, .30f, .48f, .36f, .62f, .26f, .80f, .46f, .68f, .52f, .32f, .52f);
                    fill(new Color(.86f, .84f, .78f), .10f, .48f, .90f, .48f, .80f, .74f, .62f, .86f, .38f, .86f, .20f, .74f);
                    fill(new Color(.62f, .60f, .56f), .34f, .84f, .66f, .84f, .64f, .91f, .36f, .91f);
                    break;
                case "pie":
                    fill(light, .08f, .44f, .30f, .28f, .70f, .28f, .92f, .44f, .70f, .58f, .30f, .58f);
                    fill(body, .18f, .44f, .34f, .34f, .66f, .34f, .82f, .44f, .66f, .52f, .34f, .52f);
                    fill(dark, .08f, .46f, .30f, .60f, .70f, .60f, .92f, .46f, .80f, .74f, .20f, .74f);
                    break;
                default: fill(body, .2f, .2f, .8f, .2f, .8f, .8f, .2f, .8f); break;
            }
        }
    }
}
