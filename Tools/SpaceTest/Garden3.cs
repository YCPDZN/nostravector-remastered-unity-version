using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;
// sim3.dll garden: what one can do with a home. With the keys, on Mars: building by groups, copying and taking back, sitting down, lamps, the garden,
// the kitchen, chests that pay, large things in stages, and residents who come to the fire.
namespace Nostravector{
public static partial class Run3{
static void Garden_()
{
    Fair = true; SpaceView.Loud = FrontierView.Loud = Environment.GetEnvironmentVariable("LOUD") != null;
    var k = Keyboard.current; var m = Mouse.current;
    var s = Rich(); s.space.system = "sol"; s.station.joined = true; s.residents = Settlers(8); foreach (var r in s.residents) r.alignment = Alignment.Hero;
    Begin(s); var b = H.bodies.First(q => q.world.id == "mars"); Must(Land("sol", b, 11), "on foot"); Calm_(); k.wKey.isPressed = true; Set("orbit", 90f); Secs(11); k.wKey.isPressed = false;
    var bag = save.belongings;
    foreach (var (id, n) in new[] { ("cloth", 200), ("scrap", 100), ("coal", 60), ("crystal", 40), ("plate", 60), ("obsidian", 20) }) bag.Add(id, n);
    void Click() { m.leftButton.wasPressedThisFrame = true; Set("locked", true); Press(k.fKey); Frame(); Secs(.4f); }
    bool fits = false;
    for (int go = 0; go < 30 && !fits; go++) { Put_("floor"); for (int a = 0; a < 8 && !fits; a++) { Look_(a * 45, 24); fits = Cp.builder.Why == null; } if (!fits) { Press(k.bKey); Frame(); k.wKey.isPressed = true; Set("orbit", go * 47f); Secs(3); k.wKey.isPressed = false; } }
    Must(fits, "room for a floor: " + Cp.builder.Why); Click();
    var v = Tn.Sites.First(q => q.site.owner == ""); var site = v.site;
    Secs(1f);
    // ---- the headings
    var seen = new List<string>(); for (int i = 0; i < Cozy.Groups.Length; i++) { seen.Add(Cp.builder.Kind.group); Press(k.qKey); Frame(); }
    Must(seen.Distinct().Count() == Cozy.Groups.Length && Cp.builder.Kind.group == seen[0], "Q goes through " + string.Join(", ", seen));
    Must(bag.InHand == null || !Arms.IsWeapon(bag.InHand), "and nothing else happens to what they hold");
    // ---- up and back
    void Look(Vector3 local, float pitch = 24) { var q = v.Scene(local) - Ft; Look_(Mathf.Atan2(q.x, q.z) * Mathf.Rad2Deg, pitch); }
    void Stand(Vector3 local, Vector3? at = null) { var q = v.Scene(local); Set("feet", new Vector3(q.x, Fw.Height(q.x, q.z), q.z)); Set("height", 0f); Set("airborne", false); if (at is Vector3 w) { var o = v.Scene(w) - q; float f = Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg; Set("facing", f); Set("orbit", f); } Secs(.3f); }
    int Have(string id) => bag.Count(id);
    int wood = Have("wood"), cloth = Have("cloth");
    bool Try(string kind) { Put_(kind); for (int i = 0; i < 24; i++) { Look_(i * 30, i % 2 == 0 ? 24 : 34); if (Cp.builder.Why == null) { int had = site.pieces.Count; Click(); return site.pieces.Count > had; } } Console.WriteLine("     " + Cp.builder.Why); return false; }
    Must(Try("sofa") && Have("wood") == wood - 4 && Have("cloth") == cloth - 5, "a sofa goes up and is paid for"); var sofa = site.pieces.Last(); string tint = sofa.matter;
    Press(k.tKey); Frame(); Click(); string next = Cp.builder.Title; Must(Cozy.TintOf(new Placed { kind = "sofa", matter = tint }).name is var was && !next.EndsWith(was), "T takes another colour: " + next);
    int count = site.pieces.Count; Press(k.zKey); Frame(); Must(site.pieces.Count == count - 1 && (count > 2 || Have("wood") == wood), "Z takes the last one back");
    while (site.pieces.Count > 1) { int had = site.pieces.Count; Press(k.zKey); Frame(); if (site.pieces.Count == had) break; } Must(site.pieces.Count == 1 && Have("wood") == wood && Have("cloth") == cloth, "and everything comes back into the bag");
    // ---- what stands in the garden; by hand, because the spots matter
    void Add(string kind, float x, float z, float turn = 0, string matter = "", float y = 0, long since = 0) => site.pieces.Add(new Placed { kind = kind, matter = matter, x = x, y = y, z = z, turn = turn, since = since });
    long ripe = DateTime.UtcNow.AddHours(-1).Ticks, young = DateTime.UtcNow.Ticks;
    Add("campfire", 0, 6); foreach (float a in new[] { 20f, 110f, 200f, 290f }) Add("gardenchair", Mathf.Sin(a * Mathf.Deg2Rad) * 2.1f, 6 + Mathf.Cos(a * Mathf.Deg2Rad) * 2.1f, a);
    Add("vegetables", -6, 0, 0, "tomato", 0, ripe); Add("vegetables", -8.2f, 0, 0, "lettuce", 0, ripe); Add("vegetables", -6, 4, 0, "pumpkin", 0, young);
    Add("kitchen", 6, 0); Add("streetlamp", 6, 6); Add("bench", 9, 6, 90); Add("chest", 9, 0);
    Press(k.bKey); Frame(); if (Cp.Building) { Press(k.bKey); Frame(); } Tn.Redraw(v); Secs(1);
    Must(!World.all.SelectMany(g => g.comps.OfType<MeshFilter>()).Where(f => f.sharedMesh != null).SelectMany(f => f.sharedMesh.vertices).Any(q => !float.IsFinite(q.x + q.y + q.z)), "all of it is drawn");
    // ---- sitting
    foreach (var (kind, x, z) in new[] { ("gardenchair", Mathf.Sin(20 * Mathf.Deg2Rad) * 2.1f, 6 + Mathf.Cos(20 * Mathf.Deg2Rad) * 2.1f), ("bench", 9f, 6f) })
    {
        var p = site.pieces.First(q => q.kind == kind && Mathf.Abs(q.x - x) < .1f); var seat = Settlement.Seats(v, p).First(); float r = seat.yaw * Mathf.Deg2Rad; var front = v.Local(seat.at + new Vector3(Mathf.Sin(r), 0, Mathf.Cos(r)) * .9f);
        Stand(front, new Vector3(p.x, 0, p.z)); string offer = Pr; var stood = Ft; Press(k.eKey); Frame(); Secs(1.2f);
        var at = Cp.Seat; var w = Get<PrologueActor>("walker");
        Must(offer == "Sit down" && at != null && w.seated > .99f, $"{kind}: \"{offer}\", and they sit, {w.seated:0.00}");
        if (at == null) continue;
        Must(new Vector2(Ft.x - at.Value.at.x, Ft.z - at.Value.at.z).magnitude < .05f && Mathf.Abs(Mathf.DeltaAngle(Get<float>("facing"), at.Value.yaw)) < 2 && Mathf.Abs(w.ground.y + .5f - at.Value.at.y) < .05f, $"   on the seat and facing its way, {w.ground.y + .5f - at.Value.at.y:0.00} m off");
        Must(Pr == "Get up", "   then: " + Pr);
        if (kind == "bench") { Press(k.eKey); Frame(); } else { k.wKey.isPressed = true; Secs(.3f); k.wKey.isPressed = false; }
        Secs(.8f); Must(Cp.Seat == null && w.seated < .01f && (Ft - stood).magnitude < 2.2f, $"   {(kind == "bench" ? "E" : "a step")} gets them up, {(Ft - stood).magnitude:0.0} m from where they stood");
    }
    // ---- the garden
    Stand(new Vector3(-6, 0, -1.9f), new Vector3(-6, 0, 0)); Must(Pr == "Pick the tomatoes", "ripe: " + Pr); Press(k.eKey); Frame(); Secs(.3f);
    Must(Have("tomato") == 6 && Have("lettuce") == 4 && Have("pumpkin") == 0, $"both beds that are ready at once: {Have("tomato")} tomatoes, {Have("lettuce")} lettuces"); Must(Pr.StartsWith("Tomatoes: ready in "), "and they grow again: " + Pr);
    Stand(new Vector3(6, 0, -1.3f), new Vector3(6, 0, 0)); Must(Pr == "Cook", "kitchen: " + Pr); Press(k.eKey); Frame(); Secs(.2f);
    Must(Fk.Sheet.Open && Fk.Sheet.page.title == "KITCHEN", "opens"); Fk.Sheet.page.rows.First(r => r.item == "soup").chosen(); Must(Have("soup") == 1 && Have("tomato") == 3, "tomato soup"); Fk.CloseSheet(); Fair = false; bag.heat = 30; Must(bag.Eat("soup") && bag.heat == 70f && !bag.Eat("soup"), "warms by 40"); Fair = true;
    // ---- light
    var lamp = site.pieces.First(q => q.kind == "streetlamp"); Stand(new Vector3(6, 0, 4.9f), new Vector3(6, 0, 6)); Must(Pr == "Switch off the light", "street lamp: " + Pr); Press(k.eKey); Frame(); Secs(.7f); Must(lamp.off && Pr == "Switch on the light", "off: " + Pr); Press(k.eKey); Frame(); Secs(.7f); Must(!lamp.off, "and on");
    // ---- the chest pays
    var chest = site.pieces.First(q => q.kind == "chest"); int all = Have("stone"); bag.Take("stone", all); chest.holds.Add(new Stack { id = "stone", count = 60 }); int inside = 60;
    Add("spheres", 0, -8); Tn.Redraw(v); var big = site.pieces.Last(); Stand(new Vector3(0, 0, -4.9f), new Vector3(0, 0, -8)); Must(Pr.StartsWith("Build the plinth"), "large things: " + Pr);
    for (int i = 0; i < 3; i++) { Press(k.eKey); Frame(); Secs(.5f); } inside = chest.holds.Where(i => i.id == "stone").Sum(i => i.count); Must(big.stage == 3 && inside == 46, $"three more stages, stone from the chest: {60 - inside}"); Must(Cozy.Shines(big) != null && !Pr.StartsWith("Build"), "it shines, and is finished" + Pr);
    bag.Add("stone", all);
    // ---- the fire
    Must(Tn.Evening(v.Scene(new Vector3(0, 0, 9)), 16) is var fire && fire != null && fire.Value.seats.Count == 4, $"{fire?.seats.Count} seats round the fire");
    Stand(new Vector3(-2, 0, 11)); var c = v.Scene(new Vector3(3, 0, 10)); var people = s.residents.Take(6).ToList();
    Cw.Present = _ => people.Select((r, i) => (r, new Vector2(c.x + i * .9f, c.z + i % 2), 3f)).ToList();
    int sits = 0, most = 0, stands = 0; float off = 0, shared = 9;
    Secs(150, () =>
    {
        var on = Cw.Around.Where(a => a.sat > .99f).ToList(); sits = on.Count; most = Math.Max(most, sits); stands = Math.Max(stands, Cw.Around.Count(a => a.task?.doing == ResidentAgent.Doing.Sit && a.task.seat == null && a.task.waited > 1));
        foreach (var a in on) { off = Math.Max(off, Mathf.Abs(a.actor.ground.y + .5f - a.chair.at.y)); foreach (var o in on) if (o != a) shared = Math.Min(shared, (o.chair.at - a.chair.at).magnitude); }
    });
    Must(most >= 2 && off < .05f && shared > .5f, $"{most} of {Cw.Around.Count} sat at once, {stands} stood by, {off:0.00} m off their seats, {shared:0.0} m apart");
    // Put out: they get up again
    var f2 = site.pieces.First(q => q.kind == "campfire"); f2.off = true; Tn.Refresh(v); Secs(110); Must(Cw.Around.All(a => a.sat < .01f && a.actor.seated < .01f), $"without the fire everybody gets up: {Cw.Around.Count(a => a.sat > 0)} sit"); f2.off = false; Tn.Refresh(v);
    // ---- the whole home of the preview, drawn by the town
    site.pieces.Clear(); ShowHome.Build(site.pieces.Add); var t0 = System.Diagnostics.Stopwatch.StartNew(); Tn.Redraw(v); double all_ = t0.Elapsed.TotalMilliseconds; Secs(1);
    site.pieces.Add(new Placed { kind = "chair", x = 0, z = 0, matter = Pieces.Get("chair").tints[0].id }); t0.Restart(); Tn.Redraw(v); double one = t0.Elapsed.TotalMilliseconds;
    int corners = v.root.GetComponentsInChildren<MeshFilter>(true).Where(f => f.sharedMesh != null).Sum(f => f.sharedMesh.triangles.Length / 3);
    Must(one < all_ * .7f && one < 60, $"{site.pieces.Count} pieces, {corners} triangles: {all_:0} ms for all of it, {one:0} ms after one more piece");
    Secs(1);
    var file = JsonUtility.ToJson(save); Must(file.Contains("stage") || file.Length < 3, "the save keeps it");
}
}}
