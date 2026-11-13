import json,random,subprocess,os,sys
random.seed(201)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNPRIME4'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

T+=[arr([1]),arr([2]),arr([0]),arr([-2]),arr([-7,-11,0,1]),arr([999999937,10**9,-10**9,-999999937])]
for _ in range(5): T.append(arr([R(-100,100) for _ in range(R(5,50))]))
T.append(arr([R(-10**9,10**9) for _ in range(1000)]))
T.append(arr([random.choice([999999937,999999929,999999893,999999883,999999797]) for _ in range(1000)]))
T.append(arr([999999937*0+R(10**9-10**5,10**9) for _ in range(1000)]))
T.append(arr([R(1,30) for _ in range(1000)]))

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
