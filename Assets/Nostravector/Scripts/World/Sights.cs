using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;

namespace Nostravector
{
    public enum SightKind { City, Wonder, Camp }

    /// <summary>Presses the ground into shape along a line: level ground for a town, a river bed, a harbour or a hill.</summary>
    public struct Mould
    {
        public double3 a, b;
        /// <summary>Metres from the line that are fully shaped, and how many more until nothing is left of it.</summary>
        public float reach, fall;
        /// <summary>Metres above the sea.</summary>
        public float level;
        /// <summary>0 brings the ground to the level, 1 only digs, 2 only heaps up.</summary>
        public int way;
        /// <summary>How much of it is bare sand, 0 to 1.</summary>
        public float sand;
    }

    /// <summary>The moulds of one place, and how far from its middle anything of it can be felt.</summary>
    public struct MouldGroup
    {
        public double3 middle;
        public double reach;
        public int first, count;
    }

    /// <summary>A shape in metres east and north of the middle of a place.</summary>
    public struct Cut
    {
        public float x0, z0, x1, z1, reach, fall, level, sand;
        public int way;
    }

    /// <summary>A place on Earth with something built on it: a city, one of the wonders, or a camp in the wild.</summary>
    public class Sight
    {
        public string id, name, note, country;
        public SightKind kind;
        public double latitude, longitude;
        /// <summary>Metres of level ground around the middle, and how far it takes to run out into the country.</summary>
        public float flat, fall = 160f;
        /// <summary>Metres above the sea. NaN for as high as the land is there.</summary>
        public float level = float.NaN;
        public Cut[] cuts = Array.Empty<Cut>();
        /// <summary>Where its teleporter stands.</summary>
        public float padX, padZ = -8f;
        /// <summary>An open spot where travellers meet.</summary>
        public float meetX, meetZ;
        /// <summary>Its sides follow the land instead of lying on level ground.</summary>
        public bool wild;
        /// <summary>Metres around the middle in which nothing grows or lies. 0 for a share of the level ground.</summary>
        public float cleared;
        public Action<Mason> build;
        public double3 Direction => Terra.Direction(latitude, longitude);

        /// <summary>The spot so many metres east and north of the middle.</summary>
        public (double latitude, double longitude) Place(float x, float z)
        {
            var d = Direction;
            var north = Planet.North(d);
            return Terra.Place(math.normalize(d * Terra.Radius + math.cross(d, north) * x + north * z));
        }
    }

    /// <summary>
    /// All of those places. The cities, the wonders and what is said about them come from the browser game; New Los Angeles and Harbin
    /// are built here for the first time. What they look like is in Cities.cs, Marvels.cs, Camps.cs and AdNostra.cs.
    /// </summary>
    public static class Sights
    {
        static Cut Dig(float x0, float z0, float x1, float z1, float reach, float level = -5f, float fall = 5f) => new Cut { x0 = x0, z0 = z0, x1 = x1, z1 = z1, reach = reach, fall = fall, level = level, way = 1 };
        static Cut Heap(float x0, float z0, float x1, float z1, float reach, float level, float fall) => new Cut { x0 = x0, z0 = z0, x1 = x1, z1 = z1, reach = reach, fall = fall, level = level, way = 2 };

        /// <summary>A river through these bends.</summary>
        static Cut[] River(float reach, params float[] bends)
        {
            var cuts = new Cut[bends.Length / 2 - 1];
            for (int i = 0; i < cuts.Length; i++) cuts[i] = Dig(bends[i * 2], bends[i * 2 + 1], bends[i * 2 + 2], bends[i * 2 + 3], reach);
            return cuts;
        }

        static Cut[] And(Cut[] some, params Cut[] more)
        {
            var all = new List<Cut>(some);
            all.AddRange(more);
            return all.ToArray();
        }

        public static readonly float[] Thames = { -360, -95, -190, -110, -70, -88, 40, -66, 140, -80, 360, -70 };
        public static readonly float[] Seine = { -360, -10, -200, -34, -90, -42, 20, -46, 120, -62, 360, -110 };
        public static readonly float[] Sumida = { 175, 360, 160, 120, 178, 0, 160, -120, 165, -260 };

