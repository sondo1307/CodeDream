import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

T=["%d\n"%x for x in [2,24,30,999999937,10**9,536870912,999999999,2*499999993,31607*31607,R(2,1000),R(2,10**6),R(2,10**9),735134400,3*5*7*11*13*17*19*23,97]]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
