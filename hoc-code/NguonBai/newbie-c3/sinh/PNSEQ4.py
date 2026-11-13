import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

def g(n,L,lo=None):
    lo=-L if lo is None else lo
    return [R(lo,L) for _ in range(n)]
T=[arr([5]),arr([1,1]),arr([1,2]),arr([2,1]),arr([1,2,2,-2,-2,2,3,5]),arr([3]*100),arr(list(range(40000))),arr(list(range(10**6,10**6-40000,-1))),arr(g(40000,10**6)),arr(g(100000,2)),arr([1,2]*50000),arr(g(20,3)),arr(g(1000,10)),arr(list(range(50))+list(range(50,-60,-1))),arr(sorted(g(40000,10**6)))]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