        public static readonly Sight[] All =
        {
            new Sight
            {
                id = "london", name = "New London", kind = SightKind.City, country = "Europe \u00b7 Great Britain", latitude = 51.507, longitude = -0.128, flat = 215f, level = 3.4f, cuts = River(17f, Thames), padX = 14f, padZ = -14f, meetX = 6f, meetZ = -6f,
                note = "The seat of the Commons, by the Thames.", build = Cities.London
            },
            new Sight
            {
                id = "paris", name = "New Paris", kind = SightKind.City, country = "Europe \u00b7 France", latitude = 48.857, longitude = 2.352, flat = 215f, level = 3.4f, cuts = And(River(14f, Seine), Heap(60, 150, 60, 150, 17f, 21f, 42f)), padX = 14f, padZ = -14f, meetX = 4f, meetZ = -8f,
                note = "Eiffel\u2019s tower was forged again after the war. Its beacon still guides the airships up the Seine.", build = Cities.Paris
            },
            new Sight
            {
                id = "kingston", name = "New Kingston", kind = SightKind.City, country = "North America \u00b7 Jamaica", latitude = 17.971, longitude = -76.793, flat = 205f, level = 3.4f, padX = 14f, padZ = -14f, meetX = 12f, meetZ = -2f,
                cuts = new[] { Dig(-420, -260, 420, -260, 92f, -7f, 9f), Heap(60, 400, 190, 430, 24f, 96f, 190f), Heap(-150, 430, -60, 470, 20f, 70f, 170f) },
                note = "The harbour in front, the Blue Mountains behind.", build = Cities.Kingston
            },
            new Sight
            {
                id = "beijing", name = "New Beijing", kind = SightKind.City, country = "Asia \u00b7 China", latitude = 39.904, longitude = 116.407, flat = 215f, cuts = new[] { new Cut { x0 = 0, z0 = 238, x1 = 0, z1 = 238, reach = 8f, fall = 30f, level = 18f, way = 3 } }, padX = 16f, padZ = -16f, meetX = 16f, meetZ = -4f,
                note = "The old axis from the square through the Forbidden City to the hill behind it.", build = Cities.Beijing
            },
            new Sight
            {
                id = "harbin", name = "Harbin", kind = SightKind.City, country = "Asia \u00b7 China", latitude = 45.76, longitude = 126.65, flat = 205f, padX = 14f, padZ = -14f, meetX = 6f, meetZ = -6f,
                note = "Neon and old Russian facades. The last battle of the Third World War was fought in front of Saint Sophia.", build = Cities.Harbin
            },
            new Sight
            {
                id = "newyork", name = "New York", kind = SightKind.City, country = "North America \u00b7 the United States", latitude = 40.713, longitude = -74.006, flat = 225f, level = 3.4f, padX = 12f, padZ = -14f, meetX = 4f, meetZ = -22f,
                cuts = new[] { Dig(-190, 420, -190, -230, 26f), Dig(170, 420, 170, -230, 20f), Dig(-190, -262, 170, -262, 66f, -7f, 7f), Dig(-60, -330, -60, -700, 90f, -8f, 20f), new Cut { x0 = -70, z0 = -262, x1 = -70, z1 = -262, reach = 21f, fall = 5f, level = 2.6f, way = 2 } },
                note = "Manhattan between its two rivers, and Liberty in the harbour.", build = Cities.NewYork
            },
            new Sight
            {
                id = "losangeles", name = "New Los Angeles", kind = SightKind.City, country = "North America \u00b7 the United States", latitude = 34.00, longitude = -118.45, flat = 215f, level = 4.2f, padX = 14f, padZ = -14f, meetX = 8f, meetZ = -4f,
                cuts = new[] { Dig(-330, -420, -330, 260, 108f, -7f, 26f), Dig(-520, -300, -520, 100, 190f, -9f, 40f), Heap(40, 330, 150, 340, 18f, 74f, 96f) },
                note = "Palms, sunshine and a sign on the hill.", build = Cities.LosAngeles
            },
            new Sight
            {
                id = "tokyo", name = "New Tokyo", kind = SightKind.City, country = "Asia \u00b7 Japan", latitude = 35.68, longitude = 139.69, flat = 215f, level = 3.4f, padX = 17f, padZ = -17f, meetX = 9f, meetZ = -25f,
                cuts = And(River(13f, Sumida), Dig(-200, -285, 360, -285, 70f, -7f, 9f), Dig(80, -420, 160, -900, 110f, -9f, 30f)),
                note = "The bay to the south, the Sumida on the east, neon to the west.", build = Cities.Tokyo
            },

            new Sight { id = "colosseum", name = "The Colosseum", kind = SightKind.Wonder, country = "Europe \u00b7 Rome, Italy", latitude = 41.890, longitude = 12.492, flat = 95f, fall = 110f, padX = 6f, padZ = -9f, meetX = -4f, meetZ = -3f, note = "Fifty thousand Romans watched the games here.", build = Marvels.Colosseum },
            new Sight { id = "taj", name = "The Taj Mahal", kind = SightKind.Wonder, country = "Asia \u00b7 Agra, India", latitude = 27.175, longitude = 78.042, flat = 130f, fall = 110f, padX = 24f, padZ = -58f, meetX = 16f, meetZ = -66f, note = "White marble for Mumtaz Mahal, finished in 1653.", build = Marvels.Taj },
            new Sight { id = "petra", name = "Petra", kind = SightKind.Wonder, country = "Asia \u00b7 Jordan", latitude = 30.329, longitude = 35.444, flat = 84f, fall = 120f, padX = 17f, padZ = -14f, meetX = 9f, meetZ = -6f, note = "Carved out of the rose-red cliff by the Nabataeans two thousand years ago.", build = Marvels.Petra },
            new Sight
            {
                id = "rio", name = "Christ the Redeemer", kind = SightKind.Wonder, country = "South America \u00b7 Rio de Janeiro, Brazil", latitude = -22.952, longitude = -43.225, flat = 27f, fall = 250f, level = 118f, padX = -9f, padZ = 11f, meetX = -1f, meetZ = 1f, wild = true,
                note = "Arms open over Rio from the top of Corcovado since 1931.", build = Marvels.Redeemer
            },
            new Sight
            {
                id = "machupicchu", name = "Machu Picchu", kind = SightKind.Wonder, country = "South America \u00b7 Peru", latitude = -13.163, longitude = -72.545, flat = 62f, fall = 90f, padX = 10f, padZ = -34f, meetX = 2f, meetZ = -42f, wild = true,
                cuts = new[] { new Cut { x0 = -8, z0 = 190, x1 = -8, z1 = 190, reach = 7f, fall = 92f, level = 96f, way = 3 }, new Cut { x0 = 60, z0 = 176, x1 = 60, z1 = 176, reach = 5f, fall = 60f, level = 44f, way = 3 } },
                note = "The Inca citadel on its mountain saddle. The Spanish never found it.", build = Marvels.MachuPicchu
            },
            new Sight { id = "chichen", name = "Chich\u00e9n Itz\u00e1", kind = SightKind.Wonder, country = "North America \u00b7 Yucat\u00e1n, Mexico", latitude = 20.683, longitude = -88.569, flat = 105f, fall = 110f, padX = 0f, padZ = -26f, meetX = -8f, meetZ = -34f, note = "365 steps. Twice a year a serpent of shadow slides down them.", build = Marvels.Chichen },
            new Sight { id = "greatwall", name = "The Great Wall", kind = SightKind.Wonder, country = "Asia \u00b7 China", latitude = 40.60, longitude = 116.0, flat = 9f, fall = 26f, padX = 8f, padZ = -9f, meetX = 0f, meetZ = -17f, wild = true, note = "Twenty thousand kilometres, from the desert to the sea.", build = Marvels.GreatWall },
            new Sight { id = "giza", name = "The Pyramids of Giza", kind = SightKind.Wonder, country = "Africa \u00b7 Egypt", latitude = 29.98, longitude = 31.13, flat = 170f, fall = 120f, padX = 14f, padZ = -14f, meetX = 6f, meetZ = -22f, note = "The only one of the seven ancient wonders that still stands.", build = Marvels.Giza },

            new Sight { id = "everest", name = "Everest Base Camp", kind = SightKind.Camp, country = "Asia \u00b7 the Himalayas", latitude = 28.36, longitude = 86.2, flat = 16f, fall = 40f, padX = 7f, padZ = -8f, meetX = -3f, meetZ = -24f, note = "Prayer flags, and the roof of the world above.", build = Camps.Everest },
            new Sight { id = "rockies", name = "Timberline Lodge", kind = SightKind.Camp, country = "North America \u00b7 the Rocky Mountains", latitude = 51.0, longitude = -116.0, flat = 20f, fall = 40f, padX = 8f, padZ = -9f, meetX = 0f, meetZ = -17f, note = "The last fire before the passes.", build = Camps.Rockies },
            new Sight { id = "oasis", name = "The Oasis", kind = SightKind.Camp, country = "Africa \u00b7 the Sahara", latitude = 27.0, longitude = 13.0, flat = 26f, fall = 50f, padX = 11f, padZ = -11f, meetX = 19f, meetZ = -19f, note = "The only water for four days\u2019 walk.", build = Camps.Sahara },
            new Sight { id = "gers", name = "The Ger Camp", kind = SightKind.Camp, country = "Asia \u00b7 the Gobi", latitude = 43.2, longitude = 104.6, flat = 26f, fall = 50f, padX = 11f, padZ = -11f, meetX = 19f, meetZ = -19f, note = "Felt tents, tea with salt, and dinosaurs under the sand.", build = Camps.Gobi },

            // The town of Chapter II. It stands last in this list so that every place before it keeps its number, and with it its houses.
            new Sight
            {
                id = AdNostra.Id, name = "Ad-Nostra", kind = SightKind.City, country = "Africa \u00b7 Cape Town, South Africa", latitude = -33.92, longitude = 18.317, flat = 126f, fall = 74f, level = 2.2f, padX = 3f, padZ = 8.5f, meetX = 3f, meetZ = 1f, wild = true, cleared = 122f,
                note = "The harbour town at the Cape. One street from the gate to the quay, and the ferry to the ice.", build = AdNostra.Build,
                cuts = new[]
                {
                    // The road east as far as it is level, the water in front of the quay, and a deep way out for the ferry.
                    new Cut { x0 = 90f, z0 = 0f, x1 = 176f, z1 = 0f, reach = 24f, fall = 34f, level = 2.2f },
                    // Across the road from Orion's house there is room to fight him (Ferry/Vengeful.cs).
                    new Cut { x0 = 112f, z0 = 18f, x1 = 172f, z1 = 18f, reach = 28f, fall = 34f, level = 2.2f },
                    Dig(-141f, -150f, -141f, 150f, 56f, -6f, 6f), Dig(-190f, 6f, -900f, 40f, 46f, -9f, 30f)
                }
            }
        };

