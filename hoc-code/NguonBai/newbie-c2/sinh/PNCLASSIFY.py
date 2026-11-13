import json,random,subprocess,os
random.seed(10*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d %d %d\n"%p for p in [(1,1,1),(4,5,3),(0,0,0),(10,10,10),(4,4,4),(5,5,5),(5,5,1),(4,4,3),(10,1,1),(10,2,0),(5,5,2),(4,5,5),(6,3,3),(5,6,7),(3,4,4)]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNCLASSIFY.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNCLASSIFY.json','w'),indent=1,ensure_ascii=False)
print('PNCLASSIFY',len(out),[o.strip() for _,o in out])
