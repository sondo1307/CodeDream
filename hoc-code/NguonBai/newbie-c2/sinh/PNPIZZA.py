import json,random,subprocess,os
random.seed(7*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d %d\n"%p for p in [(1,1),(1,100),(10**9,100),(10**9,1),(8,1),(9,1),(4,2),(40,1),(50,2),(7,8),(999999999,99),(3,3),(R(1,10**9),R(1,100)),(R(1,10**9),R(1,100)),(16,1)]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNPIZZA.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNPIZZA.json','w'),indent=1,ensure_ascii=False)
print('PNPIZZA',len(out),[o.strip() for _,o in out])
