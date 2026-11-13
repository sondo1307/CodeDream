import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

T=["%d %d\n"%p for p in [(1,1),(1,10**9),(3,11),(5,1),(12,10**9),(13,10**9),(20,10**9),(100000,10**9),(100000,999999937),(100000,7),(99999,123456789),(50,97),(10,1000),(7,1000000),(100000,2)]]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
