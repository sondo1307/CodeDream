import json,random,subprocess,os
random.seed(6*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n"%x for x in [1,5,6,10,11,20,21,50,51,99,101,1000,13,77,500]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNCAKE.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNCAKE.json','w'),indent=1,ensure_ascii=False)
print('PNCAKE',len(out),[o.strip() for _,o in out])
