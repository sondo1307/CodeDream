import json,random,subprocess,os,sys
random.seed(196)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNHIQ'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

f=lambda a:"%d\n%s\n"%(len(a)," ".join(a))
T+=[f(["8.0"]),f(["7.9"]),f(["10.0"]),f(["0.0"]),f(["8.0"]*5),f(["10","8","9"]),f(["7.99","9.5"]),f(["8.5","8.25","7.75"])]
for _ in range(4):
    a=["%.1f"%(R(80,100)/10) for _ in range(R(5,100))]
    if _%2: a[R(0,len(a)-1)]="%.1f"%(R(0,79)/10)
    T.append(f(a))
a=["%.1f"%(R(80,100)/10) for _ in range(60000)];T.append(f(a))
a=["%.1f"%(R(80,100)/10) for _ in range(60000)];a[30000]="7.9";T.append(f(a))
T.append(f(["%.1f"%(R(0,100)/10) for _ in range(20)]))

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
