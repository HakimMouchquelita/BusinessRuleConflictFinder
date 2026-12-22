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
 public static string Recommend(Hit x,Hit y,string sample){
  string advice;
  switch(x.Kind){
   case "setvisible":advice="Agree when "+x.Field+" should be visible. Use one visibility rule with mutually exclusive Show and Hide branches. Test on load and after changing the condition.";break;
   case "setdisabled":advice="Define when "+x.Field+" is editable. Put Lock and Unlock in separate branches. Test editing before and after the trigger changes.";break;
   case "setrequiredlevel":advice="Align the required level of "+x.Field+" with the column constraints. Test saving with the field empty and populated in each branch.";break;
   default:advice="Choose which value takes precedence for "+x.Field+". Make assignments mutually exclusive. Test with an existing value and a blank field to check for overwrites.";break;
  }
  return (string.IsNullOrEmpty(sample)?"Verify that both conditions can hold on the same form before editing. ":"Check both form scopes and try "+sample+" in a sandbox. ")+advice;
 }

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
 static string Normalize(string expr){
  var e=Regex.Replace(expr.Trim(),@"(?:\w+\.)*getAttribute\(\s*['""](\w+)['""]\s*\)\s*\.\s*getValue\(\s*\)","$1");
  e=Regex.Replace(e,@"(?:\w+\.)*getAttributeValue\(\s*['""](\w+)['""]\s*\)","$1");
  if(e.Length>1200)return "Unknown";
  for(int n=0;n<10;n++){
   var old=e;
   e=Regex.Replace(e,@"(?<![\w.])\(\s*([\w\s!=<>.'""-]+)\s*\)","$1").Trim();
   if(old==e)break;
  }
  e=Regex.Replace(e,@"(?:\w+\.)*(?:isNullOrUndefined|isNull)\((\w+)\)","$1 == null");
  e=Regex.Replace(e,@"^!(\w+) == null$","$1 != null");
  e=Regex.Replace(e,@"\b(null|undefined)\s*([!=]=)\s*(\w+)\b","$3 $2 $1");
  e=Regex.Replace(e,@"\b(\w+)\s*(!==?|===?)\s*(null|undefined)\b","$1 $2 $3");
  var m=Regex.Match(e,@"^(\w+) (!==|===) (null|undefined) (&&|\|\|) \1 \2 (null|undefined)$");
  if(m.Success&&m.Groups[3].Value!=m.Groups[5].Value&&((m.Groups[2].Value=="!==")==(m.Groups[4].Value=="&&")))
   e=m.Groups[1].Value+(m.Groups[2].Value=="!=="?" != null":" == null");
  return e;
 }
 static string Guard(string prefix){
  var m=Regex.Match(prefix,@"\bif\s*\(([^{};]+)\)\s*\{[^{}]*$",RegexOptions.RightToLeft,TimeSpan.FromMilliseconds(200));
  if(!m.Success)return "Unknown";
  var e=Normalize(m.Groups[1].Value);
  var alias=Regex.Match(e,@"^(!?)(\w+)$");
  if(alias.Success){
   var before=prefix.Substring(0,m.Index);
   var a=Regex.Match(before,@"\b(?:var|let|const)\s+"+Regex.Escape(alias.Groups[2].Value)+@"\s*=\s*([^;{}]+);\s*$");
   if(a.Success&&alias.Groups[1].Value=="")e=Normalize(a.Groups[1].Value);
  }
  return e;
 }
 static string Shared(string a,string b,out bool apart){
  apart=false;
  if(a=="Unknown"||b=="Unknown")return "";
  var values=new Dictionary<string,string>();
  foreach(var expr in new[]{a,b}){
   if(expr=="Unknown"||expr.Contains("||"))return "";
   foreach(var term in expr.Split(new[]{"&&"},StringSplitOptions.None)){
    var m=Regex.Match(term.Trim(),@"^(\w+)\s*(!==?|===?)\s*(null|true|false|'[\w -]+'|""[\w -]+"")$");
    if(!m.Success)return "";
    string key=m.Groups[1].Value,op=m.Groups[2].Value,v=m.Groups[3].Value;
    if(v=="null")v=op.StartsWith("!")?"<non-null>":"<null>";
    else if(op!="===")return "";
    else v=v.Replace((char)39,(char)34);
    if(values.TryGetValue(key,out var old)&&old!=v){
     if(old=="<non-null>"&&v!="<null>"){}
     else if(v=="<non-null>"&&old!="<null>")continue;
     else {apart=true;return "";}
    }
    values[key]=v;
   }
  }
  return string.Join(", ",values.Select(k=>k.Key+" = "+k.Value));
 }
 static string DataverseGuard(XElement action){
  bool Activity(XElement e,string type)=>(Attr(e,"AssemblyQualifiedName")??"").Split(',')[0]=="Microsoft.Crm.Workflow.Activities."+type;
  string Arg(XElement e,string key)=>e.Elements().Where(t=>t.Name.LocalName=="ActivityReference.Arguments").Elements().FirstOrDefault(t=>Attr(t,"Key")==key)?.Value.Trim();
  var branches=action.Ancestors().Where(t=>Activity(t,"ConditionBranch")).Take(2).ToList();
  if(branches.Count!=1||action.Ancestors().Any(t=>t.Name.LocalName=="If"))return null;
  var branch=branches[0];
  var arm=action.Ancestors().TakeWhile(t=>t!=branch).FirstOrDefault(t=>t.Parent?.Parent==branch&&t.Parent.Name.LocalName=="ActivityReference.Properties");
  var key=arm==null?null:Attr(arm,"Key");
  var condition=Arg(branch,"Condition");
  if((key!="Then"&&key!="Else")||string.IsNullOrEmpty(condition))return null;
  var scope=branch.Ancestors().FirstOrDefault(t=>Activity(t,"ConditionSequence"))??branch.Document.Root;
  var evals=scope.Descendants().Where(t=>Activity(t,"EvaluateCondition")&&Arg(t,"Result")==condition).Take(2).ToList();
  if(evals.Count!=1)return null;
  var op=Arg(evals[0],"ConditionOperator");var operand=Arg(evals[0],"Operand");
  if((op!="NotNull"&&op!="Null")||string.IsNullOrEmpty(operand))return null;
  var fields=scope.Descendants().Where(t=>t.Name.LocalName=="GetEntityProperty"&&Attr(t,"Value")==operand).Take(2).ToList();
  if(fields.Count!=1)return null;
  var field=Attr(fields[0],"Attribute");
  if(!Regex.IsMatch(field??"",@"^\w+$"))return null;
  return field+(((op=="NotNull")^(key=="Else"))?" != null":" == null");
 }
 static void Read(Rule r,List<Hit> hits){
  var js=(r.Client??"").Replace("\\\"","\"");
  foreach(Match m in Call.Matches(js)){
   var prefix=js.Substring(Math.Max(0,m.Index-1800),Math.Min(1800,m.Index));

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
   if(guard!=null){
    var arm=x.AncestorsAndSelf().First(a=>a.Parent==branch).Name.LocalName;
    var check=Regex.Match(guard.Trim().Trim('[',']'),@"^(\w+)\s+Is(Not)?\s+Nothing$",RegexOptions.IgnoreCase);
    if(check.Success&&(arm=="If.Then"||arm=="If.Else")&&!branch.Ancestors().Any(a=>a.Name.LocalName=="If"))
     guard=check.Groups[1].Value+((check.Groups[2].Success^(arm=="If.Else"))?" != null":" == null");
    else guard=guard+" / "+arm;
   }
   hits.Add(new Hit{Rule=r,Field=f.ToLowerInvariant(),Kind=k,Value=v,Condition=guard??DataverseGuard(x)??"Unknown"});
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
    if(sample==""&&!exclusive){sample=Shared(x.Condition,y.Condition,out var apart);exclusive=apart;}
    var priority=exclusive?"Info":same?"Low":sample.Length>0?"High":"Review";
    rows.Add(new Row{Priority=priority,Scenario=sample,Diagnostic=exclusive?"Disjoint predicates":same?"Possible duplicate":"Potential conflict",Table=x.Rule.Table,Field=x.Field,Action=x.Kind,RuleA=x.Rule.Label,RuleB=y.Rule.Label,
    Detail=Describe(x)+" | "+Describe(y)+(exclusive?" • disjoint predicates":sample.Length>0?" • shared test input":x.Condition!="Unknown"&&x.Condition==y.Condition?" • same apparent condition":" • overlap unknown"),
    Guidance=exclusive?"Disjoint for a stable input. Check scripts and assignment order.":same?"Compare branches and forms before consolidating.":Recommend(x,y,sample)});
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
 public static void Excel(Stream output,List<Row> rows,string scan="Demo"){
  XNamespace ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
  var levels=new[]{"High","Review","Low","Info"};
  int Rank(Row r){var i=Array.IndexOf(levels,r.Priority);return i<0?3:i;}
  var sorted=rows.OrderBy(Rank).ToList();
  var counts=Enumerable.Range(0,4).Select(i=>rows.Count(r=>Rank(r)==i)).ToArray();
  var metrics=new[]{rows.Count,rows.Count(r=>r.Diagnostic=="Potential conflict"),counts[0],rows.Count(r=>r.Diagnostic=="Coverage gap")};
  using(var template=typeof(Report).Assembly.GetManifestResourceStream("Brcf.report.xlsx"))
  using(var input=new ZipArchive(template,ZipArchiveMode.Read))
  using(var zip=new ZipArchive(output,ZipArchiveMode.Create,true)){
   foreach(var entry in input.Entries)using(var raw=entry.Open())using(var dest=zip.CreateEntry(entry.FullName).Open()){
    bool sheet=entry.FullName.StartsWith("xl/worksheets/sheet");
    bool book=entry.FullName=="xl/workbook.xml";if(!book&&!sheet&&entry.FullName!="xl/charts/chart1.xml"){raw.CopyTo(dest);continue;}
    var doc=XDocument.Load(raw);
    if(book){
     foreach(var filter in doc.Descendants(ns+"definedName").Where(e=>(string)e.Attribute("name")=="_xlnm._FilterDatabase")){
      int total=(string)filter.Attribute("localSheetId")=="1"?rows.Count:rows.Count(r=>!string.IsNullOrWhiteSpace(r.Guidance));
      filter.Value=filter.Value.Substring(0,filter.Value.LastIndexOf('$')+1)+Math.Max(4,total+3);
     }
    }else if(!sheet){
     XNamespace c="http://schemas.openxmlformats.org/drawingml/2006/chart";
     foreach(var pt in doc.Descendants(c+"numCache").Elements(c+"pt"))pt.Element(c+"v").Value=counts[(int)pt.Attribute("idx")].ToString();
    }else{
     foreach(var t in doc.Descendants(ns+"t").Where(t=>t.Value.Contains("@SCAN@")))t.Value=t.Value.Replace("@SCAN@",Clean(scan)+"    /    "+rows.Count+" exported rows");
     if(entry.Name=="sheet1.xml"){
      var cells=doc.Descendants(ns+"c").ToDictionary(e=>(string)e.Attribute("r"));
      for(int i=0;i<4;i++){
       cells["H"+(8+i*2)].Element(ns+"v").Value=counts[i].ToString();
       cells["B"+(17+i)].Element(ns+"v").Value=counts[i].ToString();
       var top=sorted.Where(r=>Rank(r)==i).GroupBy(r=>r.Table).OrderByDescending(g=>g.Count()).Take(3).Select(g=>g.Key+"  ("+g.Count()+")");
       foreach(var t in doc.Descendants(ns+"t")){
        if(t.Value=="@N"+i+"@")t.Value=metrics[i].ToString();
        if(t.Value=="@TOP"+i+"@")t.Value=counts[i]==0?"—":"Top tables     "+Clean(string.Join("     /     ",top));
       }
      }
     }else{
      bool rec=entry.Name=="sheet3.xml";
      var data=doc.Root.Element(ns+"sheetData");data.Elements().Last().Remove();
      int n=3;
      var widths=rec?new[]{15,30,40,44,68,16}:new[]{15,24,28,30,22,32,44,44,54,60,15};
      foreach(var r in sorted){
       if(rec&&string.IsNullOrWhiteSpace(r.Guidance))continue;
       var a=rec?new[]{r.Priority,r.Table+"\n"+r.Field,r.RuleA+"\n"+r.RuleB,r.Scenario,r.Guidance,r.Change}:new[]{r.Priority,r.Diagnostic,r.Table,r.Field,r.Action,r.Scenario,r.RuleA,r.RuleB,r.Detail,r.Guidance,r.Change};
       int lines=a.Select((v,i)=>(v??"").Split('\n').Sum(z=>1+z.Length/(widths[i]*3/4))).Max();
       n++;var row=new XElement(ns+"row",new XAttribute("r",n),new XAttribute("ht",Math.Min(400,Math.Max(42,lines*17+10))),new XAttribute("customHeight",1));
       for(int i=0;i<a.Length;i++)row.Add(new XElement(ns+"c",new XAttribute("r",((char)(65+i)).ToString()+n),new XAttribute("s",i==0?new[]{12,15,16,17}[Rank(r)]:n%2==0?18:14),new XAttribute("t","inlineStr"),new XElement(ns+"is",new XElement(ns+"t",Clean(a[i])))));
       data.Add(row);
      }
      string end=(rec?"F":"K")+Math.Max(4,n);
      doc.Root.Element(ns+"dimension").SetAttributeValue("ref","A1:"+end);
      doc.Root.Element(ns+"autoFilter").SetAttributeValue("ref","A3:"+end);
      if(!rows.Any(r=>!string.IsNullOrEmpty(r.Change)))doc.Descendants(ns+"col").Last().SetAttributeValue("hidden",1);
     }
    }
    doc.Save(dest,SaveOptions.DisableFormatting);
   }
  }
 }
}
}

