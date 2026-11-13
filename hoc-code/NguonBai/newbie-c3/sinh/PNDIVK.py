import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

T=["%d %d\n"%p for p in [(1,1),(1,2),(6,2),(6,4),(6,5),(10**12,1),(10**12,169),(10**12,170),(10**12,85),(999999999989,2),(999999999989,3),(963761198400,6720),(963761198400,3000),(999966000289,2),(R(1,10**12),R(1,10**9))]]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
