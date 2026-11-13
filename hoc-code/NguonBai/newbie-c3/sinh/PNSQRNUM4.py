import json,random,subprocess,os,sys
D=os.path.dirname(os.path.abspath(__file__))+'/..'
MA=os.path.splitext(os.path.basename(__file__))[0]
random.seed(sum(map(ord,MA)))
def run(i):
    return subprocess.run(['python3',D+'/loigiai/'+MA+'.py'],input=i,capture_output=True,text=True).stdout
def arr(a): return ' '.join(map(str,a))
tests=[]
def T(i): tests.append(i)
R=random.randint

T('1\n1\n');T('1\n2\n');T('1\n1000000\n');T('1\n999999\n');T('3\n998001 999999 999998\n')
T('5\n2 3 5 6 7\n');T('6\n4 4 4 4 4 4\n');T('8\n'+arr(range(1,9))+'\n')
for k in range(4):
    n=R(2,20);T('%d\n%s\n'%(n,arr([R(1,50) for _ in range(n)])))
n=25000;T('%d\n%s\n'%(n,arr([R(1,1000)**2 if R(0,1) else R(1,10**6) for _ in range(n)])))
n=25000;T('%d\n%s\n'%(n,arr([R(1,10**6) for _ in range(n)])))
n=25000;T('%d\n%s\n'%(n,arr([R(1,1000)**2-R(0,1) for _ in range(n)])))

while len(tests)>15: del tests[7]
out=[[i,run(i)] for i in tests]
json.dump(out,open(D+'/test-sinh/'+MA+'.json','w'),indent=1,ensure_ascii=False)
print(MA,len(out),[o[:30] for _,o in out])
