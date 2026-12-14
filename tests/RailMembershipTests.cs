using System;
using System.Collections.Generic;
using SealedConveyor;
class RailMembershipTests {
 struct Mock:IRailLookup{
  public int owner;public HashSet<int> sealedCells;
  public bool Owns(int c){return c==owner;}
  public bool IsSealed(int c){return sealedCells.Contains(c);}
 }
 static int n;
 static void Check(bool expected,int owner,int pos,int width,int count,int[] seals,string name){
  var m=new Mock{owner=owner,sealedCells=new HashSet<int>(seals)};
  bool got=RailMembership.IsSealedCargo(ref m,pos,width,count,seals);
  if(got!=expected)throw new Exception(name);
  Console.WriteLine("PASS "+name);n++;
 }
 static void Main(){
  Check(true,11,11,10,100,new[]{11},"sealed packet");
  Check(false,11,11,10,100,new[]{12},"ordinary rail");
  Check(false,-1,11,10,100,new[]{11},"ground debris in same cell");
  Check(false,-1,11,10,100,new[]{11,12},"not a rail packet");
  Check(true,12,11,10,100,new[]{12},"logical packet entered sealed before render");
  Check(false,12,11,10,100,new[]{11},"logical packet exited sealed before render");
  Check(true,22,11,10,100,new[]{22},"diagonal render lag");
  Check(true,73,11,10,100,new[]{73},"long render lag fallback");
  Check(true,73,-1,10,100,new[]{73},"invalid rendered cell fallback");
  Check(false,73,11,10,100,new[]{11,12},"distant ordinary packet");
  Check(false,11,11,10,100,new int[0],"rail removed");
  Check(false,10,9,10,100,new[]{9},"no wrapped neighbor");
  Check(false,99,99,10,100,new[]{100,-1},"invalid seal cells");
  Check(false,11,11,0,100,new[]{11},"invalid grid");
  Console.WriteLine("PASS TOTAL "+n);
 }
}
