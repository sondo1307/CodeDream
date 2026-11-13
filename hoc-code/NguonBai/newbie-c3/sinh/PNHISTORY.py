import json,random,subprocess,os,sys
random.seed(195)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNHISTORY'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

T+=[arr([1999]),arr([2000]),arr([1]),arr([2000]*5),arr([1999,2000,2001])]
T+=[arr([R(2000,2100) for _ in range(R(5,50))]) for _ in range(3)]
for _ in range(4):
    a=[R(2000,2100) for _ in range(R(5,50))];a[R(0,len(a)-1)]=R(1,1999);T.append(arr(a))
a=[R(2000,10**9) for _ in range(30000)];T.append(arr(a))
a=[R(2000,10**9) for _ in range(30000)];a[-1]=1999;T.append(arr(a))
T.append(arr([R(1,3000) for _ in range(1000)]))

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
