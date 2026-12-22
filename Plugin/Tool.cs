using Label=System.Windows.Forms.Label;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using XrmToolBox.Extensibility;
using XrmToolBox.Extensibility.Interfaces;

namespace Brcf {
[Export(typeof(IXrmToolBoxPlugin))]
[ExportMetadata("Name","Business Rule Conflict Finder")]
[ExportMetadata("Description","Review potentially conflicting Dataverse business rules")]
[ExportMetadata("SmallImageBase64","iVBORw0KGgoAAAANSUhEUgAAABAAAAAQEAIAAADAAbR1AAADd0lEQVQ4y7WUbWyTVRTH//c+z9PnWdOma92cLCuhsV07BC3diIidOogg21BwKL4MaELCHJNEEOIMGS4iMPdBDAsY4wfUuOEiZFaITCcJhqBzTBfC3hiMdgQ7tkKHU7a+rM/xQ7vFxS9j0f+H++Hk5vzO/5x7LisoKC8fGMD/Jv7vEG2gdxCg7/EL7kKAAPZfADSQwCiTCnFFeV4+xNcKm/l15qEy2o9BSBBni0kCaIis6EyvMUIs27W/VDVtKd7lLtXdJ3qFIDtCqbQMfYkiZgsIkg2dWe77q8XVLp99k+LbsnPNnFRp3eXlLn2+bNIcYXPVbyiMC5DvDZME8FH+Pp67ePzKtkjTQeOx3tBDdw781Rr/wBMtOm+wbzQXFhuu6jQpe3hALaZGtECc6WwEi2Xx4u3bYcYDkGgTPkGJ/6nBkVi8v+DGM7FXs71z7Zoa93wnaavTXKlfCkrvz/4notmjZ8dqqZxUWoNzqpNMOK1mEccpaHEAnMXYT3BgHBHQJIBAAPsa2ZDZbjaAtMH1t2omsnry/G3RD+fdnfO4pHPHnH0plQ/WZ1k1FvOqjC6p0vWow6qEXEaHrNzMG8rZrbgQZ3uAgBKsngiwYfYdbOI0PypUAEuxECmsge1F5sCCm4dixk7DNV2EP7zWZpF/eOSobZlyLKd1nk1eSi24ADXRLrFZeAtl4W+jL9PT7Wd6zoZX8NcAFE4HaCCBqVXUgXPao/LHfN8Lrcvf1FeU3CrYqr8eqvijIW6vP9zsHdX2DPl3RLysidUxM/TQgjMt68W24NWRTyduC7X8Ms4nUrLkJivQgKnryYszqT/q3hCqNnqK3jUMFue6HTol8F4wI3bxo5MnfHc8bdS1YfxtCpEDXXDBDiVZ3BjCUJmGdWA+k9hvcGAMYVDSAfnJjEsZcVO2+HlF47oW45/57c6qlJPd9b5XopWH275KH3mx2+M3RbayHawBFr6SLcECjOPUlPvEm4pNnZQITwLC5ER35uk0WTQsPGhtkhd1dPXti6yue6wxJ9TiKwnkxnp4Hc/Hk2iGGZrktGagJIAH+V48eym9vz9yoqb2M/1t/vu14cbYyI3Nw7kTX/B2/jpWwQozBKiTtc1MkzNIfGrt6MZ4PKC+hONMYr/CwVcyAXnJu3Rvqac5QBxxEBbBDkUo4h0ondryWST9p/4GWJZWkwThYtYAAAAASUVORK5CYII=")]
[ExportMetadata("BigImageBase64","iVBORw0KGgoAAAANSUhEUgAAACAAAAAgEAIAAACsiDHgAAACv0lEQVRYw2N0dMzMfPiQYcgCpoF2wKgHBtoBox4YaAfQxQOizwUaWHz37Zs2TU5OsVgqk81joJ1NtAd4JnG9Yfqz8nqbmNRFiMhc7xpdiWt6iarzOIIH2vFEeGD6/XIZiUuY4hNiC3+InbbNMqjh2jSoPVBsMPHaq6O4ZBtD0qREcvz67Vh50wepB17Fv1P6kxugW5r+VPRVxXuzv4WYagr0IyYKbk+64GshUMSQwxDGIDiIPAABn0S/Mv89Gy/V+Ov5zAtPb7P9zMBUE/POM45vTfn+uP3CB5gvMFkyFg0iD0DAzw2/rP7dKNWdOPfVm525J+q/bsZU4z7ZopHbt/tyfrKYCHsA2zEmjUHkAQj4a/Dv+P++TsdFjm8dlghtX/QpBFONgbTqL/YZC5/Vs0mm873m/stsTDsPMFLeGoVkYkhOwKUm4nGNx7NSSI4adB6AAEiRCimXqOtEJ6esrEePcMlSrSlxeNqFlm9+k/eu2vf+AHU9gB9QzQOQGMh1DnMSdKCnB1goNwKeB6Rw54GmV3PL3kq85/g8628QGVZEMVRQ2wM5DGEMgkkpvo8EEmP0PeP4sDgdUvGlbW0zfLEEUpMwMDBEUR5gqIDkJASppCAVFqTywlQDqewgFR/c6TQCJMQApGJqX5w9RzTOQFr1F7svphpIBdezdMncd2/+Gvw7/v8G7ZxOggcgldGsZ1VsEuli0oK/mPsx1UAqtXlzNjt+mM9wlWEVgz6tnU6UB8QWCt1jmbxCtmWH1GtcaiZcXJH/3nOTwaHfn2cyTGE4wfCePk4nygO9F/K1xKwZZLHL1q+Z9ezNlMPTLvz+NpOejkYGBDJxpmLnkxd6mOIFi/s5XplCKq+BcjpRHviS903kH0u4ZtWrZ9A0nby15fILrUvzbyf9WDuwTocAqrWFBgqMjGGVwQxGPTDQAAC2xBLpw5MWZQAAAABJRU5ErkJggg==")]
[ExportMetadata("BackgroundColor","RoyalBlue")]
[ExportMetadata("PrimaryFontColor","White")]
[ExportMetadata("SecondaryFontColor","White")]
public class Tool:PluginBase {
 public override IXrmToolBoxPluginControl GetControl()=>new Panel();
}
public class Panel:PluginControlBase {
 readonly DataGridView grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells,SelectionMode=DataGridViewSelectionMode.FullRowSelect};
 readonly TextBox search=new TextBox{Width=160};
 readonly ComboBox type=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=165};
 readonly Label status=new Label{Dock=DockStyle.Bottom,Height=30,Text="Lecture seule • Résultats indicatifs"};
 readonly TextBox details=new TextBox{Dock=DockStyle.Bottom,Height=100,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical};
 readonly FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(5)};
 List<Row> data=new List<Row>();
 public Panel(){
  Controls.AddRange(new Control[]{grid,details,status,bar});
  Button scan=new Button{Text="Analyser Dataverse",AutoSize=true},demo=new Button{Text="Démo"},export=new Button{Text="CSV"};
  bar.Controls.AddRange(new Control[]{scan,demo,new Label{Text="Filtrer",AutoSize=true},search,type,export});
  type.Items.AddRange(new object[]{"Tous","Conflit potentiel","Redondance possible","Couverture limitée","Action reconnue"});type.SelectedIndex=0;
  scan.Click+=(s,e)=>ExecuteMethod(LoadRules);
  demo.Click+=(s,e)=>ShowRows(Engine.Scan(Engine.Demo()),"DÉMO • 3 règles");
  search.TextChanged+=(s,e)=>Filter();type.SelectedIndexChanged+=(s,e)=>Filter();
  grid.SelectionChanged+=(s,e)=>details.Text=grid.CurrentRow?.DataBoundItem is Row r?string.Join(Environment.NewLine,r.RegleA,r.RegleB,r.Detail,r.Conseil):"";
  export.Click+=(s,e)=>Save();
 }
 static List<Rule> Fetch(IOrganizationService svc){
  var q=new QueryExpression("workflow"){ColumnSet=new ColumnSet("name","primaryentity","clientdata","xaml","scope"),PageInfo=new PagingInfo{Count=250,PageNumber=1}};
  q.Criteria.AddCondition("category",ConditionOperator.Equal,2);
  q.Criteria.AddCondition("type",ConditionOperator.Equal,1);
  q.Criteria.AddCondition("statecode",ConditionOperator.Equal,1);
  q.AddOrder("workflowid",OrderType.Ascending);
  var list=new List<Rule>();
  while(true){
   var page=svc.RetrieveMultiple(q);
   foreach(var e in page.Entities)list.Add(new Rule{Id=e.Id.ToString(),Name=e.GetAttributeValue<string>("name"),Table=e.GetAttributeValue<string>("primaryentity"),Client=e.GetAttributeValue<string>("clientdata"),Xaml=e.GetAttributeValue<string>("xaml"),Scope=e.FormattedValues.Contains("scope")?e.FormattedValues["scope"]:"portée à vérifier"});
   if(!page.MoreRecords)return list;
   q.PageInfo.PageNumber++;q.PageInfo.PagingCookie=page.PagingCookie;
  }
 }
 void LoadRules(){
  var svc=Service;bar.Enabled=false;ShowRows(new List<Row>(),"Analyse en cours");
  int count=0;
  WorkAsync(new WorkAsyncInfo{Message="Lecture des règles actives…",Work=(w,e)=>{var list=Fetch(svc);count=list.Count;e.Result=Engine.Scan(list);},
  PostWorkCallBack=e=>{bar.Enabled=true;if(e.Error!=null){status.Text="Échec";MessageBox.Show(e.Error.Message);return;}
  ShowRows((List<Row>)e.Result,count+" règles actives • "+DateTime.Now.ToString("g"));}});
 }
 string source="";
 void ShowRows(List<Row> rows,string label){source=label;data=rows;search.Clear();type.SelectedIndex=0;Filter();}
 void Filter(){
  var visible=data.Where(r=>(type.SelectedIndex==0||r.Diagnostic==type.Text)&&string.Join(" ",r.Table,r.Champ,r.RegleA,r.RegleB,r.Action,r.Detail).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0).ToList();
  grid.DataSource=visible;status.Text=source+" • "+data.Count(r=>r.Diagnostic=="Conflit potentiel")+" conflits potentiels • "+visible.Count+" lignes affichées";
 }
 static string Quote(string s){
  s=s??"";if(s.TrimStart().Length>0&&"=+-@".Contains(s.TrimStart()[0]))s="'"+s;
  return "\""+s.Replace("\"","\"\"")+"\"";
 }
 void Save(){
  using(var dlg=new SaveFileDialog{Filter="CSV|*.csv",FileName="BusinessRules.csv"}){
   if(dlg.ShowDialog()!=DialogResult.OK)return;
   try{using(var file=new System.IO.StreamWriter(dlg.FileName,false,new System.Text.UTF8Encoding(true))){
    var cols=grid.Columns.Cast<DataGridViewColumn>().ToList();
    file.WriteLine(string.Join(";",cols.Select(c=>Quote(c.HeaderText))));
    foreach(DataGridViewRow row in grid.Rows)file.WriteLine(string.Join(";",cols.Select(c=>Quote(Convert.ToString(row.Cells[c.Index].Value)))));
   }}catch(Exception ex){MessageBox.Show(ex.Message);}
  }
 }
}
}
