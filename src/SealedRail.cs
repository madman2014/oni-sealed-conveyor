using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using TUNING;

namespace SealedConveyor {
 public sealed class Mod : KMod.UserMod2 {
  public override void OnLoad(Harmony harmony) {
   base.OnLoad(harmony);
   Debug.Log("[SealedConveyor] v0.1.1 loaded; native rail flow and heat exchange retained.");
  }
 }
 public sealed class SealedRailConfig : SolidConduitConfig {
  public new const string ID="XDRI_SealedSolidConduit";
  public override BuildingDef CreateBuildingDef() {
   // Native SolidConduit parameters plus the original rubber/plastic wire coating recipe (10 kg).
   var def=BuildingTemplates.CreateBuildingDef(ID,1,1,"utilities_conveyor_kanim",10,3f,new float[]{BUILDINGS.CONSTRUCTION_MASS_KG.TIER2[0],BUILDINGS.CONSTRUCTION_MASS_KG.TIER_SMALL[0]},new string[]{MATERIALS.RAW_METALS[0],"Rubber&Plastic"},1600f,BuildLocationRule.Anywhere,BUILDINGS.DECOR.NONE,NOISE_POLLUTION.NONE,0.2f);
   def.Floodable=false;def.Overheatable=false;def.Entombable=false;
   def.ViewMode=OverlayModes.SolidConveyor.ID;
   def.ObjectLayer=ObjectLayer.SolidConduit;def.TileLayer=ObjectLayer.SolidConduitTile;def.ReplacementLayer=ObjectLayer.ReplacementSolidConduit;
   def.AudioCategory="Metal";def.AudioSize="small";def.BaseTimeUntilRepair=0f;
   def.UtilityInputOffset=new CellOffset(0,0);def.UtilityOutputOffset=new CellOffset(0,0);
   def.SceneLayer=Grid.SceneLayer.SolidConduits;def.isKAnimTile=true;def.isUtility=true;def.DragBuild=true;
   GeneratedBuildings.RegisterWithOverlay(OverlayScreen.SolidConveyorIDs,ID);
   return def;
  }
  public override void DoPostConfigureComplete(GameObject go) {
   base.DoPostConfigureComplete(go);
   go.AddOrGet<SealedRailMarker>();
   Tint(go);
  }
  public override void DoPostConfigurePreview(BuildingDef def,GameObject go) {base.DoPostConfigurePreview(def,go);Tint(go);}
  public override void DoPostConfigureUnderConstruction(GameObject go) {base.DoPostConfigureUnderConstruction(go);Tint(go);}
  static void Tint(GameObject go) {
   var anim=go.GetComponent<KBatchedAnimController>();
   if(anim!=null)anim.TintColour=new Color32(116,215,238,255);
  }
 }
 [HarmonyPatch(typeof(GeneratedBuildings),"LoadGeneratedBuildings")]
 internal static class PlanPatch {
  static void Prefix() {
   bool zh=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="zh";
   try{var loc=Localization.GetLocale();if(loc!=null)zh=loc.Code.StartsWith("zh",StringComparison.OrdinalIgnoreCase);}catch{}
   string key="STRINGS.BUILDINGS.PREFABS."+SealedRailConfig.ID.ToUpperInvariant();
   Strings.Add(key+".NAME",zh?"密封运输轨道":"Sealed Conveyor Rail");
   Strings.Add(key+".DESC",zh?"阻止轨道内货物挥发，保留普通运输轨道的热交换。":"Prevents off-gassing from cargo inside the rail without changing normal heat exchange.");
   Strings.Add(key+".EFFECT",zh?"运输固体物资。仅抑制本轨道内实际货包的挥发，离开后恢复原版行为。可与普通运输轨道连接。":"Transports solid material. Suppresses sublimation only while a packet occupies this rail. Connects to normal rails.");
   ModUtil.AddBuildingToPlanScreen("Conveyance",SealedRailConfig.ID);
  }
 }
 [HarmonyPatch(typeof(Db),"Initialize")]
 internal static class TechPatch {
  static void Postfix(){var tech=Db.Get().Techs.Get("SolidTransport");if(tech!=null&&!tech.unlockedItemIDs.Contains(SealedRailConfig.ID))tech.AddUnlockedItemIDs(new[]{SealedRailConfig.ID});}
 }
 public sealed class SealedRailMarker:KMonoBehaviour {
  int cell=-1;
  internal static readonly Dictionary<int,SealedRailMarker> Rails=new Dictionary<int,SealedRailMarker>();
  protected override void OnSpawn(){
   base.OnSpawn();cell=Grid.PosToCell(this);
   if(Grid.IsValidCell(cell))Rails[cell]=this;
   var anim=GetComponent<KBatchedAnimController>();if(anim!=null)anim.TintColour=new Color32(116,215,238,255);
  }
  protected override void OnCleanUp(){
   SealedRailMarker owner;
   if(Rails.TryGetValue(cell,out owner)&&ReferenceEquals(owner,this))Rails.Remove(cell);
   base.OnCleanUp();
  }
  internal static bool IsSealed(SolidConduitFlow flow,int c){
   SealedRailMarker m;
   if(!Rails.TryGetValue(c,out m)||m==null||!Grid.IsValidCell(c))return false;
   if(!flow.HasConduit(c))return false;var conduit=flow.GetConduit(c);return conduit.idx>=0&&flow.GetSOAInfo().GetConduitGO(conduit.idx)==m.gameObject;
  }
 }
 internal struct NativeLookup : IRailLookup {
  internal SolidConduitFlow flow;
  internal Pickupable item;
  public bool Owns(int cell){
   if(!Grid.IsValidCell(cell)||!flow.HasConduit(cell))return false;
   var contents=flow.GetContents(cell);
   if(!contents.pickupableHandle.IsValid())return false;
   return ReferenceEquals(flow.GetPickupable(contents.pickupableHandle),item);
  }
  public bool IsSealed(int cell){return SealedRailMarker.IsSealed(flow,cell);}
 }
 [HarmonyPatch(typeof(Sublimates),"Sim200ms")]
 internal static class SublimationPatch {
  static int prevented,errors;
  static long lastReport;
  static bool Prefix(Sublimates __instance) {
   if(SealedRailMarker.Rails.Count==0)return true;
   try {
    var item=__instance.GetComponent<Pickupable>();
    // The native rail sets Stored with no actual Storage via OnStore(BoxedBools.True).
    // Ground debris and real Storage are outside the feature, even under a sealed rail.
    if(item==null||item.storage!=null||item.KPrefabID==null||!item.KPrefabID.HasTag(GameTags.Stored))return true;
    var game=Game.Instance;if(game==null||game.solidConduitFlow==null)return true;
    var lookup=new NativeLookup{flow=game.solidConduitFlow,item=item};
    if(!RailMembership.IsSealedCargo(ref lookup,Grid.PosToCell(__instance),Grid.WidthInCells,Grid.CellCount,SealedRailMarker.Rails.Keys))return true;
    prevented++;
    long now=System.DateTime.UtcNow.Ticks;
    if(now-lastReport>=System.TimeSpan.TicksPerSecond*30){
     lastReport=now;Debug.Log("[SealedConveyor] protected_ticks="+prevented+" sealed_cells="+SealedRailMarker.Rails.Count+" errors="+errors);
    }
    // No tags, mass, temperature, storage or conduit contents modified.
    return false;
   }catch(Exception e){errors++;if(errors<=3)Debug.LogWarning("[SealedConveyor] membership check failed; native behavior retained: "+e);return true;}
  }
 }
}
