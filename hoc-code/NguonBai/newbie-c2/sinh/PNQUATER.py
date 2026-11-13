import json,random,subprocess,os
random.seed(8*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n"%x for x in [1,2,3,4,5,6,7,8,9,10,11,12,3,6,12]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNQUATER.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNQUATER.json','w'),indent=1,ensure_ascii=False)
print('PNQUATER',len(out),[o.strip() for _,o in out])
