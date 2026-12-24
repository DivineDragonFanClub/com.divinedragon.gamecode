using System.Runtime.CompilerServices;

#if UNITY_EDITOR || !UNITY_SWITCH
// The viewers package (com.divinedragon.viewers) drives game classes that the game keeps internal (FieldLoader...).
[assembly: InternalsVisibleTo("DivineDragon.Viewers")]
[assembly: InternalsVisibleTo("DivineDragon.Viewers.Editor")]
#endif
