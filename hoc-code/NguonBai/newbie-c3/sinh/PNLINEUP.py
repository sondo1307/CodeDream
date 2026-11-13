import json,random,subprocess,os,sys
random.seed(197)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNLINEUP'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

T+=[arr([1]),arr([5,5]),arr([1,2]),arr([2,1]),arr([10**9]),arr(list(range(10,0,-1))),arr([1,2,3,4,4])]
for _ in range(4):
    a=sorted(random.sample(range(1,10**9),R(5,50)))
    if _%2: i=R(0,len(a)-2);a[i],a[i+1]=a[i+1],a[i]
    T.append(arr(a))
a=sorted(random.sample(range(1,10**9),30000));T.append(arr(a))
b=a[:];b[-1]=b[-2];T.append(arr(b))
T.append(arr(list(range(10**9-30000+1,10**9+1))))
T.append(arr([R(1,10) for _ in range(10)]))

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
