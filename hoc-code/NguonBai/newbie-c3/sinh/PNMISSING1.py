import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

T=["10 5\n1 2 4 7 8\n","1 1\n1\n","5 5\n1 2 3 4 5\n","100000 1\n50000\n","100000 1\n1\n","100000 1\n100000\n","2 1\n2\n"]
for n,m in [(10,9),(20,10),(1000,500),(1000,999),(100000,30000),(50000,49990),(40000,40000),(100000,10)]:
    T.append("%d %d\n%s\n"%(n,m," ".join(map(str,sorted(random.sample(range(1,n+1),m))))))

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