        /// <summary>Where the way out of Antarctica begins, and Nico's farm. Nobody lives there, so residents and strangers do not travel to them. See Harbours.cs and Farmhouse.cs.</summary>
        public static readonly Sight[] Story =
        {
            new Sight
            {
                id = "ferry", name = "Ross Sea Ferry", kind = SightKind.Camp, country = "Antarctica \u00b7 the Ross Sea", latitude = -77.50571, longitude = 166.15415, flat = 34f, fall = 46f, level = 2.2f, padX = 22f, padZ = -24f, note = "The only ship that leaves this continent.", build = Harbours.Terminal,
                // The shore as far as the second berth, the bay in front of it, and a lead through the pack ice.
                cuts = new[]
                {
                    new Cut { x0 = 8f, z0 = -10f, x1 = 8f, z1 = 126f, reach = 12f, fall = 18f, level = 2.2f },
                    Dig(-57f, -32f, -57f, 176f, 47f, -6f, 6f), Dig(-60f, 90f, -330f, 110f, 40f, -6f, 9f), Dig(-330f, 110f, -640f, 1500f, 44f, -6f, 9f)
                }
            },
            new Sight
            {
                // East of Ad-Nostra, inland: ten minutes on foot for them, one for a wanderer in a hurry.
                id = "farm", name = "The Farmhouse", kind = SightKind.Camp, country = "Africa \u00b7 the Cape, South Africa", latitude = -33.9416, longitude = 18.4948, flat = 26f, fall = 34f, padX = -18f, padZ = 5.5f, note = "East of town, past the dry riverbed. There is a lamp in the back room.", build = Farmhouse.Build,
                cuts = Dry(3.5f, 8f, Farmhouse.Bed, 27f, 25.5f, 23.5f, 21f, 18f, 13f, 7f, 2.5f, 0.6f)
            },
            // In the green west of the middle of New London, which Cities.London keeps free for it: 158 m west and 74 m north.
            new Sight
            {
                id = Churchyard.Id, name = "The Churchyard", kind = SightKind.Camp, country = "Europe \u00b7 New London", latitude = 51.53364, longitude = -0.21939, flat = 32f, fall = 34f, level = 3.4f, cleared = 30f, padX = -9.5f, padZ = -21f, note = "A quiet place in New London, with a church older than the city.", build = Churchyard.Build
            }
        };

