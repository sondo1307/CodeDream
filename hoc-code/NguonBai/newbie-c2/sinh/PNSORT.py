import json,random,subprocess,os
random.seed(6*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d %d %d\n"%p for p in [(2,1,6),(1,2,3),(1,3,2),(2,3,1),(3,1,2),(3,2,1),(1,1,1),(5,5,1),(1,5,5),(5,1,5),(10**9,1,10**9),(10**9,10**9,10**9),(R(1,10**9),R(1,10**9),R(1,10**9)),(R(1,10**9),R(1,10**9),R(1,10**9)),(7,7,8)]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSORT.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSORT.json','w'),indent=1,ensure_ascii=False)
print('PNSORT',len(out),[o.strip() for _,o in out])
