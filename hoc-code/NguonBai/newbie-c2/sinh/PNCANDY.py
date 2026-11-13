import json,random,subprocess,os
random.seed(7*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d %d\n"%p for p in [(1000,1000),(1000,10**6),(10**6,1000),(10**6,10**6),(17000,2000),(5000,1000),(6000,1000),(4999,1000),(999999,1001),(123456,7890),(10**6,999),(30000,1000),(29999,1000),(R(1000,10**6),R(1000,5000)),(R(1000,10**6),R(1000,10**6))]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNCANDY.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNCANDY.json','w'),indent=1,ensure_ascii=False)
print('PNCANDY',len(out),[o.strip() for _,o in out])
