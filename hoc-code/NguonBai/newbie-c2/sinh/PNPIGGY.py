import json,random,subprocess,os
random.seed(7*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d %d %d\n"%p for p in [(1,1,1),(5,7,1),(5,7,2),(10**5,10**5,10**6),(10**5,1,999999),(1,10**5,10**6),(3000,4000,10),(3,4,11),(R(1,10**5),R(1,10**5),R(1,10**6)),(R(1,10**5),R(1,10**5),R(1,10**6)),(2,9,3),(100,1,4),(77,88,999999),(1,2,2),(10**5,10**5,1)]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNPIGGY.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNPIGGY.json','w'),indent=1,ensure_ascii=False)
print('PNPIGGY',len(out),[o.strip() for _,o in out])
