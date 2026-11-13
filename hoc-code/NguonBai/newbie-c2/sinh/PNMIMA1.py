import json,random,subprocess,os
random.seed(7*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d %d %d\n"%p for p in [(9,6,2),(3,2,9),(1,1,1),(-10**9,10**9,0),(10**9,10**9,10**9),(-10**9,-10**9,-10**9),(1,2,3),(3,2,1),(2,3,1),(5,5,1),(1,5,5),(-1,0,1),(0,0,0),(R(-10**9,10**9),R(-10**9,10**9),R(-10**9,10**9)),(R(-10**9,10**9),R(-10**9,10**9),R(-10**9,10**9))]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNMIMA1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNMIMA1.json','w'),indent=1,ensure_ascii=False)
print('PNMIMA1',len(out),[o.strip() for _,o in out])