namespace Brcf {
 public static class Navigation {
  public static string Id(string label){
   int start=label?.LastIndexOf('[')??-1;
   if(start<0||!label.EndsWith("]")||!Guid.TryParse(label.Substring(start+1).TrimEnd(']'),out var id)||id==Guid.Empty)return null;
   return id.ToString("N");
  }
  public static string Designer(string origin,string label){
  var id=Id(label);
  return id==null||string.IsNullOrEmpty(origin)?null:origin.TrimEnd('/')+"/tools/systemcustomization/businessrules/businessRulesDesigner.aspx?id="+id;
 }
 public static string Connected(object panel){
  try{
   var d=panel.GetType().GetProperty("ConnectionDetail",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic)?.GetValue(panel);
   if(d==null)return null;
   foreach(var key in new[]{"WebApplicationUrl","OrganizationUrl","OrganizationServiceUrl"}){
    var value=Convert.ToString(d.GetType().GetProperty(key)?.GetValue(d));
    if(Uri.TryCreate(value,UriKind.Absolute,out var u)&&u.Scheme=="https"&&u.UserInfo==""&&u.IsDefaultPort){
     var root=Cloud(u.GetLeftPart(UriPartial.Authority).Replace(".api.","."));
     if(root!=null)return root;
    }
   }
  }catch(System.Reflection.TargetInvocationException){}
  return null;
 }
 public static string Cloud(string text){
   if(!Uri.TryCreate(text,UriKind.Absolute,out var u)||u.Scheme!="https"||!u.IsDefaultPort||u.UserInfo!=""||!u.Host.EndsWith(".dynamics.com",StringComparison.OrdinalIgnoreCase)||u.AbsolutePath!="/"||u.Query!=""||u.Fragment!="")return null;
   return u.GetLeftPart(UriPartial.Authority);
  }
 }
}