        /// <summary>A riverbed without a river, so many metres above the sea along each stretch.</summary>
        static Cut[] Dry(float reach, float fall, UnityEngine.Vector2[] bends, params float[] levels)
        {
            var cuts = new Cut[levels.Length];
            for (int i = 0; i < cuts.Length; i++) cuts[i] = new Cut { x0 = bends[i].x, z0 = bends[i].y, x1 = bends[i + 1].x, z1 = bends[i + 1].y, reach = reach, fall = fall, level = levels[i], way = 1, sand = 0.85f };
            return cuts;
        }

        /// <summary>Whether the ground so many metres from the middle belongs to the place, so nothing grows or lies there.</summary>
        public static bool Covers(Sight s, double metres) => metres < (s.cleared > 0f ? s.cleared : s.flat * (s.wild || s.kind == SightKind.Camp ? 0.7f : 0.97f));

        public static bool Covers(double3 d)
        {
            for (int i = 0; i < All.Length + Story.Length; i++) if ((i < All.Length ? All[i] : Story[i - All.Length]) is Sight s && math.dot(d, s.Direction) > 0.999996 && Covers(s, Planet.Between(d, s.Direction))) return true;
            return false;
        }

        public static Sight Get(string id) => Array.Find(All, s => s.id == id) ?? Array.Find(Story, s => s.id == id);

