import json,random,subprocess,os,sys
random.seed(210)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNSPEC2'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

T+=[arr([1]),arr([0]),arr([-12]),arr([10**18,-10**18]),arr([11,12,13,18,19,20,21])]
for _ in range(4): T.append(arr([R(-1000,1000) for _ in range(R(5,50))]))
T.append(arr([R(-10**18,10**18) for _ in range(14000)]))
T.append(arr([R(1,10**18) for _ in range(14000)]))
T.append(arr([R(1,10**6) for _ in range(30000)]))
T.append(arr([random.choice([0,-1,10**18,999999999999999999]) for _ in range(1000)]))
T.append(arr([R(1,100) for _ in range(100)]))
T.append(arr([R(-5,5) for _ in range(30)]))

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
