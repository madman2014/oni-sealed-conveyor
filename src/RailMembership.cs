using System.Collections.Generic;
namespace SealedConveyor {
 internal interface IRailLookup { bool Owns(int cell);bool IsSealed(int cell); }
 internal static class RailMembership {
  // Render position can lag the simulation packet by a cell. The logical packet
  // identity, not the visual position, decides. Fallback handles larger lag.
  internal static bool IsSealedCargo<T>(ref T lookup,int pos,int width,int count,IEnumerable<int> sealedCells) where T:struct,IRailLookup {
   if(width<=0||count<=0)return false;
   if(pos>=0&&pos<count){
    if(lookup.Owns(pos))return lookup.IsSealed(pos);
    int x=pos%width,y=pos/width;
    for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
     if(dx==0&&dy==0)continue;
     int nx=x+dx,ny=y+dy;if(nx<0||nx>=width||ny<0)continue;
     int c=ny*width+nx;if(c>=count)continue;
     if(lookup.Owns(c))return lookup.IsSealed(c);
    }
   }
   foreach(int c in sealedCells)if(c>=0&&c<count&&lookup.IsSealed(c)&&lookup.Owns(c))return true;
   return false;
  }
 }
}
