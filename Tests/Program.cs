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
Test(Navigation.Id(null)==null,"no second rule");
Test(Navigation.Id("Demo [1]")==null,"demo disabled");
Test(Navigation.Id("Rule [A] [12345678-1234-1234-1234-123456789012]")=="12345678123412341234123456789012","rule link");
Test(Navigation.Cloud("https://test.crm17.dynamics.com/")=="https://test.crm17.dynamics.com","environment");
Test(Navigation.Cloud("https://test.crm17.dynamics.com.example.org")==null,"reject unrelated host");
foreach(var adviceCase in new[]{"setvisible:Show and Hide","setdisabled:Lock and Unlock","setrequiredlevel:Test saving","setvalue:overwrites"}){
 var pair=adviceCase.Split(':');
 var tip=Engine.Recommend(new Hit{Kind=pair[0],Field="test_field"},new Hit(),"");
 Test(tip.Contains(pair[1])&&tip.Contains("test_field")&&tip.Contains("Verify"),pair[0]+" recommendation");
}
Test(Scenario("formContext.getAttribute('name').getValue() != null","null != name").Scenario=="name = <non-null>","populated");
Test(Scenario("name == null","name != null").Diagnostic=="Disjoint predicates","empty vs populated");
Test(Scenario("name !== null && name !== undefined","name != null").Priority=="High","combined null check");
Test(Scenario("ready === true && name != null","ready === false").Diagnostic=="Disjoint predicates","conjunction");
Test(Scenario("name === 'East'","name === 'West'").Diagnostic=="Disjoint predicates","string alternatives");
Test(Scenario("name != null || ready","name == null").Priority=="Review","unknown OR");
Test(Navigation.Connected(new {ConnectionDetail=new {WebApplicationUrl="https://test.crm17.dynamics.com/main.aspx"}})=="https://test.crm17.dynamics.com","host URL");
Test(Navigation.Connected(new {ConnectionDetail=new {OrganizationServiceUrl="https://test.api.crm4.dynamics.com/XRMServices/2011/Organization.svc"}})=="https://test.crm4.dynamics.com","service endpoint");
var xmlPair=Engine.Demo().Take(2).ToArray();
for(int i=0;i<2;i++){
 xmlPair[i].Client="";
 xmlPair[i].Xaml="<Sequence><If Condition='[name IsNot Nothing]'><If.Then><SetVisible FieldName='name' Value='"+(i==0?"True":"False")+"'/></If.Then></If></Sequence>";
}
Test(Engine.Scan(xmlPair).First().Scenario=="name = <non-null>","XAML populated");
Test(Navigation.Connected(new {ConnectionDetail=new {WebApplicationUrl="https://invalid.example/"}})==null,"invalid URL fallback");
if(System.IO.File.Exists("local-fixture.json")){
 using var export=System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText("local-fixture.json"));
 var real=export.RootElement.GetProperty("value").EnumerateArray().Select(e=>new Rule{
 Id=e.GetProperty("workflowid").GetString(),Name=e.GetProperty("name").GetString(),Table=e.GetProperty("primaryentity").GetString(),
 Client=e.GetProperty("clientdata").GetString(),Xaml=e.GetProperty("xaml").GetString()}).ToArray();
 var result=Engine.Scan(real);
 var conflict=result.Single(x=>x.Diagnostic=="Potential conflict");
 Console.WriteLine(conflict.Detail+" "+conflict.Scenario);
 Test(conflict.Priority=="High"&&conflict.Scenario==conflict.Field+" = <non-null>","real presence check");
 real[0].Xaml=real[0].Xaml.Replace(">NotNull<",">Null<");
 Test(Engine.Scan(real).Any(x=>x.Diagnostic=="Disjoint predicates"),"opposite XAML predicates");
 real[0].Xaml=real[0].Xaml.Replace(">Null<",">Other<");
 Test(Engine.Scan(real).Any(x=>x.Priority=="Review"),"unsupported operator");
}
if(Environment.GetEnvironmentVariable("BRCF_PREVIEW")=="1"){
 var demoRows=Enumerable.Range(0,11).Select(i=>new Row{Priority=i==10?"High":"Review",Diagnostic="Potential conflict",Table=i==10?"sample_scenario":"sample_template",Field=i==10?"name":"field_"+(i+1),Action=i<6||i==10?"setvisible":"setrequiredlevel",RuleA="Sample rule "+(2*i+1),RuleB="Sample rule "+(2*i+2),Scenario=i==10?"name = <non-null>":"",Detail=i==10?"Show and hide when name contains data":"Check condition overlap",Guidance=i==10?"Use one visibility rule with mutually exclusive Show and Hide branches. Test on load and after changing the name.":"Compare the two form scopes and test both branches in a sandbox before changing the rules."}).ToList();
 using var file=System.IO.File.Create("BRCF-Demo.xlsx"); Report.Excel(file,demoRows,"DEMO    /    Illustrative data");
}
Test(Navigation.Designer("https://test.crm17.dynamics.com/","A [12345678-1234-1234-1234-123456789012]")=="https://test.crm17.dynamics.com/tools/systemcustomization/businessrules/businessRulesDesigner.aspx?id=12345678123412341234123456789012","copy URL");
Test(Navigation.Designer("https://test.crm17.dynamics.com",null)==null,"no missing link");