        /// <summary>Works out the shape of the ground around all of them. Needs to know how high the land is by itself.</summary>
        public static (Mould[] moulds, MouldGroup[] groups) Moulds(Func<double3, float> natural)
        {
            var moulds = new List<Mould>();
            var groups = new List<MouldGroup>();
            foreach (var s in All.Concat(Story))
            {
                if (float.IsNaN(s.level)) s.level = Mean(natural, s);
                var d = s.Direction;
                var north = Planet.North(d);
                var east = math.cross(d, north);
                double3 At(float x, float z) => math.normalize(d * Terra.Radius + east * x + north * z);
                var g = new MouldGroup { middle = d, first = moulds.Count, reach = s.flat + s.fall };
                moulds.Add(new Mould { a = d, b = d, reach = s.flat, fall = s.fall, level = s.level });
                foreach (var c in s.cuts)
                {
                    // 3 is a hill measured from the level of the place itself.
                    moulds.Add(new Mould { a = At(c.x0, c.z0), b = At(c.x1, c.z1), reach = c.reach, fall = c.fall, level = c.way == 3 ? s.level + c.level : c.level, way = c.way == 3 ? 2 : c.way, sand = c.sand });
                    g.reach = math.max(g.reach, math.max(math.length(new double2(c.x0, c.z0)), math.length(new double2(c.x1, c.z1))) + c.reach + c.fall);
                }
                g.count = moulds.Count - g.first;
                groups.Add(g);
            }
            return (moulds.ToArray(), groups.ToArray());
        }

        /// <summary>The mean of the middle and a ring around it, so a place does not end up in a pit or on a spike.</summary>
        static float Mean(Func<double3, float> natural, Sight s)
        {
            var d = s.Direction;
            var north = Planet.North(d);
            var east = math.cross(d, north);
            float sum = natural(d) * 2f;
            for (int i = 0; i < 8; i++)
            {
                double a = i * math.PI_DBL / 4.0, r = s.flat * 0.6;
                sum += natural(math.normalize(d * Terra.Radius + east * (math.sin(a) * r) + north * (math.cos(a) * r)));
            }
            return math.max(sum / 10f, 3.4f);
        }
    }
}
