import json,random,subprocess,os
random.seed(6*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n"%x for x in [1,2,4,5,6,10,11,20,23,10**6,999999,999996,R(1,10**6),R(1,10**6),9]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNHOME.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNHOME.json','w'),indent=1,ensure_ascii=False)
print('PNHOME',len(out),[o.strip() for _,o in out])
