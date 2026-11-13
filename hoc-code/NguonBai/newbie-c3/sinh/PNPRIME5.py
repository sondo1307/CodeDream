import json,random,subprocess,os,sys
random.seed(202)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNPRIME5'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

def f(n,a): return "%d %d\n%s\n"%(n,len(a),"\n".join(map(str,a)))
T+=[f(1,[1]),f(1,[2]),f(2,[2]),f(12,[1,3,4,5,2]),f(1000,[2,5,10,4,3,1000,1]),f(997,[997,1,2,1994])]
T+=[f(R(1,1000),[R(1,30) for _ in range(R(5,30))]) for _ in range(4)]
T+=[f(R(1,1000),[R(1,10**9) for _ in range(1000)])]
T+=[f(R(1,1000),[R(1,1000) for _ in range(1000)])]
T+=[f(840,[R(1,20) for _ in range(1000)])]
T+=[f(997,[random.choice([997,999999937,1,10**9]) for _ in range(1000)])]
T+=[f(1000,[random.choice([2,5,999999937,999999929]) for _ in range(1000)])]

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
