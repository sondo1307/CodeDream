import json,random,subprocess,os
random.seed(7*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n"%x for x in [0,1,49,50,51,69,70,71,100,25,60,85,10,80,65]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNLIGHT.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNLIGHT.json','w'),indent=1,ensure_ascii=False)
print('PNLIGHT',len(out),[o.strip() for _,o in out])
