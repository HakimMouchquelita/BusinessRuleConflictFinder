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
bool Exclusive(string a,string b){
 var pair=Engine.Demo().Take(2).ToArray();
 pair[0].Client=pair[0].Client.Replace("vip",a);
 pair[1].Client=pair[1].Client.Replace("vip",b);
 return Engine.Scan(pair).Any(x=>x.Diagnostic=="Conditions exclusives");
}
Test(Exclusive("vip","!vip"),"opposite flags");
Test(Exclusive("amount > 100","amount <= 100"),"exclusive boundary");
Test(!Exclusive("amount >= 100","amount <= 100"),"shared boundary");
Test(!Exclusive("amount > 100","amount > 200"),"nested ranges");
Test(!Exclusive("x > 0","y < 0"),"distinct variables");
Test(Exclusive("x === 3","x !== 3"),"strict equality");
Test(!Exclusive("vip && enabled","!vip"),"unsupported condition");
Test(Exclusive("x < 0","x >= 2"),"reverse range");
r.Xaml="<!DOCTYPE x><x/>";
Test(Engine.Scan(new[]{r}).Single().Diagnostic=="Couverture limitée","reject DTD");
