import xlsxwriter as x
from pathlib import Path
p=Path(__file__).parent
w=x.Workbook(str(p/'report.xlsx'),{'constant_memory':True})
navy='#102944';teal='#087F80'; ink='#203951'
def style(bg,fg,size=11,b=True,align='left'):
 return w.add_format(dict(font_name='Calibri',font_size=size,bold=b,bg_color=bg,font_color=fg,align=align,valign='vcenter',indent=int(align=='left'),text_wrap=True))
title=style(navy,'white',20);sub=style(navy,'#98E6DF',11,False);head=style(teal,'white');light=style('#EFF5FA',ink,11,False)
colors=[('#FFE4E6','#AC2441'),('#FFF0D5','#995400'),('#FCF6CC','#796207'),('#DBEEFF','#225B96')]
badges=[style(a,b,11,True,'center') for a,b in colors]
stripe=[style(c,ink,11,False) for c in ['#FFFFFF','#EFF5FA']]
s,d,r=[w.add_worksheet(n) for n in ('Dashboard','Detailed Analysis','Recommendations')]
for t,c in zip([s,d,r],[navy,teal,'#E79C38']):
 t.hide_gridlines(2);t.set_tab_color(c);t.set_landscape();t.fit_to_pages(1,0);t.set_zoom(85);t.set_default_row(23)
s.set_column('A:L',12)
s.merge_range('A1:L1','             Business Rule Conflict Finder',title);s.merge_range('A2:L2','',sub)
s.set_row(0,39);s.set_row(1,28)
s.insert_image('A1',str(p/'logo.png'),{'x_scale':.51,'y_scale':.51,'x_offset':12,'y_offset':10})
s.write('A1','             Business Rule Conflict Finder',title)
s.write('A2','                    @SCAN@',sub)
s.set_row(2,9)
for i,(label,c) in enumerate(zip(['EXPORTED ROWS','POTENTIAL CONFLICTS','HIGH PRIORITY','COVERAGE GAPS'],[navy,teal,'#AC2441','#995400'])):
 s.merge_range(3,i*3,3,i*3+2,label,style('#EFF5FA',c,10,True,'center'))
for i,c in enumerate([navy,teal,'#AC2441','#995400']):
 s.merge_range(4,i*3,4,i*3+2,'@N%d@'%i,style('#EFF5FA',c,24,True,'center'))
s.set_row(4,39);s.set_row(5,10)
s.merge_range('A7:F7','01    /    Priority mix',head);s.merge_range('G7:L7','02    /    Review queue',head)
for i,name in enumerate(['High','Review','Low','Info']):
 j=8+i*2
 s.set_row(j-1,31)
 s.write('G'+str(j),name,badges[i]);s.write('H'+str(j),i+1,style('#EFF5FA',navy,15,True,'center'))
 s.merge_range('I%d:L%d'%(j,j),['Reproduce the overlap in a sandbox.','Compare conditions and form scope.','Check for redundant rules.','Keep as supporting evidence.'][i],light)
chart=w.add_chart({'type':'doughnut'})
# Contiguous chart data in visible summary footer
s.merge_range('A16:L16','03    /    Priority totals     •     Exported selection only',head)
for i,n in enumerate(['High','Review','Low','Info']):
 s.write(16+i,0,n,badges[i]);s.write(16+i,1,i+1,light)
 s.merge_range(16+i,2,16+i,11,'@TOP%d@'%i,stripe[i%2])
chart.add_series({'categories':'=Dashboard!$A$17:$A$20','values':'=Dashboard!$B$17:$B$20','categories_data':['High','Review','Low','Info'],'values_data':[1,2,3,4],'points':[{'fill':{'color':c}} for c in ['#D44361','#EEA33B','#E6CD54','#488DDA']]})
chart.set_hole_size(65);chart.set_size({'width':472,'height':235});chart.set_chartarea({'border':{'none':True}});chart.set_legend({'position':'bottom'})
s.insert_chart('A8',chart)
for t,label,widths,names in [(d,'Detailed analysis',[15,24,28,30,22,32,44,44,54,60,15],['Priority','Finding','Table','Field','Action','Test input','Rule A','Rule B','Evidence','Recommendation','Change']),(r,'Recommendations',[15,30,40,44,68,16],['Priority','Table / field','Rules','Test input','Recommended action','Change'])]:
 for i,v in enumerate(widths):t.set_column(i,i,v)
 t.merge_range(0,0,0,len(names)-1,label,title);t.set_row(0,37)
 t.merge_range(1,0,1,len(names)-1,'@SCAN@',sub)
 t.write_row(2,0,names,head);t.set_row(2,27);t.freeze_panes(3,1);t.repeat_rows(0,2);t.autofilter(2,0,3,len(names)-1)
 t.write_row(3,0,['seed']*len(names),light)
w.close()
