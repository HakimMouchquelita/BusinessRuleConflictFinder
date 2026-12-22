using Brcf;
using System;
using System.Linq;
var rules=Engine.Demo();
void Test(bool ok,string name){if(!ok)throw new Exception(name); Console.WriteLine("OK "+name);}
var rows=Engine.Scan(rules);
Test(rows.Count(x=>x.Diagnostic=="Potential conflict")==2,"oppositions");
Test(rows.Count(x=>x.Diagnostic=="Possible duplicate")==1,"doublon");
Test(rows.Any(x=>x.Detail.Contains("same apparent condition")),"condition");
rules[1].Table="account";
Test(!Engine.Scan(rules).Any(x=>x.Diagnostic=="Potential conflict"),"isolation des tables");
var r=new Rule{Xaml="<Root><SetVisibility ControlName='name' Visible='False'/></Root>"};
Test(Engine.Scan(new[]{r}).Single().Field=="name","XML");
r.Xaml="<invalid";
Test(Engine.Scan(new[]{r}).Single().Diagnostic=="Coverage gap","XML invalide");
r.Xaml=null;
Test(Engine.Scan(new[]{r}).Single().Diagnostic=="Coverage gap","vide");
bool Exclusive(string a,string b){
 var pair=Engine.Demo().Take(2).ToArray();
 pair[0].Client=pair[0].Client.Replace("vip",a);
 pair[1].Client=pair[1].Client.Replace("vip",b);
 return Engine.Scan(pair).Any(x=>x.Diagnostic=="Disjoint predicates");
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
Test(Engine.Scan(new[]{r}).Single().Diagnostic=="Coverage gap","reject DTD");
Row Scenario(string x,string y){
 var a=Engine.Demo().Take(2).ToArray();
 a[0].Client=a[0].Client.Replace("vip",x);
 a[1].Client=a[1].Client.Replace("vip",y);
 return Engine.Scan(a).First();
}
Test(Scenario("amount > 1","amount < 2").Scenario=="amount = 1.5","fractional witness");
Test(Scenario("amount >= 9","amount <= 9").Scenario=="amount = 9","exact witness");
Test(Scenario("formContext.getAttribute('amount').getValue() >= 10","amount < 20").Scenario=="amount = 10","Dataverse numeric expression");
Test(Scenario("other > 3","amount < 3").Scenario=="","no invented witness");
Test(Report.Compare(rows,rows).Count==0,"stable baseline");
Test(Report.Compare(rows,rows.Skip(1).ToList()).Single().Change=="Missing","missing alert");
Test(Report.Compare(rows.Skip(1).ToList(),rows).Single().Change=="New","new alert");
using(var output=new System.IO.MemoryStream()){
 Report.Excel(output,rows.Concat(new[]{new Row{RuleA="=1+1",Detail="A & B < C"}}).ToList());
 Test(output.Length>500,"Excel export");
 if(args.Length==1)System.IO.File.WriteAllBytes(args[0],output.ToArray());
}
