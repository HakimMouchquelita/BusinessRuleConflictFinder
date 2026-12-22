using System.Reflection;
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

[assembly: AssemblyCompany("Hakim MOUCHQUELITA")]
[assembly: AssemblyTitle("Business Rule Conflict Finder")]
[assembly: AssemblyProduct("Business Rule Conflict Finder")]
[assembly: AssemblyDescription("Review potential conflicts between Dataverse business rules")]
[assembly: AssemblyCopyright("Copyright 2026 Hakim MOUCHQUELITA")]
[assembly: AssemblyInformationalVersion("1.0.0")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
namespace Brcf {
[Export(typeof(IXrmToolBoxPlugin))]
[ExportMetadata("Name","Business Rule Conflict Finder")]
[ExportMetadata("Description","Review potentially conflicting Dataverse business rules")]
[ExportMetadata("SmallImageBase64","iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAFWElEQVRYw72XWWxUVRzGf+fcWQu0MGXKUrEEixQoS4JQMECRWEuRhE0SIy5BQAUSH0wwxBdMfNFg4os+GMDlhWhCjayKFSmLSEWQosjSgi2Fli50gZl2OnPvOT7M0M7tFJhR8EvOfTj35Hzf+W/n/AWAb3wxgASmA2uAIiAbcPBgYALXgTJgG3ASUK3nDyBi5C7gVWATkPOASO+GWuB94DMgbHj9uQJYC2wBsh4yOcBgYB7QApwyvP7cmcBH/xP5HbiAfOCEA1gNjLb91j2fXgiREoPWOmFO2PcYDax2EA24uFVgeN0IQ9oUqVAEK2wi5N2FaK3RWuP1uPF43MSvNC1FsLOrr7AiB9Fo74F0OnlsbQkDH88GpXs27m65RfPhs9z85TwqHEmwyB3ixcVzWLJgLll+X++eUnChqpaN733C7UAw3hLZDuJTTYOQgrScLNLzHkUrZTOfb1oudTuPcfWrcrRp2cg9bhcb16/kjZeX4nG7EqyjlMZhsyoADnueC1CmRf3uE9w8cQG0RmuQLge+aWNJn5jDqOWz6axrpulQZY87tNYsKSnk9ZeW4HY5OfbrWcqPnyYSMUFExTc2t9LVHe4bB4mFRpsWjYcqoU8QNR38nby3VzB48hiyF8+ivfIykbYAChgxbCivrVyM1+PmaEUl6zZtoe56o91LQmDIBAuQOEPUDcKQttHV0Epd6THMYIj0cY/gn52P1iCAZQvnMWViLreDnXz8+U7q6htxOAwMI27Ifqn6F9C/KEnb6WraTlcj3U6y5k/FyBiAP9PHsoWFCCH48chJjlZUYkgj2W0xvP7cd5NTACpiYgZDSLeLG3tPkN7eTJphUlXbBMLgi6/3Uf33NaRMvmYI3/hinfRqAEMyzOdk3fQQxRMlAjh4QbG1wsPVlggqLnOSQcq3nVSK9TPCbHjKiAaZhrHDDdzOMJt2aVKjTyEGIJoY/oFQNEFEyVVUABrm5wlGZvTUrockgGgBlLGT2zYSkNpt8S8ESAHNATh0KZZ/ceNolaahIyYuBaQcAxrJpz87MOimaIJEIjhSpfiw3KBbKQSp+SClLLAsxdyZU3nxuRJK9/xAbfWfmFoTGDmKjDlTaSo7Rce5GoRM3rBJW0BrSEvzsOr5Z1laUsiYR0fwwvrNtGuLya8sIGNiDg6Xwe2q67aL6n5IWqqlLObMmMLTc6ejtWbX90doaW3HagvQcvwvlGniK8gjI3802ko+GfsVYFkK07QwLQvTtIiYJtnD/WxYtZxBA9KoPFdN6f7ymLc1TYfOELxyA2fGAEYtn43LNwhtWmhL9Y67FKgEFzgcBs8UzmB4ViZKRZM8zeuheF4BcwqmEAqF2bpjNw2NLciYr0ON7dTvrSB33SKGTBvLuLeW03ryIioSdYUQEO4I0vbbpZ65fgVorXE7nby5egWznpiUoLY7HGHbjt18+91h270uhKDxpzOk5WQxclEBQ58cT2ZBHj3FQkpuX7xGxx81qHCn7TXlINo0xIQIlNZca2jmytV6LEshAKUUDU03+WZ/OaX7yukKddsfFgJUKEzNl2V01bXgn5uPc8igXh4pCTW2xdxgKxSm8I0vriGuGRFCMCRjEC6Xs+dRorQmEOwiEOxECJHwqokzIQBGmhvD646RaRACbVpEbnX2fejUOoi2S2vi3XCzrcNWTnoPcp+kiQmzOsNYnd13/R+HMglsB2rs6wQybtzz1P0KiZH1HXbUANslUAF8AASSZ/jPCMQ4KwyvPxfgLNFebRLR3u1hohbYTLQ5tYyulst4/bkWcBo4HluUCQwkxdvyHjCBOmAn8A6wBzBbzx/gH7nIGMd2pPEXAAAAAElFTkSuQmCC")]
[ExportMetadata("BigImageBase64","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")]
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
 readonly Label status=new Label{Dock=DockStyle.Bottom,Height=30,Text="Read only • Select Scan Dataverse or Demo"};
 readonly TextBox details=new TextBox{Dock=DockStyle.Bottom,Height=138,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical};
 readonly FlowLayoutPanel bar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(5)};
 List<Row> data=new List<Row>();
 readonly ComboBox tables=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=155};
 readonly FlowLayoutPanel summary=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,BackColor=System.Drawing.Color.FromArgb(18,41,71),Padding=new Padding(6)};
 readonly Button baseline=new Button{Text="Set baseline",AutoSize=true,Enabled=false};
 readonly CheckBox changes=new CheckBox{Text="Changes only",AutoSize=true,Enabled=false};
 readonly Button openA=new Button{Text="Link A",Enabled=false},openB=new Button{Text="Link B",Enabled=false};
 List<Row> saved;
 IOrganizationService previous;
 string origin;
 List<Row> display=new List<Row>();
 Row Selected=>grid.CurrentRow?.DataBoundItem as Row;
 void RefreshLinks(){
  openA.Enabled=Navigation.Id(Selected?.RuleA)!=null;
  openB.Enabled=Navigation.Id(Selected?.RuleB)!=null;
 }
 void Open(string name){
  var id=Navigation.Id(name);if(id==null)return;
  if(origin==null){
   using(var dialog=new Form{Text="Dataverse environment",Width=520,Height=175,StartPosition=FormStartPosition.CenterParent}){
    var box=new TextBox{Left=12,Top=55,Width=470};
    var ok=new Button{Text="Next",Left=400,Top=90,DialogResult=DialogResult.OK};
    dialog.Controls.AddRange(new Control[]{new Label{Left=12,Top=10,Width=475,Height=42,Text="Automatic URL lookup failed. Paste the scanned environment URL only (https://yourorg.crm17.dynamics.com). No credentials."},box,ok});
    dialog.AcceptButton=ok;
    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
    origin=Navigation.Cloud(box.Text.Trim());
    if(origin==null){MessageBox.Show("Expected an HTTPS environment URL ending in .dynamics.com without a path.");return;}
   }
  }
  var url=Navigation.Designer(origin,name);
  using(var popup=new Form{Text="Business rule link",StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ClientSize=new System.Drawing.Size(620,248),AutoScaleMode=AutoScaleMode.Font}){
   var link=new TextBox{ReadOnly=true,Multiline=true,WordWrap=true,ScrollBars=ScrollBars.Vertical,Text=url,Left=18,Top=80,Width=584,Height=70,TabIndex=0};
   var copy=new Button{Text="Copy link",Left=370,Top=195,Width=120,Height=34,TabIndex=1};
   var close=new Button{Text="Close",Left=500,Top=195,Width=102,Height=34,DialogResult=DialogResult.Cancel,TabIndex=2};
   var hint=new Label{Text="Paste the link into the browser profile for this environment.",Left=18,Top=160,Width=585,Height=30};
   popup.Controls.AddRange(new Control[]{new Label{Text=name,AutoEllipsis=true,UseMnemonic=false,Left=18,Top=15,Width=584,Height=35},new Label{Text=origin,Left=18,Top=51,Width=584,Height=25,ForeColor=System.Drawing.Color.Teal},link,hint,copy,close});
   popup.AcceptButton=copy;popup.CancelButton=close;
   popup.Shown+=(sender,args)=>{link.Focus();link.SelectAll();};
   copy.Click+=(sender,args)=>{
    try{Clipboard.SetText(url);hint.Text="Copied. Paste into the correct browser profile with Ctrl+V.";}
    catch(System.Runtime.InteropServices.ExternalException){hint.Text="Clipboard busy. Press Ctrl+C to copy the selected link.";link.Focus();link.SelectAll();}
   };
   popup.ShowDialog(this);
  }
 }
 static string Origin(IOrganizationService svc){
  try{
   var response=svc.Execute(new OrganizationRequest("RetrieveCurrentOrganization"){["AccessType"]=Microsoft.Xrm.Sdk.Discovery.EndpointAccessType.Default});
   var org=(Microsoft.Xrm.Sdk.Discovery.OrganizationDetail)response["Detail"];
   var uri=new Uri(org.Endpoints[Microsoft.Xrm.Sdk.Discovery.EndpointType.WebApplication]);
   if(uri.Scheme=="https"&&uri.UserInfo=="")return uri.GetLeftPart(UriPartial.Authority);
  }catch(Exception){return null;}
  return null;
 }
 void CountButton(string text,string filter,System.Drawing.Color color){
  var item=new Button{Text=text,AutoSize=true,Height=36,FlatStyle=FlatStyle.Flat,ForeColor=color,BackColor=summary.BackColor,Padding=new Padding(6,2,6,2)};
  item.FlatAppearance.BorderSize=0;
  item.Click+=(s,e)=>type.SelectedItem=filter;summary.Controls.Add(item);
 }
 void Dashboard(){
  foreach(var old in summary.Controls.Cast<Control>().ToArray())old.Dispose();
  CountButton("All findings  "+data.Count,"All findings",System.Drawing.Color.White);
  CountButton("Conflicts  "+data.Count(x=>x.Diagnostic=="Potential conflict"),"Potential conflict",System.Drawing.Color.LightSalmon);
  CountButton("Duplicates  "+data.Count(x=>x.Diagnostic=="Possible duplicate"),"Possible duplicate",System.Drawing.Color.Khaki);
  CountButton("Coverage gaps  "+data.Count(x=>x.Diagnostic=="Coverage gap"),"Coverage gap",System.Drawing.Color.LightBlue);
  CountButton("Disjoint  "+data.Count(x=>x.Diagnostic=="Disjoint predicates"),"Disjoint predicates",System.Drawing.Color.Aquamarine);
 }
 public Panel(){
  grid.BackgroundColor=System.Drawing.Color.White;
  grid.EnableHeadersVisualStyles=false;
  grid.ColumnHeadersDefaultCellStyle.BackColor=System.Drawing.Color.FromArgb(18,41,71);
  grid.ColumnHeadersDefaultCellStyle.ForeColor=System.Drawing.Color.White;
  grid.ColumnHeadersHeight=34;
  grid.RowTemplate.Height=28;
  grid.MultiSelect=false;
  grid.CellFormatting+=(s,e)=>{
   if(e.RowIndex<0||e.ColumnIndex<0||grid.Columns[e.ColumnIndex].Name!="Diagnostic")return;
   switch(e.Value as string){
    case "Potential conflict":e.CellStyle.BackColor=System.Drawing.Color.MistyRose;break;
    case "Coverage gap":e.CellStyle.BackColor=System.Drawing.Color.LemonChiffon;break;
    case "Disjoint predicates":e.CellStyle.BackColor=System.Drawing.Color.Honeydew;break;
   }
  };
  tables.SelectedIndexChanged+=(s,e)=>Filter();
  status.AutoEllipsis=true;
  details.BackColor=System.Drawing.Color.AliceBlue;
  Controls.AddRange(new Control[]{grid,details,status,bar,summary});
  Button scan=new Button{Text="Scan Dataverse",AutoSize=true},demo=new Button{Text="Demo"},export=new Button{Text="Export…"};
  bar.Controls.AddRange(new Control[]{scan,demo,tables,new Label{Text="Find",AutoSize=true},search,type,export,baseline,changes,openA,openB});
  type.Items.AddRange(new object[]{"All findings","Disjoint predicates","Potential conflict","Possible duplicate","Coverage gap","Action"});type.SelectedIndex=0;
  scan.Click+=(s,e)=>ExecuteMethod(LoadRules);
  baseline.Click+=(s,e)=>{saved=data.ToList();changes.Enabled=true;changes.Checked=false;baseline.Text="Reset baseline";Filter();};
  changes.CheckedChanged+=(s,e)=>Filter();
  openA.Click+=(s,e)=>Open(Selected?.RuleA);openB.Click+=(s,e)=>Open(Selected?.RuleB);
  grid.CurrentCellChanged+=(s,e)=>RefreshLinks();grid.DataBindingComplete+=(s,e)=>RefreshLinks();
  Dashboard();
  demo.Click+=(s,e)=>{previous=null;origin=null;saved=null;ShowRows(Engine.Scan(Engine.Demo()),"DEMO • 3 rules");};
  search.TextChanged+=(s,e)=>Filter();type.SelectedIndexChanged+=(s,e)=>Filter();
  grid.CurrentCellChanged+=(s,e)=>details.Text=grid.CurrentRow?.DataBoundItem is Row r?string.Join(Environment.NewLine,r.RuleA,r.RuleB,r.Detail,string.IsNullOrEmpty(r.Scenario)?"":"Suggested input: "+r.Scenario,string.IsNullOrEmpty(r.Guidance)?"":"Recommendation: "+r.Guidance):"";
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
   foreach(var e in page.Entities)list.Add(new Rule{Id=e.Id.ToString(),Name=e.GetAttributeValue<string>("name"),Table=e.GetAttributeValue<string>("primaryentity"),Client=e.GetAttributeValue<string>("clientdata"),Xaml=e.GetAttributeValue<string>("xaml"),Scope=e.FormattedValues.Contains("scope")?e.FormattedValues["scope"]:"unknown"});
   if(!page.MoreRecords)return list;
   q.PageInfo.PageNumber++;q.PageInfo.PagingCookie=page.PagingCookie;
  }
 }
 void LoadRules(){
  var svc=Service;if(!ReferenceEquals(previous,svc))saved=null;previous=svc;origin=Navigation.Connected(this);bar.Enabled=false;ShowRows(new List<Row>(),"Scanning");
  int count=0;
  WorkAsync(new WorkAsyncInfo{Message="Reading active business rules…",Work=(w,e)=>{var list=Fetch(svc);origin=origin??Origin(svc);count=list.Count;e.Result=Engine.Scan(list);},
  PostWorkCallBack=e=>{bar.Enabled=true;if(e.Error!=null){status.Text="Scan failed";MessageBox.Show(e.Error.Message);return;}
  ShowRows((List<Row>)e.Result,count+" active rules • "+DateTime.Now.ToString("g"));}});
 }
 string source="";
 void ShowRows(List<Row> rows,string label){source=label;data=rows;changes.Checked=false;changes.Enabled=saved!=null;baseline.Enabled=rows.Count>0;
 baseline.Text=saved==null?"Set baseline":"Reset baseline";Dashboard();
 tables.Items.Clear();tables.Items.Add("All tables");
 foreach(var t in rows.Select(r=>r.Table).Where(t=>!string.IsNullOrEmpty(t)).Distinct().OrderBy(t=>t))tables.Items.Add(t);
 tables.SelectedIndex=0;search.Clear();type.SelectedIndex=0;Filter();}
 void Filter(){
  var view=changes.Checked&&saved!=null?Report.Compare(saved,data):data;var visible=view.Where(r=>(tables.SelectedIndex<=0||tables.Text==r.Table)&&(type.SelectedIndex==0||r.Diagnostic==type.Text)&&string.Join(" ",r.Table,r.Field,r.RuleA,r.RuleB,r.Action,r.Detail).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0).ToList();
  display=visible;details.Clear();grid.DataSource=visible;RefreshLinks();
 if(grid.Columns.Contains("Change")){
 grid.Columns["Change"].Visible=changes.Checked;
 grid.Columns["Diagnostic"].DisplayIndex=1;
 grid.Columns["Guidance"].HeaderText="Recommendation";grid.Columns["Guidance"].DisplayIndex=3;
 grid.Columns["Scenario"].HeaderText="Test input";
 grid.Columns["RuleA"].HeaderText="Rule A";grid.Columns["RuleB"].HeaderText="Rule B";
 foreach(DataGridViewColumn col in grid.Columns){col.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;col.Width=col.Name=="Detail"||col.Name=="Guidance"?350:col.Name.StartsWith("Rule")?236:col.Name=="Priority"?85:152;}
 }
 status.Text=source+" • "+data.Count(r=>r.Diagnostic=="Potential conflict")+" potential conflicts • "+data.Count(r=>r.Diagnostic=="Coverage gap")+" coverage gaps • "+visible.Count+" visible rows";
 }
 static string Quote(string s){
  s=s??"";if(s.TrimStart().Length>0&&"=+-@".Contains(s.TrimStart()[0]))s="'"+s;
  return "\""+s.Replace("\"","\"\"")+"\"";
 }
 async void Save(){
  var scanLabel=source;var results=display.ToList();if(results.Count==0){MessageBox.Show("No matching rows.");return;}
  using(var dlg=new SaveFileDialog{Filter="Excel workbook|*.xlsx|CSV|*.csv",FileName="BusinessRules"}){
   if(dlg.ShowDialog()!=DialogResult.OK)return;
   if(dlg.FilterIndex==1){
    var path=dlg.FileName;bar.Enabled=false;
    try{await System.Threading.Tasks.Task.Run(()=>{using(var stream=System.IO.File.Create(path))Report.Excel(stream,results,scanLabel);});}
    catch(Exception ex){MessageBox.Show(ex.Message);}finally{bar.Enabled=true;}return;
   }
   try{using(var file=new System.IO.StreamWriter(dlg.FileName,false,new System.Text.UTF8Encoding(true))){
    var cols=grid.Columns.Cast<DataGridViewColumn>().ToList();
    file.WriteLine(string.Join(";",cols.Select(c=>Quote(c.HeaderText))));
    foreach(DataGridViewRow row in grid.Rows)file.WriteLine(string.Join(";",cols.Select(c=>Quote(Convert.ToString(row.Cells[c.Index].Value)))));
   }}catch(Exception ex){MessageBox.Show(ex.Message);}
  }
 }
}
}
