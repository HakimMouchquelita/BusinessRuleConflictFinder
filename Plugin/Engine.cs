using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace Brcf {
public class Rule {
 public string Id, Name, Table, Client, Xaml, Scope;
 public string Label => Name+" ["+Id+"]";
}
public class Hit {
 public Rule Rule;
 public string Field, Kind, Value, Condition;
}
public class Row {
 public string Diagnostic {get;set;}
 public string Table {get;set;}
 public string Champ {get;set;}
 public string Action {get;set;}
 public string RegleA {get;set;}
 public string RegleB {get;set;}
 public string Detail {get;set;}
 public string Conseil {get;set;}
}
public static class Engine {
 static readonly Regex Call=new Regex(@"get(?:Control|Attribute)\s*\(\s*['""](\w+)['""]\s*\)\s*\.\s*(setVisible|setDisabled|setRequiredLevel|setValue)\s*\(\s*('.*?'|"".*?""|true|false|null|-?\d+(?:\.\d+)?)\s*\)",RegexOptions.IgnoreCase,TimeSpan.FromSeconds(1));
 static string Attr(XElement x,params string[] keys) => x.Attributes().FirstOrDefault(a=>keys.Contains(a.Name.LocalName,StringComparer.OrdinalIgnoreCase))?.Value;
 // Only simple predicates on a single identifier can prove mutual exclusion.
 static bool Exclusive(string left,string right){
  const string pattern=@"^(!?)\s*([A-Za-z_]\w*)\s*(?:(===|!==|>=|<=|>|<)\s*(-?\d{1,15}))?$";
  var a=Regex.Match(left,pattern);var b=Regex.Match(right,pattern);
  if(!a.Success||!b.Success||a.Groups[2].Value!=b.Groups[2].Value)return false;
  string x=a.Groups[3].Value,y=b.Groups[3].Value;
  if(x==""||y=="")return x==y&&a.Groups[1].Value!=b.Groups[1].Value;
  if(a.Groups[1].Success&&a.Groups[1].Length+b.Groups[1].Length>0)return false;
  long m=long.Parse(a.Groups[4].Value),n=long.Parse(b.Groups[4].Value);
  if(x=="!==")return y=="==="&&m==n;
  if(y=="!==")return x=="==="&&m==n;
  if(x=="==="&&y=="===")return m!=n;
  if(x.StartsWith("<")||y.StartsWith(">")){var tmp=x;x=y;y=tmp;var v=m;m=n;n=v;}
  if(x.StartsWith("<")||y.StartsWith(">"))return false;
  return m>n||m==n&&(x==">"||y=="<");
 }
 static void Read(Rule r,List<Hit> hits){
  var js=(r.Client??"").Replace("\\\"","\"");
  foreach(Match m in Call.Matches(js)){
   var prefix=js.Substring(Math.Max(0,m.Index-350),Math.Min(350,m.Index));
   var guards=Regex.Matches(prefix,@"\bif\s*\(([^{};]+)\)\s*\{[^{}]*$");
   hits.Add(new Hit{Rule=r,Field=m.Groups[1].Value.ToLowerInvariant(),Kind=m.Groups[2].Value.ToLowerInvariant(),Value=m.Groups[3].Value.Trim('"','\''),Condition=guards.Count==0?"?":guards[0].Groups[1].Value.Trim()});
  }
  if(string.IsNullOrWhiteSpace(r.Xaml))return;
  XDocument doc;
  using(var reader=System.Xml.XmlReader.Create(new System.IO.StringReader(r.Xaml),new System.Xml.XmlReaderSettings{DtdProcessing=System.Xml.DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=8000000}))doc=XDocument.Load(reader);
  foreach(var x in doc.Descendants()){
   string k=x.Name.LocalName.ToLowerInvariant(), f=Attr(x,"Attribute","AttributeName","ControlName","ControlId","FieldName","DataFieldName");
   if(f==null || !Regex.IsMatch(f,@"^\w+$"))continue;
   string v=Attr(x,"Value","IsVisible","Visible","Disabled","RequiredLevel","IsDisabled","IsRequired");
   switch(k){
    case "setvisibility":case "setcontrolvisibility":case "setvisible": k="setvisible";break;
    case "setfieldrequiredlevel":case "setrequiredlevel": k="setrequiredlevel";break;
    case "setdisabled":case "setcontroldisabled": k="setdisabled";break;
    case "setattributevalue":case "setfieldvalue":case "setvalue": k="setvalue";break;
    default:continue;
   }
   if(string.IsNullOrEmpty(v)||v.StartsWith("["))continue;
   if(k!="setvalue")v=v.ToLowerInvariant();
   if(hits.Any(h=>h.Field==f.ToLowerInvariant()&&h.Kind==k&&h.Value==v))continue;
   var branch=x.Ancestors().FirstOrDefault(a=>a.Name.LocalName=="If");
   var guard=branch==null?null:Attr(branch,"Condition");
   hits.Add(new Hit{Rule=r,Field=f.ToLowerInvariant(),Kind=k,Value=v,Condition=guard==null?"?":guard+" / "+x.Ancestors().First(a=>a.Parent==branch).Name.LocalName});
  }
 }
 public static List<Row> Scan(IEnumerable<Rule> rules){
  var rows=new List<Row>(); var all=new List<Hit>();
  foreach(var r in rules){
   var hits=new List<Hit>(); string error="";
   try{Read(r,hits);}catch(Exception e) when(e is System.Xml.XmlException || e is RegexMatchTimeoutException){error=e.Message;}
   all.AddRange(hits.GroupBy(h=>new{h.Field,h.Kind,h.Value,h.Condition}).Select(g=>g.First()));
   if(hits.Count==0||error!="")rows.Add(new Row{Diagnostic="Couverture limitée",Table=r.Table,RegleA=r.Label,Detail=error==""?"Aucune action reconnue":error,Conseil="Vérifier la définition dans Power Apps."});
  }
  foreach(var group in all.GroupBy(h=>new{h.Rule.Table,h.Field,h.Kind})){
   var a=group.ToArray();
   for(int i=0;i<a.Length;i++)for(int j=i+1;j<a.Length;j++){
    var x=a[i];var y=a[j];if(x.Rule.Id==y.Rule.Id)continue;
    bool exclusive=Exclusive(x.Condition,y.Condition);
    bool same=x.Value==y.Value;
    rows.Add(new Row{Diagnostic=exclusive?"Conditions exclusives":same?"Redondance possible":"Conflit potentiel",Table=x.Rule.Table,Champ=x.Field,Action=x.Kind,RegleA=x.Rule.Label,RegleB=y.Rule.Label,
    Detail=Describe(x)+" | "+Describe(y)+(exclusive?" • conditions exclusives":x.Condition!="?"&&x.Condition==y.Condition?" • même condition apparente":" • chevauchement à vérifier"),
    Conseil=exclusive?"Prédicats incompatibles si la valeur reste stable. Vérifier les scripts.":same?"Vérifier si les deux règles sont nécessaires.":"Comparer les formulaires et tester les deux branches avant de modifier les conditions."});
   }
  }
  foreach(var h in all)rows.Add(new Row{Diagnostic="Action reconnue",Table=h.Rule.Table,Champ=h.Field,Action=h.Kind,RegleA=h.Rule.Label,Detail=Describe(h)});
  return rows;
 }
 static string Describe(Hit h)=>h.Value+" • condition "+h.Condition+" • "+h.Rule.Scope;
 public static Rule[] Demo()=>new[]{"true","false","true"}.Select((v,i)=>new Rule{Id=i.ToString(),Name="Démo "+(i+1),Table="opportunity",Scope="Tous les formulaires",Client="if (vip) { formContext.getControl('budgetamount').setVisible("+v+"); }"}).ToArray();
}
}
