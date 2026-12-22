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
 public string Change {get;set;}
 public Row Copy(string state){var r=(Row)MemberwiseClone();r.Change=state;return r;}
 public string Priority {get;set;}
 public string Scenario {get;set;}
 public string Diagnostic {get;set;}
 public string Table {get;set;}
 public string Field {get;set;}
 public string Action {get;set;}
 public string RuleA {get;set;}
 public string RuleB {get;set;}
 public string Detail {get;set;}
 public string Guidance {get;set;}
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
 // Check the two thresholds, each outer interval, and the interval in between.
 static string Example(string left,string right){
  const string pattern=@"^(!?)([A-Za-z_]\w*)\s*(===|!==|>=|<=|>|<)\s*(-?\d{1,15})$";
  var a=Regex.Match(left,pattern);var b=Regex.Match(right,pattern);
  if(!a.Success||!b.Success||a.Groups[1].Length+b.Groups[1].Length>0||a.Groups[2].Value!=b.Groups[2].Value)return "";
  decimal x=decimal.Parse(a.Groups[4].Value),y=decimal.Parse(b.Groups[4].Value);
  foreach(var v in new[]{x,y,x+1,x-1,y+1,y-1,(x+y)/2})
   if(Matches(a.Groups[3].Value,x,v)&&Matches(b.Groups[3].Value,y,v))
    return a.Groups[2].Value+" = "+v.ToString(System.Globalization.CultureInfo.InvariantCulture);
  return "";
 }
 static bool Matches(string op,decimal limit,decimal v){
  switch(op){case "===":return v==limit;case "!==":return v!=limit;case ">":return v>limit;
   case "<":return v<limit;case ">=":return v>=limit;default:return v<=limit;}
 }
 static string Guard(string prefix){
  var m=Regex.Match(prefix,@"\bif\s*\(([^{};]+)\)\s*\{[^{}]*$",RegexOptions.RightToLeft,TimeSpan.FromMilliseconds(200));
  if(!m.Success)return "Unknown";
  var name=Regex.Replace(m.Groups[1].Value.Trim(),@"(?:\w+\.)*getAttribute\(['""](\w+)['""]\)\.getValue\(\)","$1");
  return name;
 }
 static void Read(Rule r,List<Hit> hits){
  var js=(r.Client??"").Replace("\\\"","\"");
  foreach(Match m in Call.Matches(js)){
   var prefix=js.Substring(Math.Max(0,m.Index-350),Math.Min(350,m.Index));

   hits.Add(new Hit{Rule=r,Field=m.Groups[1].Value.ToLowerInvariant(),Kind=m.Groups[2].Value.ToLowerInvariant(),Value=m.Groups[3].Value.Trim('"','\''),Condition=Guard(prefix)});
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
   hits.Add(new Hit{Rule=r,Field=f.ToLowerInvariant(),Kind=k,Value=v,Condition=guard==null?"Unknown":guard+" / "+x.AncestorsAndSelf().First(a=>a.Parent==branch).Name.LocalName});
  }
 }
 public static List<Row> Scan(IEnumerable<Rule> rules){
  var rows=new List<Row>(); var all=new List<Hit>();
  foreach(var r in rules){
   var hits=new List<Hit>(); string error="";
   try{Read(r,hits);}catch(Exception e) when(e is System.Xml.XmlException || e is RegexMatchTimeoutException){error=e.Message;}
   all.AddRange(hits.GroupBy(h=>new{h.Field,h.Kind,h.Value,h.Condition}).Select(g=>g.First()));
   if(hits.Count==0||error!="")rows.Add(new Row{Priority="Review",Diagnostic="Coverage gap",Table=r.Table,RuleA=r.Label,Detail=error==""?"No supported action found":error,Guidance="Inspect the rule in Power Apps."});
  }
  foreach(var group in all.GroupBy(h=>new{h.Rule.Table,h.Field,h.Kind})){
   var a=group.ToArray();
   if(a.Length>300||rows.Count>50000){
    rows.Add(new Row{Priority="Review",Diagnostic="Coverage gap",Table=group.Key.Table,Field=group.Key.Field,Detail="Pair limit exceeded",Guidance="Review this group separately."});continue;
   }
   for(int i=0;i<a.Length;i++)for(int j=i+1;j<a.Length;j++){
    var x=a[i];var y=a[j];if(x.Rule.Id==y.Rule.Id)continue;
    bool exclusive=Exclusive(x.Condition,y.Condition);
    bool same=x.Value==y.Value;
    var sample=Example(x.Condition,y.Condition);
    var priority=exclusive?"Info":same?"Low":sample.Length>0?"High":"Review";
    rows.Add(new Row{Priority=priority,Scenario=sample,Diagnostic=exclusive?"Disjoint predicates":same?"Possible duplicate":"Potential conflict",Table=x.Rule.Table,Field=x.Field,Action=x.Kind,RuleA=x.Rule.Label,RuleB=y.Rule.Label,
    Detail=Describe(x)+" | "+Describe(y)+(exclusive?" • disjoint predicates":sample.Length>0?" • numeric overlap":x.Condition!="Unknown"&&x.Condition==y.Condition?" • same apparent condition":" • overlap unknown"),
    Guidance=exclusive?"Disjoint for a stable input. Check scripts and assignment order.":same?"Compare branches and forms before consolidating.":"Check both form scopes and reproduce the behavior in a sandbox."});
   }
  }
  foreach(var h in all)rows.Add(new Row{Priority="Info",Diagnostic="Action",Table=h.Rule.Table,Field=h.Field,Action=h.Kind,RuleA=h.Rule.Label,Detail=Describe(h)});
  return rows;
 }
 static string Describe(Hit h)=>h.Value+" • condition "+h.Condition+" • workflow scope: "+h.Rule.Scope;
 public static Rule[] Demo()=>new[]{"true","false","true"}.Select((v,i)=>new Rule{Id=i.ToString(),Name="Demo "+(i+1),Table="opportunity",Scope="All forms",Client="if (vip) { formContext.getControl('budgetamount').setVisible("+v+"); }"}).ToArray();
}
}

