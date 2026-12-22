using Brcf;
using System;
using System.Linq;
var rules=Engine.Demo();
void Test(bool ok,string name){if(!ok)throw new Exception(name); Console.WriteLine("OK "+name);}
var rows=Engine.Scan(rules);
Test(rows.Count(x=>x.Diagnostic=="Conflit potentiel")==2,"oppositions");
Test(rows.Count(x=>x.Diagnostic=="Redondance possible")==1,"doublon");
Test(rows.Any(x=>x.Detail.Contains("même condition")),"condition");
rules[1].Table="account";
Test(!Engine.Scan(rules).Any(x=>x.Diagnostic=="Conflit potentiel"),"isolation des tables");
var r=new Rule{Xaml="<Root><SetVisibility ControlName='name' Visible='False'/></Root>"};
Test(Engine.Scan(new[]{r}).Single().Champ=="name","XML");
r.Xaml="<invalid";
Test(Engine.Scan(new[]{r}).Single().Diagnostic=="Couverture limitée","XML invalide");
r.Xaml=null;
Test(Engine.Scan(new[]{r}).Single().Diagnostic=="Couverture limitée","vide");
