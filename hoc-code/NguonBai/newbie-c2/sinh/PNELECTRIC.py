import json,random,subprocess,os
random.seed(10*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n"%x for x in [1,49,50,51,100,101,200,201,300,301,1000,150,250,777,999]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNELECTRIC.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNELECTRIC.json','w'),indent=1,ensure_ascii=False)
print('PNELECTRIC',len(out),[o.strip() for _,o in out])