namespace Brcf {
using System.IO;
using System.IO.Compression;
using System.Xml;
using System.Text;
public static class Report {
 public static string Key(Row r)=>string.Join("\u001f",r.Table,r.Field,r.Action,r.RuleA,r.RuleB,r.Diagnostic,r.Detail);
 public static List<Row> Compare(List<Row> before,List<Row> after){
  var old=new HashSet<string>(before.Select(Key));var current=new HashSet<string>(after.Select(Key));
  return after.Where(r=>!old.Contains(Key(r))).Select(r=>r.Copy("New")).Concat(
    before.Where(r=>!current.Contains(Key(r))).Select(r=>r.Copy("Missing"))).ToList();
 }
 static string Clean(string s)=>new string((s??"").Take(32767).Where(XmlConvert.IsXmlChar).ToArray());
 public static void Excel(Stream output,List<Row> rows){
  using(var zip=new ZipArchive(output,ZipArchiveMode.Create,true)){
   Action<string,string> put=(path,text)=>{using(var w=new StreamWriter(zip.CreateEntry(path).Open(),new UTF8Encoding(false)))w.Write(text);};
   const string ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
   const string rel="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
   const string pkg="http://schemas.openxmlformats.org/package/2006/relationships";
   put("[Content_Types].xml","<Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'><Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/><Default Extension='xml' ContentType='application/xml'/><Override PartName='/xl/workbook.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml'/><Override PartName='/xl/worksheets/sheet1.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml'/></Types>");
   put("_rels/.rels","<Relationships xmlns='"+pkg+"'><Relationship Id='rId1' Type='"+rel+"/officeDocument' Target='xl/workbook.xml'/></Relationships>");
   put("xl/workbook.xml","<workbook xmlns='"+ns+"' xmlns:r='"+rel+"'><sheets><sheet name='Rule review' sheetId='1' r:id='rId1'/></sheets></workbook>");
   put("xl/_rels/workbook.xml.rels","<Relationships xmlns='"+pkg+"'><Relationship Id='rId1' Type='"+rel+"/worksheet' Target='worksheets/sheet1.xml'/></Relationships>");
   using(var stream=zip.CreateEntry("xl/worksheets/sheet1.xml").Open())
   using(var w=XmlWriter.Create(stream)){
    w.WriteStartElement("worksheet",ns);
    w.WriteRaw("<sheetViews><sheetView workbookViewId='0'><pane ySplit='1' topLeftCell='A2' activePane='bottomLeft' state='frozen'/></sheetView></sheetViews><cols><col min='1' max='7' width='26' customWidth='1'/><col min='8' max='11' width='65' customWidth='1'/></cols>");
    w.WriteStartElement("sheetData",ns);
    Action<string[]> add=values=>{
     w.WriteStartElement("row",ns);
     foreach(var v in values){
      w.WriteStartElement("c",ns);w.WriteAttributeString("t","inlineStr");
      w.WriteStartElement("is",ns);w.WriteElementString("t",ns,Clean(v));w.WriteEndElement();w.WriteEndElement();
     }w.WriteEndElement();
    };
    add(new[]{"Change","Priority","Finding","Table","Field","Action","Test input","Rule A","Rule B","Evidence","Review"});
    foreach(var r in rows)add(new[]{r.Change,r.Priority,r.Diagnostic,r.Table,r.Field,r.Action,r.Scenario,r.RuleA,r.RuleB,r.Detail,r.Guidance});
    w.WriteEndElement();w.WriteRaw("<autoFilter ref='A1:K"+(rows.Count+1)+"'/>");w.WriteEndElement();
   }
  }
 }
}
}
